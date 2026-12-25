# X2 — Barrier Attacker patrol, field lock and death requests

The pinned X2 USA image (SHA-1 637079014421563283cded6aeaa0604597b2e33c) dispatches type 3 ID $3A to $03:A859 through $00:FC02. The first visit only initializes. Subsequent active visits run the selected motion routine before guard, field and core contacts. A field break immediately uses one of the sixteen core-lock ticks. A fatal core result requests one effect, ten separate fragments and a row-five item selection before assigning lifecycle $04. The body slot and linked source status are cleared on a later dispatch through that lifecycle. The optional X2 roster registers this enemy when its content module is used. Bank $29 stage streams for indices 0..12 contain eight matching type 3 placements. Stage 05 has five with subtype $00, stage 09 has two with $40, and stage 11 decimal has one with $41. The corresponding native rows and original_object entries exist in the three packaged levels.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 body D=$0D18 + $40 times slot | +$01 | 1 | Lifecycle table offsets 0, 2, 4 and 6. A fatal response and an active-window exit both write four for later retirement. | `03:A859`, `03:A8B5`, `03:A90A` |
| Type 3 body D=$0D18 + $40 times slot | +$02 | 1 | Active action byte. Values zero, two, four and six mean opening, patrol, turn and recovery. | `03:A8C4`, `03:A935`, `03:A98D`, `03:A945` |
| Type 3 body D=$0D18 + $40 times slot | +$03 | 1 | Action-local byte, normally zero for setup, two for the active phase and four for recovery advancement. | `03:A915`, `03:A93A`, `03:A994`, `03:A9BC` |
| Type 3 body D=$0D18 + $40 times slot | +$05 | 2 | Integer X in pixels. The fractional byte is at +$04. Ordinary dispatch snapshots X into +$22. | `00:D213`, `00:D215`, `03:A89F`, `03:A97B` |
| Type 3 body D=$0D18 + $40 times slot | +$0B | 1 | Placement parameter. Bit six selects the initial facing. Bits 0..3 index the displacement words after doubling. | `03:A874`, `03:A876`, `03:A88C`, `03:A88E` |
| Type 3 body D=$0D18 + $40 times slot | +$0F | 1 | Bit 7 marks a script transition. The low seven bits index the packed collision selectors. | `03:A92F`, `03:A9E3`, `03:AA06`, `03:AA08` |
| Type 3 body D=$0D18 + $40 times slot | +$11 | 1 | Bit six indicates positive X motion. The turn toggles it without replacing the velocity on that visit. | `03:A87A`, `03:A977`, `03:A9B3` |
| Type 3 body D=$0D18 + $40 times slot | +$1A | 2 | Signed 8.8 horizontal velocity. $0200 or $FE00 equals two pixels per moving visit. | `03:A960`, `03:A973` |
| Type 3 body D=$0D18 + $40 times slot | +$20 | 2 | Bank $06 contact descriptor offset assigned independently for the two guards, optional field and core. | `03:AA17`, `03:AA2C`, `03:AA4B`, `03:AA73` |
| Type 3 body D=$0D18 + $40 times slot | +$26 | 1 | Body contact damage initialized to two. | `03:A882` |
| Type 3 body D=$0D18 + $40 times slot | +$27 | 1 | Original core HP two, temporarily replaced by one before evaluating the guards and field. | `03:A87E`, `03:A9FE`, `03:AA04`, `03:A8CE` |
| Type 3 body D=$0D18 + $40 times slot | +$33 | 1 | Saved bit mask after clearing facing and adding $30. ORed into the current flags before action dispatch. | `03:A870`, `03:A8C0`, `03:A8C2` |
| Type 3 body D=$0D18 + $40 times slot | +$34 | 1 | Core HP saved while temporary receivers run. | `03:AA00`, `03:A8CC` |
| Type 3 body D=$0D18 + $40 times slot | +$35 | 1 | Field availability. Opening sets two. Any nonzero field response clears it. Patrol checks the prior value after its own phase. | `03:A884`, `03:A926`, `03:A93F`, `03:AA63` |
| Type 3 body D=$0D18 + $40 times slot | +$36 | 1 | Shared countdown. Four advances for a turn or thirty paused visits for recovery. | `03:A99A`, `03:A9AB`, `03:A9CF`, `03:A9D6` |
| Type 3 body D=$0D18 + $40 times slot | +$37 | 1 | Core lock. Sixteen skipped visits include the break itself and the later one-to-zero decrement. | `03:AA67`, `03:A8D4`, `03:A8D8` |
| Type 3 body D=$0D18 + $40 times slot | +$38 | 2 | Unsigned left endpoint in pixels. A turn requires X below this bound. | `03:A8A1`, `03:A8AF`, `03:A97F` |
| Type 3 body D=$0D18 + $40 times slot | +$3A | 2 | Unsigned right endpoint. Turning starts at or beyond it. | `03:A8A3`, `03:A8AB`, `03:A985` |
| Type 3 body D=$0D18 + $40 times slot | +$3C | 1 | Mutating packed shape byte. From low to high, two bits each for lower guard, upper guard, field and core. | `03:AA0E`, `03:AA38`, `03:AA3A`, `03:AA78`, `03:AA7C` |
| Type 3 body D=$0D18 + $40 times slot | +$3D | 1 | Temporary two-bit index for multiplication by five. | `03:AA80`, `03:AA85` |
| ROM data bank $06 | $D29B | 8 | Selector values $00,$15,$1A,$6A,$7A,$4A,$05,$8F. Used indices 0..7 are supplied by pose flags. No explicit limit in this lookup. | `03:AA0B` |
| ROM data bank $06 | $D2A3 | 20 | Four five-byte upper guard descriptors. Signed X and Y center offsets, unsigned half extents and a trailing zero. | `03:AA29` |
| ROM data bank $06 | $D2B7 | 20 | Four lower guard descriptors, same stride. The lower guard is checked before the upper one. | `03:AA14` |
| ROM data bank $06 | $D2CB | 15 | Three reachable core descriptors. The maximum high pair among the reviewed selectors is two. | `03:AA70` |
| ROM data bank $06 | $D2DA | 20 | Four field records. Index zero suppresses checks. The largest field has center (-16,0) and half extents (10,16) before mirroring. | `03:AA45`, `03:AA48` |
| ROM data bank $06 | $D2EE | 8 | Four little-endian distance words 128, 192, 224 and 256 pixels. The following ten bytes are independently consumed as selectors. | `03:A894` |
| ROM data bank $06 | $D2F6 | 10 | Single-byte fragment selectors addressed in reverse. Each request independently attempts allocation. | `03:A8F4`, `03:A8F7`, `03:A8FA` |
| Type 3 body D=$0D18 + $40 times slot | +$0C | 2 | Optional link into the WRAM event list. Cleanup clears a byte through it unless the pointer is zero. | `00:DB4F`, `00:DB58` |
| Type 3 body D=$0D18 + $40 times slot | +$0E | 1 | The ordinary dispatcher strips bit seven. The remaining byte gates the weapon scan before this visit computes a new display latch. | `00:D21F`, `08:D7A8`, `00:D87B`, `00:D882` |
| Type 3 body D=$0D18 + $40 times slot | +$28 | 1 | Response row number zero for both guards, twelve for the field and one for the core. | `03:AA1B`, `03:AA51`, `03:A8D2`, `08:DAB2` |
| ROM data bank $06 | $F3A4 | 26 | Inspected prefix through index twelve. Rows 0, 1 and 12 contain relative offsets $00B2, $0066 and $022D. Adding the base yields $F456, $F40A and $F5D1. | `08:DAB9`, `08:DAD4` |
| ROM data bank $06 | $B0BE | 8 | Item distribution at row five of the table starting at $B096. The nonzero weights are 178 at index zero, 48 at three and 30 at four. | `08:E000`, `08:E003` |
| ROM data bank $06 | $EE38 | 16 | Eight signed horizontal velocities in subpixels per update. In row order they are -512, -256, 128, 384, -640, -384, 256 and 512. | `01:F0C9`, `01:F0CD` |
| ROM data bank $06 | $EE48 | 16 | Eight initial upward velocities in subpixels per update. In row order they are 768, 1024, 1408, 640, 896, 1152, 1280 and 512. | `01:F0D6`, `01:F0DA` |
| Type 1 fragment D=$1818 + $20 times slot | +$0A | 1 | Type 1 ID $2B, dispatched from a separate forty-record pool. | `02:C139`, `00:D018` |
| Type 1 fragment D=$1818 + $20 times slot | +$0B | 1 | Initially selector OR $80. Initialization masks it to index the descriptor, then overwrites it with (slot minus $1818) AND $20 for alternating draws. | `02:C141`, `01:F085`, `01:F0E8`, `01:F12A` |
| Type 1 fragment D=$1818 + $20 times slot | +$0C | 2 | Zero suppresses optional bounce. This is independent of the body link at the same offset. | `02:C151`, `01:F0F3` |
| Type 1 fragment D=$1818 + $20 times slot | +$10 | 1 | Age counter used with slot parity to request alternating display visits. | `01:F0B8`, `01:F10A`, `01:F127` |
| Type 1 fragment D=$1818 + $20 times slot | +$1A | 2 | Signed X speed in subpixels per visit. | `01:F0D0`, `00:D936`, `00:D9B4` |
| Type 1 fragment D=$1818 + $20 times slot | +$1C | 2 | Signed upward speed. Gravity is subtracted before subtracting the updated speed from screen Y. | `01:F0DD`, `00:D928`, `00:D9CA` |
| Type 1 fragment D=$1818 + $20 times slot | +$1E | 2 | The word $0030 sets byte gravity 48 and byte horizontal deceleration zero. | `01:F0C3`, `00:D91D`, `00:D92B` |
| Type 0 pickup D=$1518 + $30 times slot | +$0B | 1 | Generated pickup subtype. One selects two weapon-energy units and zero selects eight when collected. | `08:DFE1`, `01:D2B9`, `01:D2BF` |
| Type 0 pickup D=$1518 + $30 times slot | +$27 | 1 | Energy refill count. One $0100 increment consumes a unit on the ordinary four-tick path. | `01:D2C1`, `01:D329`, `01:D353` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FC02` | `7C FD` | `00` | `00:FD7C` | `00:D225` | ID $3A at byte offset $74 in the type 3 directory. |
| `00:FD7D` | `59 A8 03` | encoded | `03:A859` | `00:FD7C` | Long call to the Barrier Attacker. |
| `03:A85E` | `66 A8` | `03` | `03:A866` | `03:A85B` | Lifecycle zero initializes the body. |
| `03:A860` | `BA A8` | `03` | `03:A8BA` | `03:A85B` | Lifecycle two runs controller and contacts. |
| `03:A862` | `EC A9` | `03` | `03:A9EC` | `03:A85B` | Lifecycle four releases the linked slot. |
| `03:A864` | `F0 A9` | `03` | `03:A9F0` | `03:A85B` | Lifecycle six selects the display-only branch. |
| `03:A90D` | `15 A9` | `03` | `03:A915` | `03:A8C6` | Action zero opens. |
| `03:A90F` | `3A A9` | `03` | `03:A93A` | `03:A8C6` | Action two patrols. |
| `03:A911` | `94 A9` | `03` | `03:A994` | `03:A8C6` | Action four turns. |
| `03:A913` | `BC A9` | `03` | `03:A9BC` | `03:A8C6` | Action six recovers. |
| `03:A91A` | `1E A9` | `03` | `03:A91E` | `03:A917` | Opening phase zero arms the field. |
| `03:A91C` | `2B A9` | `03` | `03:A92B` | `03:A917` | Opening phase two advances. |
| `03:A94A` | `4E A9` | `03` | `03:A94E` | `03:A93C` | Patrol phase zero writes speed only. |
| `03:A94C` | `6F A9` | `03` | `03:A96F` | `03:A93C` | Patrol phase two integrates before comparing. |
| `03:A9C1` | `C7 A9` | `03` | `03:A9C7` | `03:A9BE` | Recovery phase zero loads thirty. |
| `03:A9C3` | `D6 A9` | `03` | `03:A9D6` | `03:A9BE` | Recovery phase two holds. |
| `03:A9C5` | `DF A9` | `03` | `03:A9DF` | `03:A9BE` | Recovery phase four closes. |
| `03:A8CA` | `FE A9` | `03` | `03:A9FE` | `03:A8C9` | Guard and field processing after action dispatch. |
| `03:AA11` | `7E AA` | `03` | `03:AA7E` | `03:AA10` | Return the first descriptor offset with A16. |
| `03:AA26` | `78 AA` | `03` | `03:AA78` | `03:AA25` | Advance to the upper guard offset. |
| `03:AA43` | `7E AA` | `03` | `03:AA7E` | `03:AA42` | Scale the field index and set Z on zero. |
| `03:AA6D` | `78 AA` | `03` | `03:AA78` | `03:AA6C` | Advance to the core offset. |
| `03:A8F1` | `F0 E0 08` | encoded | `08:E0F0` | `03:A8F0` | Common effect request before fragments. |
| `03:A8FB` | `25 C1 02` | encoded | `02:C125` | `03:A8FA` | Ten independent fragment attempts. |
| `03:A905` | `F5 DF 08` | encoded | `08:DFF5` | `03:A904` | Weighted item decision using row five. |
| `03:A9ED` | `4B DB 00` | encoded | `00:DB4B` | `03:A9EC` | Release the linked row and record. |
| `02:C12E` | `97 DA 00` | encoded | `00:DA97` | `02:C12D` | Find a free type 1 slot before drawing a facing bit. |
| `02:C145` | `42 CB 08` | encoded | `08:CB42` | `02:C144` | One RNG advance per successfully allocated fragment. |
| `00:F6A9` | `AE F7` | `00` | `00:F7AE` | `00:D01C` | Type 1 ID $2B at offset $56. |
| `00:F7AF` | `68 F0 01` | encoded | `01:F068` | `00:F7AE` | Long call to the independent fragment controller. |
| `01:F0C6` | `42 CB 08` | encoded | `08:CB42` | `01:F0C5` | Child horizontal speed draw. |
| `01:F0D3` | `42 CB 08` | encoded | `08:CB42` | `01:F0D2` | Child vertical speed draw. |
| `08:DFFB` | `42 CB 08` | encoded | `08:CB42` | `08:DFFA` | Single post-fragment drop draw. |
| `08:E00D` | `35 E0` | `08` | `08:E035` | `08:E00A` | Outcome zero has no item. |
| `08:E013` | `21 E0` | `08` | `08:E021` | `08:E00A` | Outcome three uses subtype one. |
| `08:E015` | `1D E0` | `08` | `08:E01D` | `08:E00A` | Outcome four uses subtype zero. |
| `08:E024` | `CB DF` | `08` | `08:DFCB` | `08:E023` | Both nonempty outcomes select type 0 ID one. |
| `08:DFD1` | `7D DA 00` | encoded | `00:DA7D` | `08:DFD0` | Item allocator, separate from the fragments. |
| `00:F59C` | `D1 F5` | `00` | `00:F5D1` | `00:D005` | Type 0 ID-one item entry. |
| `00:F5D2` | `5E D1 01` | encoded | `01:D15E` | `00:F5D1` | Pickup actor controller. |
| `01:D169` | `98 D1` | `01` | `01:D198` | `01:D160` | Active item lifecycle, dispatching actions at $01:D1AC. |
| `01:D1B7` | `A5 D2` | `01` | `01:D2A5` | `01:D1AE` | Pickup action six enters the collection sequence. |
| `01:D2AA` | `B0 D2` | `01` | `01:D2B0` | `01:D2A7` | Initialize the energy count. |
| `01:D2AC` | `0F D3` | `01` | `01:D30F` | `01:D2A7` | Apply a unit on the four-count timer. |
| `08:DB79` | `7D DB` | `08` | `08:DB7D` | `08:DADF` | Response $80 dispatches through index zero to reflection. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D1C1

Ordinary type 3 scan.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18        ; First of fifteen $40-byte records.
00:D1C6  16   8   TCD               ; D is this slot base. SEP selects byte registers for the handler.
00:D1C7  16   8   SEP #$30
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0      ; Skip an inactive record.
00:D1CD   8   8   JSR $D211         ; Save previous position and dispatch.
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE      ; A changed pass flag can switch to the restricted scan.
00:D1D5   8   8   REP #$21
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040        ; Advance by $40 bytes.
00:D1DB  16   8   CMP #$10D8
00:D1DE  16   8   BCC $00:D1C6      ; Stop before $10D8.
00:D1E0  16   8   SEP #$30
00:D1E2   8   8   RTS
```

### 00:D211

Use the actor ID as a word table index.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Copy integer X and Y to +$22 and +$24 before the update.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24
00:D21B  16   8   SEP #$20          ; The restricted path can enter here without the copy.
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear bit 7 in +$0E before dispatch.
00:D221   8   8   LDA $0A
00:D223   8   8   ASL A             ; Unsigned ID $3A doubles to byte offset $74.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Read the bank $00 word at $00:FC02.
```

### 00:FD7C

Forward the actor record to bank $03.

```asm
; Source    M   X   Instruction       Interpretation
00:FD7C   8   8   JSL $03A859       ; The long call selects $03:A859. The veneer returns to the scan by RTS after the actor returns.
00:FD80   8   8   RTS
```

### 03:A859

Select the actor lifecycle using an unscaled byte.

```asm
; Source    M   X   Instruction       Interpretation
03:A859   8   8   LDX $01
03:A85B   8   8   JMP ($A85E,X)     ; Four bank $03 words at byte offsets 0, 2, 4 and 6. The active route is offset two.
```

### 03:A866

Initialize flags, combat values and the far endpoint.

```asm
; Source    M   X   Instruction       Interpretation
03:A866   8   8   JSL $00DA22       ; The shared initializer returns in byte mode, sets +$28 to three and clears +$1A through +$1F.
03:A86A   8   8   LDA $11
03:A86C   8   8   AND #$BF          ; Strip the inherited facing bit before adding bits $30.
03:A86E   8   8   ORA #$30
03:A870   8   8   STA $33           ; Save the resulting mask at +$33. The next store initializes +$11 with it.
03:A872   8   8   STA $11
03:A874   8   8   LDA $0B
03:A876   8   8   AND #$40          ; Only bit 6 of placement contributes to facing.
03:A878   8   8   ORA $11
03:A87A   8   8   STA $11           ; Keep this bit in +$11, outside the saved mask.
03:A87C   8   8   LDA #$02
03:A87E   8   8   STA $27           ; Set core HP to two.
03:A880   8   8   LDA #$02
03:A882   8   8   STA $26           ; Set contact damage to two.
03:A884   8   8   STZ $35           ; Start with field absent and core lock zero.
03:A886   8   8   STZ $37
03:A888   8   8   LDA #$04
03:A88A   8   8   STA $12           ; Set +$12 to four for the shared display path.
03:A88C   8   8   LDA $0B
03:A88E   8   8   AND #$0F          ; Use the low placement nibble and double it to form a word offset. No local upper-bound test follows.
03:A890   8   8   ASL A
03:A891   8   8   TAX
03:A892   8   8   REP #$21          ; REP selects word A and clears carry. X remains a byte.
03:A894  16   8   LDA $D2EE,X       ; Read $06:D2EE plus the byte offset. Four distance words precede the fragment selectors.
03:A897  16   8   BIT $10           ; A word BIT on +$10 tests bit 6 of +$11 through V.
03:A899  16   8   BVS $03:A89F      ; Keep the distance positive when facing right.
03:A89B  16   8   EOR #$FFFF
03:A89E  16   8   INC A             ; Complete two's complement negation for leftward movement. Neither instruction changes carry.
03:A89F  16   8   ADC $05           ; Add the signed displacement to integer X modulo 65536.
03:A8A1  16   8   STA $38           ; Initialize both endpoints with the far coordinate.
03:A8A3  16   8   STA $3A
03:A8A5  16   8   LDA $05
03:A8A7  16   8   BIT $10
03:A8A9  16   8   BVS $03:A8AF      ; For a right start replace the left bound with the placement X.
03:A8AB  16   8   STA $3A           ; For a left start replace the right bound with the placement X.
03:A8AD  16   8   BRA $03:A8B1      ; Skip the right-start store.
```

### 03:A8AF

Rightward start.

```asm
; Source    M   X   Instruction       Interpretation
03:A8AF  16   8   STA $38           ; Store the original placement X as the left endpoint.
```

### 03:A8B1

Enable the controller on a later visit.

```asm
; Source    M   X   Instruction       Interpretation
03:A8B1  16   8   SEP #$20
03:A8B3   8   8   LDA #$02
03:A8B5   8   8   STA $01           ; Set lifecycle two.
03:A8B7   8   8   STZ $02           ; Select opening action zero. Return before the first opening request.
03:A8B9   8   8   RTL
```

### 03:A8BA

Run behavior before collision and consume the core lock on this visit.

```asm
; Source    M   X   Instruction       Interpretation
03:A8BA   8   8   JSL $00D813       ; Use the $00:D813 unsigned camera window before movement.
03:A8BE   8   8   BCS $03:A908      ; Carry set schedules lifecycle four without effect, fragments or drop.
03:A8C0   8   8   LDA $33
03:A8C2   8   8   TSB $11           ; Restore saved mask bits without clearing current facing.
03:A8C4   8   8   LDX $02
03:A8C6   8   8   JSR ($A90D,X)     ; Read the action table at $03:A90D. These eight bytes are data.
03:A8C9   8   8   JSR $A9FE         ; Process guards and the optional field, saving the original core HP.
03:A8CC   8   8   LDA $34
03:A8CE   8   8   STA $27           ; Restore core HP even on a field break.
03:A8D0   8   8   LDA #$01
03:A8D2   8   8   STA $28           ; Select common weapon row one for the core.
03:A8D4   8   8   LDA $37
03:A8D6   8   8   BEQ $03:A8DC      ; Run core contact and weapon checks only if the timer was already zero.
03:A8D8   8   8   DEC $37           ; A newly assigned $10 lock falls to $0F during the same visit. The 1-to-0 decrement also skips the core.
03:A8DA   8   8   BRA $03:A8EC      ; Continue directly to the display and visibility service.
```

### 03:A8DC

Resolve the exposed core and classify its response.

```asm
; Source    M   X   Instruction       Interpretation
03:A8DC   8   8   JSL $08D752       ; Check player or vehicle contact before scanning the weapon records.
03:A8E0   8   8   JSL $08D79A       ; The shared weapon service returns a response byte, with zero including reflected contacts.
03:A8E4   8   8   BEQ $03:A8EC      ; Zero bypasses the hit branch.
03:A8E6   8   8   BMI $03:A8F0      ; A negative result begins the death sequence.
03:A8E8   8   8   LDA #$0E
03:A8EA   8   8   TRB $11           ; The positive result clears bits 1..3 of +$11.
03:A8EC   8   8   JML $00D859       ; Recalculate display eligibility for the next pass.
```

### 03:A8F0

Fatal core response requests one effect, ten fragments and one drop decision.

```asm
; Source    M   X   Instruction       Interpretation
03:A8F0   8   8   JSL $08E0F0       ; Request the effect before any fragment tries to allocate from the same pool.
03:A8F4   8   8   LDX #$09          ; Loop from index nine through zero.
03:A8F6   8   8   PHX               ; Preserve the byte index because the allocator uses X16.
03:A8F7   8   8   LDA $D2F6,X       ; Read $06:D2FF down to $06:D2F6. Selector order is $6E,$6E,$6D,$6D,$6C,$6C,$6B,$6B,$6A,$69.
03:A8FA   8   8   JSL $02C125       ; Attempt a new child. Allocation failure does not stop or retry this selector.
03:A8FE   8   8   PLX
03:A8FF   8   8   DEX
03:A900   8   8   BPL $03:A8F6      ; Loop while the decremented byte is nonnegative.
03:A902   8   8   LDA #$05          ; Use selector five after all ten attempts.
03:A904   8   8   JSL $08DFF5       ; Call the item-row chooser, then fall through to deferred cleanup.
```

### 03:A908

Schedule disposal on the following eligible actor pass.

```asm
; Source    M   X   Instruction       Interpretation
03:A908   8   8   LDA #$04
03:A90A   8   8   STA $01           ; Set lifecycle $04. The header is still occupied on return.
03:A90C   8   8   RTL
```

### 03:A9EC

Lifecycle four releases the event.

```asm
; Source    M   X   Instruction       Interpretation
03:A9EC   8   8   JML $00DB4B       ; Tail call the shared link clear and local header cleanup.
```

### 03:A9F0

Lifecycle six requests animation zero.

```asm
; Source    M   X   Instruction       Interpretation
03:A9F0   8   8   LDA #$00
03:A9F2   8   8   JSL $08C690       ; Use the shared selector service.
03:A9F6   8   8   LDA $33
03:A9F8   8   8   TSB $11           ; Restore the saved flag mask.
03:A9FA   8   8   JML $00D859       ; Tail call display logic. This entry does not run patrol or collision.
```

### 03:A915

Opening substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:A915   8   8   LDX $03
03:A917   8   8   JMP ($A91A,X)     ; Use byte offsets 0 and 2 for setup and advancement.
```

### 03:A91E

Arm the field on the opening setup visit.

```asm
; Source    M   X   Instruction       Interpretation
03:A91E   8   8   LDA #$01
03:A920   8   8   JSL $08C690       ; Install selector one. The shared animation routine saves and restores the caller widths.
03:A924   8   8   LDA #$02
03:A926   8   8   STA $35           ; Write two as the field-present flag. The pose also needs a nonzero field rectangle.
03:A928   8   8   STA $03           ; Advance to the marker wait.
03:A92A   8   8   RTS
```

### 03:A92B

Advance the opening until the script marker.

```asm
; Source    M   X   Instruction       Interpretation
03:A92B   8   8   JSL $08C673       ; Advance the existing script once.
03:A92F   8   8   LDA $0F
03:A931   8   8   BPL $03:A939      ; Keep opening while +$0F bit 7 is clear.
03:A933   8   8   LDA #$02
03:A935   8   8   STA $02           ; Select patrol on marker.
03:A937   8   8   STZ $03           ; Clear its substate to request setup on the next visit.
03:A939   8   8   RTS
```

### 03:A93A

Check field loss after either patrol operation.

```asm
; Source    M   X   Instruction       Interpretation
03:A93A   8   8   LDX $03
03:A93C   8   8   JSR ($A94A,X)     ; Select setup or movement using the two-word table.
03:A93F   8   8   LDA $35
03:A941   8   8   BNE $03:A949      ; A nonzero field flag preserves any action already selected by movement.
03:A943   8   8   LDA #$06
03:A945   8   8   STA $02           ; A previously cleared field overrides even a pending turn with recovery.
03:A947   8   8   STZ $03           ; Initialize recovery on the next visit.
03:A949   8   8   RTS
```

### 03:A94E

Write patrol speed without moving yet.

```asm
; Source    M   X   Instruction       Interpretation
03:A94E   8   8   LDA #$02
03:A950   8   8   JSL $08C690       ; Select script two.
03:A954   8   8   REP #$20
03:A956  16   8   LDA #$0200
03:A959  16   8   BIT $10
03:A95B  16   8   BVS $03:A960      ; A word BIT tests bit 6 of +$11. Right keeps $0200, left selects $FE00.
03:A95D  16   8   LDA #$FE00
03:A960  16   8   STA $1A           ; Set signed 8.8 X velocity to plus or minus two pixels.
03:A962  16   8   STZ $1C           ; Clear the vertical velocity word.
03:A964  16   8   SEP #$20
03:A966   8   8   STZ $1F           ; Clear both byte accelerations.
03:A968   8   8   STZ $1E
03:A96A   8   8   LDA #$02
03:A96C   8   8   STA $03           ; Enable integration on later patrol visits.
03:A96E   8   8   RTS
```

### 03:A96F

Move first and test the left endpoint strictly.

```asm
; Source    M   X   Instruction       Interpretation
03:A96F   8   8   JSL $08C673       ; Advance script two.
03:A973   8   8   JSL $00D9E3       ; $00:D9E3 adds the signed velocity to the full 24-bit X coordinate and restores status.
03:A977   8   8   BIT $11           ; Latch the current facing in V before widening A.
03:A979   8   8   REP #$20
03:A97B  16   8   LDA $05
03:A97D  16   8   BVS $03:A985      ; Right-facing motion compares the right endpoint.
03:A97F  16   8   CMP $38
03:A981  16   8   BCC $03:A989      ; Use unsigned carry clear for X strictly below the left bound.
03:A983  16   8   BRA $03:A991      ; Equality still continues left.
```

### 03:A985

Use an inclusive right endpoint.

```asm
; Source    M   X   Instruction       Interpretation
03:A985  16   8   CMP $3A
03:A987  16   8   BCC $03:A991      ; X below the right endpoint keeps moving. Equality requests a turn.
```

### 03:A989

Set a turn request before the field check.

```asm
; Source    M   X   Instruction       Interpretation
03:A989  16   8   SEP #$20
03:A98B   8   8   LDA #$04
03:A98D   8   8   STA $02           ; Set action four.
03:A98F   8   8   STZ $03           ; Reset turn phase.
03:A991   8   8   SEP #$20          ; Both endpoint branches return with byte A.
03:A993   8   8   RTS
```

### 03:A994

Turn setup.

```asm
; Source    M   X   Instruction       Interpretation
03:A994   8   8   LDA $03
03:A996   8   8   BNE $03:A9A7      ; A nonzero substate enters the countdown.
03:A998   8   8   LDA #$04
03:A99A   8   8   STA $36           ; Seed four before the first advancing visit.
03:A99C   8   8   LDA #$04
03:A99E   8   8   JSL $08C690       ; Select script four.
03:A9A2   8   8   LDA #$02
03:A9A4   8   8   STA $03           ; Enable countdown.
03:A9A6   8   8   RTS
```

### 03:A9A7

Reverse after four advances while retaining the old stored speed.

```asm
; Source    M   X   Instruction       Interpretation
03:A9A7   8   8   JSL $08C673       ; Advance once on each turn tick.
03:A9AB   8   8   DEC $36
03:A9AD   8   8   BNE $03:A9BB      ; Only zero changes facing.
03:A9AF   8   8   LDA $11
03:A9B1   8   8   EOR #$40
03:A9B3   8   8   STA $11           ; Toggle bit 6 without touching the stored velocity.
03:A9B5   8   8   LDA #$02
03:A9B7   8   8   STA $02           ; Return to patrol setup. No position integration here.
03:A9B9   8   8   STZ $03           ; Clear the patrol phase.
03:A9BB   8   8   RTS
```

### 03:A9BC

Recovery substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:A9BC   8   8   LDX $03
03:A9BE   8   8   JMP ($A9C1,X)     ; Read one of three bank $03 words at byte offsets 0, 2 and 4.
```

### 03:A9C7

Set a thirty-visit recovery hold.

```asm
; Source    M   X   Instruction       Interpretation
03:A9C7   8   8   LDA #$03
03:A9C9   8   8   JSL $08C690       ; Install script three.
03:A9CD   8   8   LDA #$1E
03:A9CF   8   8   STA $36           ; Write thirty at +$36.
03:A9D1   8   8   LDA #$02
03:A9D3   8   8   STA $03           ; Enter the holding substate.
03:A9D5   8   8   RTS
```

### 03:A9D6

Leave the animation paused during countdown.

```asm
; Source    M   X   Instruction       Interpretation
03:A9D6   8   8   DEC $36
03:A9D8   8   8   BNE $03:A9DE      ; The thirty decrements include the zero visit. No script advance occurs in this handler.
03:A9DA   8   8   LDA #$04
03:A9DC   8   8   STA $03           ; Select closing substate four.
03:A9DE   8   8   RTS
```

### 03:A9DF

Return to opening only at the closing marker.

```asm
; Source    M   X   Instruction       Interpretation
03:A9DF   8   8   JSL $08C673       ; Resume animation advancement.
03:A9E3   8   8   LDA $0F
03:A9E5   8   8   BPL $03:A9EB      ; Continue until bit 7 is set.
03:A9E7   8   8   STZ $02           ; Select opening and clear its phase. The field is rearmed by the next setup.
03:A9E9   8   8   STZ $03
03:A9EB   8   8   RTS
```

### 03:A9FE

Build a temporary one-HP receiver and unpack the pose selector.

```asm
; Source    M   X   Instruction       Interpretation
03:A9FE   8   8   LDA $27
03:AA00   8   8   STA $34           ; Save the original body HP, including its high status bit.
03:AA02   8   8   LDA #$01
03:AA04   8   8   STA $27           ; Use temporary HP one during guard and field processing.
03:AA06   8   8   LDA $0F
03:AA08   8   8   AND #$7F          ; Mask off the end marker. The reviewed scripts use indices zero through seven.
03:AA0A   8   8   TAX
03:AA0B   8   8   LDA $D29B,X       ; Read a packed selector byte from bank $06.
03:AA0E   8   8   STA $3C           ; Preserve all four pairs of bits in mutable scratch.
03:AA10   8   8   JSR $AA7E         ; Return A16 containing five times the low pair.
```

### 03:AA13

Test the lower guard first.

```asm
; Source    M   X   Instruction       Interpretation
03:AA13  16   8   CLC
03:AA14  16   8   ADC #$D2B7        ; Add the lower-guard table base to the byte offset.
03:AA17  16   8   STA $20           ; Replace the contact descriptor pointer.
03:AA19  16   8   SEP #$20
03:AA1B   8   8   STZ $28           ; Use common row zero for both guards.
03:AA1D   8   8   JSL $08D752       ; Check player or vehicle contact first.
03:AA21   8   8   JSL $08D79A       ; Run the weapon scan on this rectangle.
03:AA25   8   8   JSR $AA78         ; Shift to the second pair. The helper returns word A.
```

### 03:AA28

Test the upper guard and locate the field pair.

```asm
; Source    M   X   Instruction       Interpretation
03:AA28  16   8   CLC
03:AA29  16   8   ADC #$D2A3        ; Use the five-byte upper guard records.
03:AA2C  16   8   STA $20           ; Install this descriptor before the two checks.
03:AA2E  16   8   SEP #$20
03:AA30   8   8   JSL $08D752       ; Check body contact.
03:AA34   8   8   JSL $08D79A       ; Check weapon contact independently.
03:AA38   8   8   LSR $3C           ; Two more shifts align original bits 4 and 5.
03:AA3A   8   8   LSR $3C
03:AA3C   8   8   LDA $35
03:AA3E   8   8   BEQ $03:AA6C      ; When the field is absent skip directly to the core selector.
03:AA40   8   8   LDA $3C
03:AA42   8   8   JSR $AA7E         ; Return five times the field index with A16.
```

### 03:AA45

Gate the field by its pose index.

```asm
; Source    M   X   Instruction       Interpretation
03:AA45  16   8   BEQ $03:AA6A      ; A zero offset skips the field and restores byte A at $AA6A.
03:AA47  16   8   CLC
03:AA48  16   8   ADC #$D2DA        ; Select a nonzero five-byte descriptor at base $D2DA.
03:AA4B  16   8   STA $20           ; Use the field for the next pair of checks.
03:AA4D  16   8   SEP #$20
```

### 03:AA4F

A nonzero field response prevents the normal core checks.

```asm
; Source    M   X   Instruction       Interpretation
03:AA4F   8   8   LDA #$0C
03:AA51   8   8   STA $28           ; Use common row twelve.
03:AA53   8   8   JSL $08D752       ; Check player or vehicle contact before the weapon scan.
03:AA57   8   8   JSL $08D79A       ; Read the response in A8.
03:AA5B   8   8   BEQ $03:AA6A      ; Zero includes reflection. Continue to the core descriptor.
03:AA5D   8   8   LDA #$2C
03:AA5F   8   8   JSL $00851E       ; Call the system service on a nonzero result.
03:AA63   8   8   STZ $35           ; Clear the field-present flag.
03:AA65   8   8   LDA #$10
03:AA67   8   8   STA $37           ; Load sixteen. The caller immediately decrements it once.
03:AA69   8   8   RTS
```

### 03:AA6A

Select the high pair for the core.

```asm
; Source    M   X   Instruction       Interpretation
03:AA6A  16   8   SEP #$20          ; The zero-index branch arrives in A16. A zero response can also arrive in A8. The absent-field path jumps straight to $AA6C.
03:AA6C   8   8   JSR $AA78         ; Shift once more and return a word offset.
```

### 03:AA6F

Install the core descriptor before returning.

```asm
; Source    M   X   Instruction       Interpretation
03:AA6F  16   8   CLC
03:AA70  16   8   ADC #$D2CB        ; Add the core table base. The eight selector bytes only reach core indices zero through two.
03:AA73  16   8   STA $20           ; Install the five-byte record in +$20.
03:AA75  16   8   SEP #$20          ; Restore byte A for the actor logic.
03:AA77   8   8   RTS
```

### 03:AA78

Discard a consumed two-bit column.

```asm
; Source    M   X   Instruction       Interpretation
03:AA78   8   8   LDA $3C
03:AA7A   8   8   LSR A
03:AA7B   8   8   LSR A
03:AA7C   8   8   STA $3C           ; Store the remaining bits before scaling the current pair.
```

### 03:AA7E

Convert two selector bits into a descriptor displacement.

```asm
; Source    M   X   Instruction       Interpretation
03:AA7E   8   8   AND #$03          ; Isolate a two-bit value.
03:AA80   8   8   STA $3D           ; Preserve that value as a byte.
03:AA82   8   8   ASL A
03:AA83   8   8   ASL A
03:AA84   8   8   CLC
03:AA85   8   8   ADC $3D           ; Add the original index to four times itself for offsets 0, 5, 10 or 15.
03:AA87   8   8   REP #$20
03:AA89  16   8   AND #$00FF        ; Clear the high byte after widening A. The resulting zero flag is tested by the field caller.
03:AA8C  16   8   RTS
```

### 08:E0F0

Prepare the common effect before the fragment attempts.

```asm
; Source    M   X   Instruction       Interpretation
08:E0F0   8   8   PHP
08:E0F1   8   8   LDA #$23
08:E0F3   8   8   JSL $00851E       ; Call the shared system service. The actor status was saved on entry.
08:E0F7   8   8   REP #$20
08:E0F9  16   8   LDA $05
08:E0FB  16   8   STA $0000         ; Save integer X and Y in low scratch.
08:E0FE  16   8   LDA $08
08:E100  16   8   STA $0002
08:E103  16   8   LDA #$0508
08:E106  16   8   STA $0004         ; The low and high bytes supply +$16 and +$0B on the allocated effect.
08:E109  16   8   BRA $08:E0BF      ; Continue to the common allocation path.
```

### 08:E0BF

Try for one type 1 slot.

```asm
; Source    M   X   Instruction       Interpretation
08:E0BF  16   8   REP #$10
08:E0C1  16  16   SEP #$20
08:E0C3   8  16   JSL $00DA97       ; This is the same first-free pool as the ten subsequent fragments.
```

### 08:E0C7

Initialize the common effect if there is room.

```asm
; Source    M   X   Instruction       Interpretation
08:E0C7   8  16   BNE $08:E0EE      ; Pool exhaustion bypasses the effect but still returns to the fragment loop.
08:E0C9   8  16   INC $0000,X
08:E0CC   8  16   LDA #$02
08:E0CE   8  16   STA $000A,X       ; Select effect ID two.
08:E0D1   8  16   LDA $0004
08:E0D4   8  16   STA $0016,X       ; Set effect selector and subtype from the packed scratch word.
08:E0D7   8  16   LDA $0005
08:E0DA   8  16   STA $000B,X
08:E0DD   8  16   STZ $0018,X       ; Clear the local flag.
08:E0E0   8  16   REP #$20
08:E0E2  16  16   LDA $0000
08:E0E5  16  16   STA $0005,X       ; Copy integer X and Y.
08:E0E8  16  16   LDA $0002
08:E0EB  16  16   STA $0008,X
08:E0EE  16  16   PLP               ; Restore the body caller widths.
```

### 08:E0EF

Return to the body.

```asm
; Source    M   X   Instruction       Interpretation
08:E0EF   8   8   RTL               ; The next instruction in this actor is $03:A8F4.
```

### 02:C125

Prepare one independent type 1 fragment.

```asm
; Source    M   X   Instruction       Interpretation
02:C125   8   8   STA $0000         ; Save this iteration's selector outside the actor record.
02:C128   8   8   LDA #$2B
02:C12A   8   8   STA $0001         ; Set child ID $2B.
02:C12D   8   8   JSL $00DA97       ; The pool search returns a word X even though the loop index was one byte.
```

### 02:C131

Initialize the new child only on successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:C131   8  16   BNE $02:C15E      ; No free slot skips all child writes and the random draw.
02:C133   8  16   INC $0000,X       ; Activate the record.
02:C136   8  16   LDA $0001
02:C139   8  16   STA $000A,X       ; Write ID $2B.
02:C13C   8  16   LDA $0000
02:C13F   8  16   ORA #$80          ; Set bit 7 to enable random launch on the first child pass.
02:C141   8  16   STA $000B,X       ; Publish the marked selector at child +$0B.
02:C144   8  16   JSL $08CB42       ; Use one random draw for the facing change.
02:C148   8  16   AND #$40
02:C14A   8  16   EOR $11
02:C14C   8  16   STA $0011,X       ; Copy the parent flags with bit 6 conditionally toggled.
02:C14F   8  16   REP #$20
02:C151  16  16   STZ $000C,X       ; Clear the two-byte bounce height. No parent link is installed.
02:C154  16  16   LDA $05
02:C156  16  16   STA $0005,X       ; Copy the parent integer X and Y. Neither fractional byte is assigned here.
02:C159  16  16   LDA $08
02:C15B  16  16   STA $0008,X
02:C15E  16  16   SEP #$30          ; Restore byte indexes before the parent pulls its loop counter.
02:C160   8   8   RTL
```

### 00:DA97

Scan forty type 1 records in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30          ; Normalize both widths. This listing follows the fragment caller.
00:DA99  16  16   LDX #$1818        ; Begin at $1818.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; A zero first word qualifies. The shared return sets Z and leaves X16.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Increment by $20 bytes.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Stop at $1D18 exclusive.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Return nonzero on exhaustion.
00:DAB0   8  16   RTL
```

### 00:DAFF

Return the selected free record.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP #$22 selects byte A and sets Z. It leaves word X and Y.
00:DB01   8  16   RTL
```

### 00:D008

Reach the debris controller through the ordinary type 1 pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D008   8   8   REP #$20
00:D00A  16   8   LDA #$1818        ; Start of the same forty-slot pool.
00:D00D  16   8   TCD
00:D00E  16   8   SEP #$30
00:D010   8   8   LDA $00
00:D012   8   8   BEQ $00:D01F      ; Skip inactive slots.
00:D014   8   8   LDA #$80
00:D016   8   8   TRB $0E           ; Clear the display high bit.
00:D018   8   8   LDA $0A
00:D01A   8   8   ASL A             ; Twice ID $2B selects byte offset $56.
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; The table word at $00:F6A9 resolves to a long-call wrapper.
00:D01F   8   8   REP #$21
00:D021  16   8   TDC
00:D022  16   8   ADC #$0020
00:D025  16   8   CMP #$1D18
00:D028  16   8   BCC $00:D00D
00:D02A  16   8   SEP #$30
00:D02C   8   8   RTS
```

### 00:F7AE

Fragment veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:F7AE   8   8   JSL $01F068       ; Long call to the common fragment handler. A tail call on first setup may return with wide indexes.
00:F7B2   8   8   RTS
```

### 01:F068

Check first dispatch of the independent fragment.

```asm
; Source    M   X   Instruction       Interpretation
01:F068   8   8   LDA $01
01:F06A   8   8   BEQ $01:F06F      ; A fresh zero +$01 enters initialization.
01:F06C   8   8   JMP $F0F1         ; Later visits use the motion branch.
```

### 01:F06F

Use the marked subtype to select a four-byte record.

```asm
; Source    M   X   Instruction       Interpretation
01:F06F   8   8   INC $01           ; Mark initialization complete.
01:F071   8   8   REP #$20
01:F073  16   8   LDA #$EB38
01:F076  16   8   LDX $0A
01:F078  16   8   CPX #$37
01:F07A  16   8   BNE $01:F07F      ; ID $2B uses base $EB38, skipping the other actor family.
01:F07C  16   8   LDA #$ED34
01:F07F  16   8   STA $0E           ; Save the bank-relative descriptor address.
01:F081  16   8   REP #$10
01:F083  16  16   LDA $0B
01:F085  16  16   AND #$007F        ; Mask bit 7 and discard the adjacent byte before multiplying by four.
01:F088  16  16   ASL A
01:F089  16  16   ASL A
01:F08A  16  16   TAY               ; The six possible selectors $69..$6E address $06:ECDC..ECF3.
01:F08B  16  16   SEP #$20
```

### 01:F0B8

Compute signed launch speeds for the marked selectors.

```asm
; Source    M   X   Instruction       Interpretation
01:F0B8   8  16   STZ $10           ; Reset the child counter.
01:F0BA   8  16   REP #$20
01:F0BC  16  16   BIT $0A           ; Word BIT sees bit 7 of +$0B in N. These requests all take the marked route.
01:F0BE  16  16   BPL $01:F0DF      ; An unmarked request skips both draws.
01:F0C0  16  16   LDA #$0030
01:F0C3  16  16   STA $1E           ; Set downward acceleration to 48 subpixels per update squared and clear horizontal acceleration.
01:F0C5  16  16   JSL $08CB42       ; First launch draw. PHP and PLP in the generator preserve A16 and X16.
01:F0C9  16  16   AND #$000E        ; Use bits 1..3 as even byte offsets from zero through fourteen.
01:F0CC  16  16   TAX
01:F0CD  16  16   LDA $EE38,X
01:F0D0  16  16   STA $1A           ; Store the signed horizontal word.
01:F0D2  16  16   JSL $08CB42       ; Second launch draw, independent of the first index.
01:F0D6  16  16   AND #$000E
01:F0D9  16  16   TAX
01:F0DA  16  16   LDA $EE48,X
01:F0DD  16  16   STA $1C           ; Store initial upward speed.
```

### 01:F0DF

Replace the request byte with slot parity.

```asm
; Source    M   X   Instruction       Interpretation
01:F0DF  16  16   TDC
01:F0E0  16  16   SEC
01:F0E1  16  16   SBC #$1818        ; Subtract the pool base from the child direct page.
01:F0E4  16  16   SEP #$20
01:F0E6   8  16   AND #$20          ; Bit 5 identifies odd versus even physical slot.
01:F0E8   8  16   STA $0B           ; Discard the marked subtype after selecting its record.
01:F0EA   8  16   INY
01:F0EB   8  16   LDA ($0E),Y
01:F0ED   8  16   JML $08C690       ; Request the selected script and return through the common animation routine.
```

### 01:F0F1

Check optional bounce and remove a fragment before moving it out of view.

```asm
; Source    M   X   Instruction       Interpretation
01:F0F1   8   8   REP #$20
01:F0F3  16   8   LDA $0C
01:F0F5  16   8   BEQ $01:F108      ; The emitter cleared +$0C as a word, bypassing the optional bounce branch unless another writer changes it.
01:F0F7  16   8   CMP $08
01:F0F9  16   8   BCS $01:F108
01:F0FB  16   8   STA $08
01:F0FD  16   8   STZ $0C
01:F0FF  16   8   LDA $1C
01:F101  16   8   EOR #$FFFF
01:F104  16   8   INC A
01:F105  16   8   LSR A
01:F106  16   8   STA $1C
01:F108  16   8   SEP #$20
01:F10A   8   8   INC $10           ; Increment the byte counter before culling.
01:F10C   8   8   JSL $00D813
01:F110   8   8   BCC $01:F11F      ; A point still within the active bounds proceeds to movement.
01:F112   8   8   LDA $0A
01:F114   8   8   CMP #$08
01:F116   8   8   BNE $01:F11B      ; ID $2B skips the special ID-eight counter.
01:F118   8   8   DEC $0A0D
01:F11B   8   8   JML $00DB5C       ; Clear the child slot directly, without releasing a source row.
```

### 01:F11F

Move, advance and alternate visibility by slot parity.

```asm
; Source    M   X   Instruction       Interpretation
01:F11F   8   8   JSL $00D919       ; Subtract gravity from stored upward speed before integrating X and Y.
01:F123   8   8   JSL $08C673       ; Advance the animation once after motion.
01:F127   8   8   LDA $10
01:F129   8   8   LSR A             ; Counter bit zero becomes carry.
01:F12A   8   8   LDX $0B
01:F12C   8   8   BEQ $01:F132      ; Even slots use the opposite parity test.
01:F12E   8   8   BCS $01:F138      ; Odd slots skip drawing on odd counter values.
01:F130   8   8   BRA $01:F134      ; Otherwise run the draw-window check.
```

### 01:F132

Even-slot visibility gate.

```asm
; Source    M   X   Instruction       Interpretation
01:F132   8   8   BCC $01:F138      ; Even slots skip even counter values.
```

### 01:F134

Test fragment visibility.

```asm
; Source    M   X   Instruction       Interpretation
01:F134   8   8   JML $00D859       ; Tail call the smaller display window without changing slot lifetime.
```

### 01:F138

End a non-drawing visit.

```asm
; Source    M   X   Instruction       Interpretation
01:F138   8   8   RTL               ; An alternating skip keeps the record alive.
```

### 08:DFF5

Select one weighted item outcome from the byte drawn after the fragment loop.

```asm
; Source    M   X   Instruction       Interpretation
08:DFF5   8   8   ASL A             ; Three shifts scale the row number by eight.
08:DFF6   8   8   ASL A
08:DFF7   8   8   ASL A
08:DFF8   8   8   DEC A             ; Set X to one before the selected row. For five, the first INX reaches $28.
08:DFF9   8   8   TAX
08:DFFA   8   8   JSL $08CB42       ; One new random byte for the drop, after the per-success facing draws.
08:DFFE   8   8   INX
08:DFFF   8   8   SEC
08:E000   8   8   SBC $B096,X       ; Subtract successive weights in bank $06. The fifth row begins at $06:B0BE with decimal weights 178,0,0,48,30,0,0,0.
08:E003   8   8   BCS $08:DFFE      ; Continue on no borrow. Zero weights are never selected. The positive weights sum to 256, so any byte terminates here.
08:E005   8   8   TXA
08:E006   8   8   AND #$07          ; Use the low three bits of the selected index.
08:E008   8   8   ASL A
08:E009   8   8   TAX
08:E00A   8   8   JMP ($E00D,X)     ; Read a program-bank word at twice the outcome. This row reaches offsets zero, six and eight only.
```

### 08:E035

First interval returns without a pickup.

```asm
; Source    M   X   Instruction       Interpretation
08:E035   8   8   RTL               ; Input byte $00..$B1 selects no allocation.
```

### 08:E01D

Last nonempty interval requests subtype zero.

```asm
; Source    M   X   Instruction       Interpretation
08:E01D   8   8   LDA #$00          ; Input $E2..$FF reaches this entry, thirty of the 256 byte values.
08:E01F   8   8   BRA $08:E023      ; Share the type 0 ID one item constructor.
```

### 08:E021

Middle interval requests subtype one.

```asm
; Source    M   X   Instruction       Interpretation
08:E021   8   8   LDA #$01          ; Input $B2..$E1 selects subtype one, forty-eight of the 256 byte values.
08:E023   8   8   JMP $DFCB         ; Jump into the allocation service, preserving the long return to the dying actor.
```

### 08:DFCB

Attempt the selected ID-one item in the separate type 0 pool.

```asm
; Source    M   X   Instruction       Interpretation
08:DFCB   8   8   REP #$10
08:DFCD   8  16   STA $0000         ; Save the subtype in low WRAM.
08:DFD0   8  16   JSL $00DA7D       ; Search sixteen $30-byte records beginning at $1518. The search returns A8 and X16.
08:DFD4   8  16   BNE $08:DFF2      ; Pool failure discards the selected outcome with no redraw.
08:DFD6   8  16   INC $0000,X       ; Activate the new record.
08:DFD9   8  16   LDA #$01
08:DFDB   8  16   STA $000A,X       ; Both nonempty intervals use ID $01.
08:DFDE   8  16   LDA $0000
08:DFE1   8  16   STA $000B,X       ; Copy the selected subtype to +$0B.
08:DFE4   8  16   REP #$20
08:DFE6  16  16   LDA $05
08:DFE8  16  16   STA $0005,X       ; Copy the actor integer X and Y.
08:DFEB  16  16   LDA $08
08:DFED  16  16   STA $0008,X
08:DFF0  16  16   SEP #$20
08:DFF2   8  16   SEP #$10          ; Restore byte indexes on both exits.
08:DFF4   8   8   RTL
```

### 00:DA7D

Find a free type 0 item slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7D   8  16   REP #$30
00:DA7F  16  16   LDX #$1518        ; Start at $1518.
00:DA82  16  16   LDA $0000,X
00:DA85  16  16   BEQ $00:DAFF      ; Test both leading bytes for zero.
00:DA87  16  16   TXA
00:DA88  16  16   CLC
00:DA89  16  16   ADC #$0030        ; Move one $30-byte record.
00:DA8C  16  16   TAX
00:DA8D  16  16   CPX #$1818
00:DA90  16  16   BCC $00:DA82      ; Stop before $1818.
00:DA92  16  16   SEP #$20
00:DA94   8  16   LDA #$01          ; Return Z clear on exhaustion.
00:DA96   8  16   RTL
```

### 00:CFF1

Follow the item dispatch using ID one.

```asm
; Source    M   X   Instruction       Interpretation
00:CFF1   8   8   REP #$20
00:CFF3  16   8   LDA $05
00:CFF5  16   8   STA $22           ; Preserve previous integer position.
00:CFF7  16   8   LDA $08
00:CFF9  16   8   STA $24
00:CFFB  16   8   SEP #$20
00:CFFD   8   8   LDA #$80
00:CFFF   8   8   TRB $0E           ; Clear the leading display bit.
00:D001   8   8   LDA $0A
00:D003   8   8   ASL A             ; Double ID one to select the second word.
00:D004   8   8   TAX
00:D005   8   8   JMP ($F59A,X)     ; Transfer to the wrapper at $00:F5D1.
```

### 00:F5D1

Type 0 ID-one wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:F5D1   8   8   JSL $01D15E       ; Select the controller associated with weapon energy.
00:F5D5   8   8   RTS
```

### 01:D15E

Choose the pickup lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
01:D15E   8   8   LDX $01
01:D160   8   8   JSR ($D167,X)     ; Use +$01 as a byte offset.
01:D163   8   8   JSR $D3ED         ; Refresh its contact descriptor after the lifecycle call.
01:D166   8   8   RTL
```

### 01:D1AC

Select the active pickup action.

```asm
; Source    M   X   Instruction       Interpretation
01:D1AC   8   8   LDX $02
01:D1AE   8   8   JMP ($D1B1,X)     ; Action six routes to the collection branch.
```

### 01:D2A5

Select the collection substate.

```asm
; Source    M   X   Instruction       Interpretation
01:D2A5   8   8   LDX $03
01:D2A7   8   8   JMP ($D2AA,X)     ; Use the subtype-dependent collection code when +$03 is zero.
```

### 00:DB4B

Release the linked stage row on deferred retirement.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10          ; Widen X to read the two-byte link.
00:DB4F   8  16   LDX $0C
00:DB51   8  16   BEQ $00:DB5C      ; A null source bypasses the WRAM write.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Select bank $7E temporarily.
00:DB58   8  16   STZ $0000,X       ; Clear one byte at the linked row. The same lifecycle runs for a camera exit and a fatal response.
00:DB5B   8  16   PLB               ; Restore the incoming bank for the local cleanup.
```

### 00:DB5C

Release the record.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8  16   REP #$20
00:DB5E  16  16   STZ $00           ; Clear the leading word, making this slot available.
00:DB60  16  16   STZ $02           ; Clear action and substate.
00:DB62  16  16   STZ $0E           ; Clear display and script flags. Other bytes, including the coordinate fractions, are not cleared here.
00:DB64  16  16   SEP #$20
00:DB66   8  16   RTL
```

### 01:D2B0

Interpret subtype after collection, separately from fixed level items.

```asm
; Source    M   X   Instruction       Interpretation
01:D2B0   8   8   LDA $09FF
01:D2B3   8   8   AND #$7F
01:D2B5   8   8   BEQ $01:D2D1      ; A zero low seven-bit player HP bypasses collection.
01:D2B7   8   8   LDX #$08          ; Start with eight units.
01:D2B9   8   8   LDA $0B
01:D2BB   8   8   AND #$7F
01:D2BD   8   8   BEQ $01:D2C1      ; A zero low seven-bit subtype retains eight. Subtype one replaces this with two.
01:D2BF   8   8   LDX #$02
01:D2C1   8   8   STX $27           ; Store the offered weapon-energy count.
01:D2C3   8   8   LDY $0A0B
01:D2C6   8   8   BEQ $01:D2CE      ; Selection zero needs an alternate target.
01:D2C8   8   8   CPY #$12
01:D2CA   8   8   BCS $01:D2CE      ; Selections at least $12 also need a target.
01:D2CC   8   8   BRA $01:D2D6      ; An ordinary selection proceeds to the capacity check.
```

### 01:D2D6

Check the current weapon and arm the refill.

```asm
; Source    M   X   Instruction       Interpretation
01:D2D6   8   8   LDA $1FB9,Y
01:D2D9   8   8   AND #$3F          ; Inspect only the whole energy units.
01:D2DB   8   8   CMP #$1C
01:D2DD   8   8   BEQ $01:D2CE      ; A full 28-unit target goes back to the alternate selection helper.
01:D2DF   8   8   LDA #$02
01:D2E1   8   8   STA $03           ; Begin the refill phase.
01:D2E3   8   8   LDA #$01
01:D2E5   8   8   STA $1F25         ; Start the temporary pass restrictions during collection.
01:D2E8   8   8   STA $1F26
01:D2EB   8   8   STA $1F27
01:D2EE   8   8   STA $1F28
01:D2F1   8   8   STA $1F29
01:D2F4   8   8   STA $1F2A
01:D2F7   8   8   STA $1F2B         ; The same restriction value reaches all seven flags $1F25 through $1F2B.
01:D2FA   8   8   STA $09E6
01:D2FD   8   8   LDA #$7F
01:D2FF   8   8   STA $1F4F
01:D302   8   8   LDA #$80
01:D304   8   8   TSB $00           ; Set the active high bit on the item.
01:D306   8   8   LDA #$04
01:D308   8   8   STA $26           ; Initialize the four-count timer.
01:D30A   8   8   JSL $08DC64       ; Call the shared collection service.
01:D30E   8   8   RTS
```

### 01:D30F

Confirm the resource unit and ordinary refill cadence.

```asm
; Source    M   X   Instruction       Interpretation
01:D30F   8   8   LDA $09FF
01:D312   8   8   AND #$7F
01:D314   8   8   BEQ $01:D357      ; Leave the refill on zero masked player HP.
01:D316   8   8   DEC $26
01:D318   8   8   BNE $01:D35B      ; Wait for the four-count timer to expire.
01:D31A   8   8   LDA #$04
01:D31C   8   8   STA $26           ; Reset the timer to four.
01:D31E   8   8   LDY $0A0B
01:D321   8   8   REP #$21          ; A16 and clear carry for the energy addition.
01:D323  16   8   LDA $1FB8,Y
01:D326  16   8   AND #$3FFF
01:D329  16   8   ADC #$0100        ; Add $0100, one energy unit.
01:D32C  16   8   CMP #$1C00
01:D32F  16   8   BCC $01:D345      ; The 28-unit cap has its own handling. The subtype count is an offered amount.
```

### 01:D345

Apply the ordinary refill and decrement the count.

```asm
; Source    M   X   Instruction       Interpretation
01:D345  16   8   ORA #$C000
01:D348  16   8   STA $1FB8,Y       ; Write back the energy word with the top two bits set.
01:D34B  16   8   SEP #$20
01:D34D   8   8   LDA #$15
01:D34F   8   8   JSL $008549       ; System service after this refill.
01:D353   8   8   DEC $27           ; Consume one count.
01:D355   8   8   BNE $01:D35B      ; Continue if the count has not expired.
01:D357   8   8   LDA #$04
01:D359   8   8   STA $03           ; Select the release phase.
01:D35B   8   8   RTS
```

### 00:D813

Use the pre-move active window for both body and fragment.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; Unsigned (X minus camera X plus 64) modulo 65536 must be below 384.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; Apply the analogous Y check against 352. The last compare supplies carry.
00:D831  16   8   SEP #$20          ; Return byte A without disturbing carry.
00:D833   8   8   RTL
```

### 00:D859

Separate drawing and future collision eligibility from actor removal.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; Reject outside the tighter width-320 window with a 32-pixel margin.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; The height-256 window adds sixteen before comparing. An accepted point reaches the $81 latch.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Clear the display latch without setting lifecycle four.
00:D87D   8   8   RTL
```

### 00:D87E

Publish an eligible draw point.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Store $81. A subsequent ordinary pass clears bit 7 at $00:D21F, leaving one for collision tests.
```

### 08:D79A

Each descriptor starts a fresh weapon-slot scan.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50          ; Clear V and widen indexes. A remains a byte.
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F
08:D7A0   8  16   STA $27
08:D7A2   8  16   BEQ $08:D7D0      ; Require nonzero masked HP.
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; Require a zero actor inhibit byte.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0      ; Require the surviving +$0E visibility byte.
08:D7AC   8  16   LDX #$10D8        ; Begin at slot $10D8.
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4      ; Skip inactive weapons.
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4      ; Skip nonzero weapon +$30.
08:D7BB   8  16   JSL $08D865       ; Check the current five-byte descriptor.
08:D7BF   8  16   BCC $08:D7C4      ; Continue after a miss.
08:D7C1   8  16   JMP $DA9B         ; Resolve the first overlap for this call.
```

### 08:D7C4

Advance with a $40-byte stride.

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040        ; Advance one weapon record.
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318
08:D7CE  16  16   BCC $08:D7AF      ; Continue below $1318, testing at most nine.
08:D7D0  16  16   SEP #$30
08:D7D2   8   8   LDA #$00          ; Return zero for a miss or a failed gate.
08:D7D4   8   8   RTL
```

### 08:DAB2

Read a relative row and resolve a direct or special response.

```asm
; Source    M   X   Instruction       Interpretation
08:DAB2  16  16   LDA $28
08:DAB4  16  16   AND #$00FF        ; Isolate the low actor row byte.
08:DAB7  16  16   ASL A
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; Read a word offset at $06:F3A4 plus twice the row.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add the weapon ID saved in low WRAM.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004         ; Seed the ordinary result with one.
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; Read the response at the same base plus row offset plus weapon ID.
08:DAD7   8  16   BPL $08:DAE7      ; A nonnegative byte takes the ordinary damage branch.
08:DAD9   8  16   STX $0000
08:DADC   8  16   AND #$7F
08:DADE   8  16   TAX
08:DADF   8  16   JSR ($DB79,X)     ; Response $80 uses the first word at $08:DB79. X16 indexes this program-bank table.
08:DAE2   8  16   LDX $0000
08:DAE5   8  16   BRA $08:DB38      ; Join the result path.
```

### 08:DB7D

Response $80 alters the weapon before returning zero to this actor.

```asm
; Source    M   X   Instruction       Interpretation
08:DB7D   8  16   LDX $0000
08:DB80   8  16   LDA #$04
08:DB82   8  16   STA $0001,X       ; Select weapon state four and reset its +$02.
08:DB85   8  16   STZ $0002,X
08:DB88   8  16   LDA $000A,X
08:DB8B   8  16   CMP #$04
08:DB8D   8  16   BEQ $08:DB96      ; ID $04 bypasses the weapon inhibit increment.
08:DB8F   8  16   CMP #$0F
08:DB91   8  16   BEQ $08:DB96      ; ID $0F also bypasses it.
08:DB93   8  16   INC $0030,X       ; Other reflected weapons increment +$30.
08:DB96   8  16   STZ $0004         ; Set the actor result byte to zero.
08:DB99   8  16   INC $0005         ; Set the auxiliary result flag.
08:DB9C   8  16   LDA #$2A
08:DB9E   8  16   JSL $00851E       ; System request before returning to the resolver.
08:DBA2   8  16   RTS
```

### 08:DB28

A lethal response supplies a negative result to the caller.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27           ; Clear target HP.
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004         ; Set the saved result to $FF.
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X       ; Set weapon state six.
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Set the target high status bit.
```

### 08:DB54

Save and restore the collision result across the contact helper.

```asm
; Source    M   X   Instruction       Interpretation
08:DB54   8  16   LDA $0004
08:DB57   8  16   PHA               ; Save the result byte before the helper reuses scratch.
08:DB58   8  16   LDA $0005
08:DB5B   8  16   PHA
08:DB5C   8  16   PHX
08:DB5D   8  16   JSL $08E191       ; Perform the shared contact helper with the weapon pointer saved.
08:DB61   8  16   PLX
08:DB62   8  16   REP #$20
08:DB64  16  16   LDA $0000
08:DB67  16  16   STA $0033,X       ; Copy the resulting coordinates to the weapon record.
08:DB6A  16  16   LDA $0002
08:DB6D  16  16   STA $0035,X
08:DB70  16  16   SEP #$30          ; Restore byte registers before pulling the two result bytes.
08:DB72   8   8   PLA
08:DB73   8   8   BEQ $08:DB77
08:DB75   8   8   SEP #$40
08:DB77   8   8   PLA               ; The final PLA sets Z and N from the result byte. The Barrier Attacker distinguishes zero, positive and negative here.
08:DB78   8   8   RTL
```

### 08:DA9B

Prepare the first weapon overlap for the row lookup.

```asm
; Source    M   X   Instruction       Interpretation
08:DA9B   8  16   REP #$20
08:DA9D  16  16   STX $1F30         ; Remember the 16-bit weapon slot.
08:DAA0  16  16   LDA $000A,X
08:DAA3  16  16   AND #$00FF        ; The ID is the low byte of the loaded word.
08:DAA6  16  16   STA $0000         ; Save it in scratch for addition to the response offset.
08:DAA9  16  16   CMP #$0007
08:DAAC  16  16   BNE $08:DAB2      ; Only weapon $07 takes the extra write.
08:DAAE  16  16   TDC
08:DAAF  16  16   STA $0038,X       ; Save the target direct page in weapon +$38. This write alone does not establish a capture.
```

### 08:DAE7

Ordinary response bytes subtract from the current receiver HP.

```asm
; Source    M   X   Instruction       Interpretation
08:DAE7   8  16   BNE $08:DAEC      ; A zero response clears the default result. Positive responses enter the damage path.
08:DAE9   8  16   STZ $0004
08:DAEC   8  16   LDA $1F2F
08:DAEF   8  16   CMP #$19
08:DAF1   8  16   BEQ $08:DAF7
08:DAF3   8  16   CMP #$1A
08:DAF5   8  16   BNE $08:DAFD      ; The extra service call only applies to IDs $19 or $1A.
08:DAF7   8  16   LDA #$34
08:DAF9   8  16   JSL $00851E       ; Call the service for this pair of IDs.
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F          ; Discard the high status bit before the byte subtraction.
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; Subtract the response using the previously resolved row and weapon offset.
08:DB05   8  16   BMI $08:DB28      ; Negative or zero remaining HP selects the lethal response.
08:DB07   8  16   BEQ $08:DB28
08:DB09   8  16   STA $27           ; Otherwise store the remaining HP.
08:DB0B   8  16   LDA #$20
08:DB0D   8  16   JSL $00851E       ; Request the ordinary system notification.
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X       ; Select weapon state eight and clear its action bytes.
08:DB16   8  16   STZ $0002,X
08:DB19   8  16   STZ $0003,X
08:DB1C   8  16   LDA $000A,X
08:DB1F   8  16   CMP #$0F
08:DB21   8  16   BEQ $08:DB34      ; Weapon $0F bypasses the inhibit increment.
08:DB23   8  16   INC $0030,X       ; Other ordinary positive hits increment weapon +$30.
08:DB26   8  16   BRA $08:DB34      ; Join the common high-bit and return processing.
```

### 01:D198

The item checks its own eligibility on the active lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
01:D198   8   8   JSL $00D813       ; Use the common active window.
01:D19C   8   8   BCC $01:D1AC      ; Inside it, jump to the action dispatch.
01:D19E   8   8   LDA $0B
01:D1A0   8   8   BPL $01:D1A7      ; Both generated subtypes have bit seven clear, selecting the deferred exit.
01:D1A2   8   8   JSL $00DB4B       ; The linked-source exit is for negative subtypes.
01:D1A6   8   8   RTS
```

### 01:D1A7

Unlinked item exit.

```asm
; Source    M   X   Instruction       Interpretation
01:D1A7   8   8   LDA #$04
01:D1A9   8   8   STA $01           ; Schedule the cleanup state, preserving the distinction from placed items.
01:D1AB   8   8   RTS
```

### 00:D919

For these fragments use gravity 48 and zero horizontal acceleration.

```asm
; Source    M   X   Instruction       Interpretation
00:D919   8   8   PHP               ; Preserve the child status before widening A.
00:D91A   8   8   REP #$20
00:D91C  16   8   SEC
00:D91D  16   8   LDA $1E
00:D91F  16   8   AND #$00FF        ; Zero-extend the vertical acceleration byte.
00:D922  16   8   SBC $1C
00:D924  16   8   EOR #$FFFF
00:D927  16   8   INC A
00:D928  16   8   STA $1C           ; Store the old upward speed minus the acceleration.
00:D92A  16   8   SEC
00:D92B  16   8   LDA $1F
00:D92D  16   8   AND #$00FF        ; Zero-extend the horizontal acceleration byte.
00:D930  16   8   SBC $1A
00:D932  16   8   EOR #$FFFF
00:D935  16   8   INC A
00:D936  16   8   STA $1A           ; The horizontal speed stays unchanged with +$1F zero.
00:D938  16   8   BRA $00:D9B0      ; Continue to signed 24-bit integration.
```

### 00:D9B0

Integrate fragment coordinates with eight fraction bits.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B0   8   8   REP #$21
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; Add the new horizontal speed to the low word.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1      ; Select sign extension for the high-byte carry.
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06           ; Finish the horizontal coordinate.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract the new upward velocity from the low word of Y.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA      ; Use its sign to form the high-byte extension.
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09           ; Finish the vertical coordinate.
00:D9E1   8   8   PLP               ; Restore status from the entry at $00:D919.
```

### 00:D9E2

Return from the fragment motion helper.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; The fragment caller resumes in byte mode.
```

## Sources

- `docs/enemies/native/review/X2-BarrierAttacker.md`
- `XSharp.Enemies.X2/Enemies/Functional/BarrierAttacker.cs`
- `XSharp.Enemies.X2/Roster.cs`
- `XSharp.Enemies.X2/Module.cs`
- `XSharp.Enemies.X2/X2ActorCulling.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Enemies.Common/ContentEnemy.cs`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `XSharp.Tests/X2BarrierAttackerReviewTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/05.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/09.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/11.xlevel`
- `XSharp.Enemies.X2/X2DebrisMotion.cs`

## Open questions

- Death drops differ in the checked source. Native row five maps 178 byte values to no item, 48 to a two-unit weapon refill and 30 to an eight-unit weapon refill. These counts partition byte values, not measured drop frequencies. A full item pool can still suppress the pickup. ContentEnemy.OnSpawn sets small health, small ammo and nothing weights to 5, 5 and 90. BarrierAttacker inherits Enemy.DropItems with no row-five override.
- Native fragment capacity affects RNG order. With F initially free type 1 records and no intervening changes, the common effect takes one if possible, then k = min(10, max(0, F - 1)) fragments succeed. The loop spends k random draws before the drop draw. Each of the k children later reaching initialization spends two additional draws. X2DebrisMotion has matching velocity and parity rules but its Initialize subtype whitelist omits both $69..$6E and $E9..$EE. The reviewed actor does not enqueue these fragments in X2ActorDispatcher.
- Unknown placement values. XSharp deliberately routes low nibble four and above to idle, as tested by BarrierAttackerUnknownDistanceStaysIdle. The native lookup has no corresponding range check. Index four reads the selector pair as word $6A69. No such placement was present among the eight matched records.
- Collision timing remains open for simultaneous contacts. Native code updates movement first, rescans the weapon pool by descriptor and consumes the first lock tick in the field-break visit. BarrierAttacker.OnTakeDamage sets coreLock to sixteen while UpdateController decrements it before its phase switch. Callback order determines the first exposed visit. A stored pointer for weapon $07 alone does not verify Crystal Hunter handling.
- Static review only. Tests and gameplay were not run. The local control, descriptor and common response hashes matched the four non-animation receipts in X2BarrierAttackerReviewTests.cs. Exact spawning under camera pressure, intervention by other actors and effect presentation were not observed.
