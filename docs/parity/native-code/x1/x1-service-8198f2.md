# X1 — Boots wall break and shared fragment allocation

In X1 US 1.0, a jump edge during the wall slide first probes the surface. Only descriptor $3C calls the optional wall action, and only bit 3 of $1F99 permits the tile change. Either exit rejoins the regular wall-kick request. The helper reads a signed offset from the player slot to choose the map cell. The fragment burst uses a separate horizontal offset and can stop early on allocation failure. The player controller sets D = $0BA8, M8/X8. REP #$31 clears carry and widens both A and the indexes for the two terrain calls, which preserve status. SEP #$30 restores byte widths before the bank-local burst entry. Each of up to five successful reservations draws three random values. The hash-checked placed-map fixture supports this count. At boots step 14 the seed goes from 62622 to 49352 in 16 advances, versus one in the no-boots control. At helmet step 9 two cells change and the seed goes from 18076 to 56430 in 31 advances, versus one in the no-helmet control. These differences of 15 and 30 agree with one and two full bursts. A separate replay of the six recorded stage 1 and 2 burst inputs against the ROM tables matched all 30 recorded variants, integer origins, initial velocity pairs and six final seeds. The snapshots also expose nonzero retained Y fractions in 17 births.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page, D = $0BA8 | +$05 | 2 | Integer X in pixels. Both map and fragment positions add offsets to this word, leaving out the fractional byte. | `81:9908`, `81:9F7E` |
| Player direct page, D = $0BA8 | +$08 | 2 | Integer Y in pixels. Boots add eight both for the foreground mutation and the fragment origin. | `81:990D`, `81:9F5C` |
| Player direct page, D = $0BA8 | +$20 | 2 | Collision record offset in the current data bank. Byte +7 supplies horizontal reach, byte +5 its center bias, and bytes +6, +8 and +9 the original vertical descriptor sample. | `81:9CD7`, `81:9CD9`, `81:9CE6`, `81:9CEB`, `81:9CEF`, `81:9CF3` |
| Player direct page, D = $0BA8 | +$29 | 1 | Signed horizontal probe displacement. For the checked boots path, record[5] + (direction bit 6 ? 1 : -1) * (record[7] + 8), wrapped to a byte. Bit 7 also selects the sign of the separate fragment displacement. | `81:9CE9`, `81:98FB`, `81:9900`, `81:9905`, `81:9F75` |
| Player direct page, D = $0BA8 | +$2A | 1 | Initial signed vertical sample using record[6] + record[8] - record[9]. Read as the high byte of the word at +$29 and discarded by the later boots query. | `81:9CF6`, `81:98FD` |
| Player direct page, D = $0BA8 | +$3B | 1 | Jump edge on bit 7 admits the kick branch during wall slide. | `81:8894`, `81:8896` |
| Player direct page, D = $0BA8 | +$4F | 1 | Direction passed from +$4E. BIT in byte mode takes V from bit 6, selecting positive or negative reach. | `81:889C`, `81:9CDE` |
| Player direct page, D = $0BA8 | +$7E | 1 | Shared effect selector, bit 1. Set for boots, cleared for the helmet. Wide BIT later tests only this bit and ignores +$7F. The burst itself does not restore the old value. | `81:9F0A`, `81:9F10`, `81:9F51`, `81:9F6C` |
| Low RAM via DBR | $1F99 | 1 | Armor flags. Mask $08 gates the wall mutation and its burst. The base kick request does not depend on this bit. | `81:98F2`, `81:98F5` |
| Low RAM via DBR | $1F7A | 1 | Stage byte used to select four consecutive variant bytes. No local range check. For inputs below $40 the second shift leaves carry clear and the byte offset is four times the stage plus the first draw masked by 3. | `81:9F36`, `81:9F39`, `81:9F3A`, `81:9F3B` |
| Absolute scratch | $0000 | 4 | The first two signed-offset additions produce integer pixel X and Y at $0000 and $0002. The burst later reuses $0000 for a one-byte variant and then a two-byte vertical displacement. | `81:990A`, `81:9913`, `81:9F2F`, `81:9F59` |
| Effect slot pool | $1928 + $20 * n | 32 | For n from 0 to 30, zero in both leading bytes marks a free slot. A successful allocation increments the low byte. The scan restarts from slot zero for every fragment. | `82:82D5`, `82:82D8`, `82:82DF`, `82:82E3`, `81:9F20` |
| Effect slot at X | +$05 | 2 | Integer X. Boots use player X plus or minus 16, helmet plus or minus 8, with sign from the current probe byte. Fraction at +$04 is untouched by this initializer. | `81:9F67`, `81:9F71`, `81:9F75`, `81:9F80` |
| Effect slot at X | +$08 | 2 | Integer Y. Boots add 8 and helmet subtracts 19. Fraction at +$07 is untouched. | `81:9F4C`, `81:9F56`, `81:9F61` |
| Effect slot at X | +$0A | 1 | Effect type $2B. | `81:9F25` |
| Effect slot at X | +$0B | 1 | One byte selected from the current stage row at DB:$BADA. This selection uses only the first of three random draws. | `81:9F3F`, `81:9F42` |
| Effect slot at X | +$0C | 2 | Initialized to zero as a word. Its later use is outside this producer. | `81:9F64` |
| Effect slot at X | +$11 | 1 | Flags initialized to $30. | `81:9F47` |
| Effect slot at X | +$1A | 2 | Signed horizontal motion word. Under DBR $86 the four possible raw words are $0100, $FF00, $0300 and $0180 at byte offsets 0, 4, 8 and 12 from $CE69. XSharp treats these as signed 8.8 pixels per update. | `81:9F8D`, `81:9F91`, `81:9F94` |
| Effect slot at X | +$1C | 2 | Vertical motion word. Under DBR $86 the four raw words are $0300, $0180, $0500 and $0000 at the same byte offsets from $CE71. This uses a separate draw. XSharp negates this signed 8.8 value for screen Y velocity. | `81:9F9B`, `81:9F9F`, `81:9FA2` |
| Effect slot at X | +$1E | 2 | Gravity word initialized to $0030 in 1/256 pixel units per update squared. All 30 checked births record 48 in their gravity field. Later integration is outside this producer. | `81:9F86` |
| Low RAM via DBR | $0BA6 | 2 | Little-endian game random state. One call sets the high byte to bits 8 through 15 of three times the old word, then adds that byte to the old low byte modulo 256. Only the resulting low byte matters for the three masks. | `84:9089`, `84:908E`, `84:9094`, `84:9098`, `84:909B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:889F` | `D3 9C` | `81` | `81:9CD3` | `81:889E` | Compute the wall descriptor and leave the displacement in player scratch. |
| `81:88A4` | `F2 98` | `81` | `81:98F2` | `81:88A3` | Optional boots path entered only on equality with $3C. |
| `81:88A7` | `24 9A 84` | encoded | `84:9A24` | `81:88A6` | Continue into kick contact checks after either outcome. |
| `81:88BA` | `87 96` | `81` | `81:9687` | `81:88B9` | Tail-call the original kick request regardless of terrain mutation. |
| `81:9CF9` | `70 9D` | `81` | `81:9D70` | `81:9CF8` | Resolve the side descriptor before testing $3C. |
| `81:9917` | `29 91 84` | encoded | `84:9129` | `81:9916` | Increment the selected foreground word before any fragment allocation. |
| `81:991B` | `D7 B8 80` | encoded | `80:B8D7` | `81:991A` | Refresh the affected foreground area subject to the camera gate. |
| `81:9921` | `08 9F` | `81` | `81:9F08` | `81:9920` | Set the mode for the boots fragment origin. |
| `81:9F03` | `0E 9F` | `81` | `81:9F0E` | `81:9F02` | Clear the mode for the helmet fragment origin. |
| `81:9F18` | `D3 82 82` | encoded | `82:82D3` | `81:9F17` | Search the first available effect slot, returning success in Z. |
| `81:9F1E` | `AE 9F` | `81` | `81:9FAE` | `81:9F1D` | Leave immediately on allocation failure without drawing random values. |
| `81:9F29` | `86 90 84` | encoded | `84:9086` | `81:9F28` | First draw supplies the variant index bits. |
| `81:9F8A` | `86 90 84` | encoded | `84:9086` | `81:9F89` | Second draw selects the first motion component. |
| `81:9F98` | `86 90 84` | encoded | `84:9086` | `81:9F97` | Third draw selects the second motion component. |
| `81:9FAC` | `17 9F` | `81` | `81:9F17` | `81:9FAB` | Repeat the search with the decremented count. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:8894

Identify the wall-jump trigger and the continuation after either outcome.

```asm
; Source    M   X   Instruction       Interpretation
81:8894   8   8   LDA $3B
81:8896   8   8   BIT #$80
81:8898   8   8   BEQ $81:88BC      ; Without jump edge bit 7 the slide continues along a separate path.
81:889A   8   8   LDA $4E
81:889C   8   8   STA $4F           ; Pass the saved slide direction from +$4E to the probe through +$4F.
81:889E   8   8   JSR $9CD3         ; Probe the adjacent tile. The final comparison is against descriptor $3C.
81:88A1   8   8   BNE $81:88A6      ; Any other descriptor bypasses only the optional helper.
81:88A3   8   8   JSR $98F2         ; Call the boots action with the side offset still in +$29.
81:88A6   8   8   JSL $849A24       ; Both paths run the kick contact probe.
81:88AA   8   8   LDA $2C
81:88AC   8   8   BIT #$03
81:88AE   8   8   BEQ $81:88B4      ; If neither low contact bit is set, skip the explicit +$81 write.
81:88B0   8   8   LDA #$01
81:88B2   8   8   STA $81           ; Set +$81 to one.
81:88B4   8   8   LDA $4E
81:88B6   8   8   EOR #$40          ; Invert direction bit 6 before passing it in Y.
81:88B8   8   8   TAY
81:88B9   8   8   JMP $9687         ; Request state $10, substate zero through $81:9687, even if no terrain was changed.
```

### 81:98F2

Gate the terrain mutation and prepare the map query.

```asm
; Source    M   X   Instruction       Interpretation
81:98F2   8   8   LDA $1F99         ; Read the armor flags through the current data bank.
81:98F5   8   8   BIT #$08          ; Only the boots mask $08 is tested.
81:98F7   8   8   BEQ $81:9929      ; A clear bit returns immediately to $81:88A6. No terrain or fragment call occurs.
81:98F9   8   8   REP #$31          ; Select 16-bit A and indexes and clear carry for the horizontal addition.
81:98FB  16  16   LDA $29           ; The word load also reads +$2A, which the next mask discards.
81:98FD  16  16   AND #$00FF
81:9900  16  16   BIT #$0080        ; Inspect the sign bit of the retained low byte.
81:9903  16  16   BEQ $81:9908      ; For offsets below $80, keep the zero-extended value.
81:9905  16  16   ORA #$FF00        ; Sign-extend a negative byte without changing carry.
81:9908  16  16   ADC $05           ; Add integer player X and the signed offset modulo 65536.
81:990A  16  16   STA $0000         ; Store the target pixel X in absolute scratch, outside the actor direct page.
81:990D  16  16   LDA $08
81:990F  16  16   CLC
81:9910  16  16   ADC #$0008        ; Use integer player Y plus eight pixels.
81:9913  16  16   STA $0002         ; Set the Y coordinate of the map query.
81:9916  16  16   JSL $849129       ; Increment the foreground map word selected by this point. The helper restores the caller status.
81:991A  16  16   JSL $80B8D7       ; Request the map refresh separately, still in M16/X16.
81:991E  16  16   SEP #$30          ; Restore byte A and indexes before invoking the effect producer.
81:9920   8   8   JSR $9F08         ; Enter the boots variant, which selects positive eight for the Y offset.
81:9923   8   8   LDA #$23
81:9925   8   8   JSL $8088CD       ; Issue a CPU-side command after the fragment routine, including on allocation failure.
81:9929   8   8   RTS               ; Return to the common wall kick with no success flag consumed by the caller.
```

### 81:9CD3

Derive the signed wall coordinate and comparison flag from the collision descriptor.

```asm
; Source    M   X   Instruction       Interpretation
81:9CD3   8   8   SEP #$20          ; Use a byte accumulator.
81:9CD5   8   8   REP #$11          ; Widen indexes and clear carry.
81:9CD7   8  16   LDX $20           ; Read the 16-bit collision record offset in the player slot.
81:9CD9   8  16   LDA $0007,X       ; Use byte +7 from that record as the horizontal reach before padding.
81:9CDC   8  16   ADC #$08          ; Increase the reach by eight pixels.
81:9CDE   8  16   BIT $4F           ; Inspect bit 6 of the passed orientation byte in V.
81:9CE0   8  16   BVS $81:9CE5      ; A set bit preserves the positive reach.
81:9CE2   8  16   EOR #$FF          ; Complement and increment for the opposite side.
81:9CE4   8  16   INC A
81:9CE5   8  16   CLC
81:9CE6   8  16   ADC $0005,X       ; Add the horizontal record bias from +5.
81:9CE9   8  16   STA $29           ; Save the resulting byte offset. The later boots service explicitly sign-extends it.
81:9CEB   8  16   LDA $0006,X
81:9CEE   8  16   CLC
81:9CEF   8  16   ADC $0008,X       ; Build the initial vertical query from record fields +6, +8 and +9.
81:9CF2   8  16   SEC
81:9CF3   8  16   SBC $0009,X
81:9CF6   8  16   STA $2A           ; This first Y offset is used for descriptor selection. The boots action computes its own Y coordinate.
81:9CF8   8  16   JSR $9D70         ; Query the adjacent terrain.
81:9CFB   8  16   CMP #$3C          ; Descriptor $3C sets Z for the caller.
81:9CFD   8  16   SEP #$10          ; Return to byte indexes without changing the comparison result.
81:9CFF   8   8   RTS
```

### 81:9F02

Identify the second caller at the end of the helmet path.

```asm
; Source    M   X   Instruction       Interpretation
81:9F02   8   8   JSR $9F0E         ; The helmet uses the alternate entry after its CPU command at $81:9EFE. This entry clears the shared mode bit.
81:9F05   8   8   REP #$20          ; Restore the helmet caller to M16 after the burst returns with byte widths.
81:9F07  16   8   RTS               ; Return to the helmet path.
```

### 81:9F08

Select boots mode.

```asm
; Source    M   X   Instruction       Interpretation
81:9F08   8   8   LDA #$02
81:9F0A   8   8   TSB $7E           ; Set bit 1 in the player mode byte, preserving its other bits.
81:9F0C   8   8   BRA $81:9F12      ; Skip the clearing entry and join the shared allocator.
```

### 81:9F0E

Select helmet mode.

```asm
; Source    M   X   Instruction       Interpretation
81:9F0E   8   8   LDA #$02
81:9F10   8   8   TRB $7E           ; Clear bit 1 in the same byte, then fall through to the allocator.
```

### 81:9F12

Start a bounded fragment burst.

```asm
; Source    M   X   Instruction       Interpretation
81:9F12   8   8   REP #$10          ; Use 16-bit indexes while keeping the accumulator at eight bits.
81:9F14   8  16   LDY #$0004        ; Initialize Y to four. The loop includes zero, allowing at most five successes.
81:9F17   8  16   JSL $8282D3       ; Request a free slot. The return uses Z set on success and a 16-bit slot pointer in X.
81:9F1B   8  16   BEQ $81:9F20      ; A successful search enters slot initialization.
81:9F1D   8  16   JMP $9FAE         ; On exhaustion, terminate immediately. Already activated slots remain intact.
```

### 81:9F20

Initialize a fragment in the selected effect slot.

```asm
; Source    M   X   Instruction       Interpretation
81:9F20   8  16   INC $0000,X       ; Activate the free slot by incrementing its low byte.
81:9F23   8  16   LDA #$2B
81:9F25   8  16   STA $000A,X       ; Install effect type $2B.
81:9F28   8  16   JSL $849086       ; First random draw, with M8/X16 preserved by PHP and PLP.
81:9F2C   8  16   AND #$03          ; Keep the low two bits as a variant selector.
81:9F2E   8  16   CLC
81:9F2F   8  16   STA $0000         ; Save this selector in scratch byte zero.
81:9F32   8  16   PHY               ; Keep the remaining burst count on the stack while Y indexes tables.
81:9F33   8  16   LDA #$00
81:9F35   8  16   XBA               ; Place zero in the hidden high accumulator byte before the 16-bit TAY.
81:9F36   8  16   LDA $1F7A         ; Load the stage byte.
81:9F39   8  16   ASL A
81:9F3A   8  16   ASL A             ; The two byte shifts produce four times the stage index. The last shift also sets the carry used by ADC.
81:9F3B   8  16   ADC $0000         ; For stage indices below $40, add the selector to the four-byte row start. The code does not check the table bounds.
81:9F3E   8  16   TAY
81:9F3F   8  16   LDA $BADA,Y       ; Fetch one stage-dependent variant from DB:$BADA,Y.
81:9F42   8  16   STA $000B,X       ; Store the variant in slot +$0B.
81:9F45   8  16   LDA #$30
81:9F47   8  16   STA $0011,X       ; Set slot flags to $30.
81:9F4A   8  16   REP #$21          ; Use word arithmetic and clear carry before adding Y.
81:9F4C  16  16   LDY #$FFED        ; Helmet default vertical offset is -19 pixels.
81:9F4F  16  16   LDA $7E
81:9F51  16  16   BIT #$0002
81:9F54  16  16   BEQ $81:9F59      ; Use -19 if the mode bit is clear.
81:9F56  16  16   LDY #$0008        ; Boots use +8 pixels.
81:9F59  16  16   STY $0000         ; Replace the variant scratch with the signed vertical offset.
81:9F5C  16  16   LDA $08
81:9F5E  16  16   ADC $0000         ; Add the vertical offset to integer player Y.
81:9F61  16  16   STA $0008,X       ; Write only integer fragment Y.
81:9F64  16  16   STZ $000C,X       ; Clear the full word at slot +$0C.
81:9F67  16  16   LDY #$0008        ; Helmet default horizontal magnitude is eight pixels.
81:9F6A  16  16   LDA $7E
81:9F6C  16  16   BIT #$0002
81:9F6F  16  16   BEQ $81:9F74      ; Keep eight if the mode bit is clear.
81:9F71  16  16   LDY #$0010        ; Boots use sixteen pixels for fragments, independent of the exact map probe distance.
81:9F74  16  16   TYA
81:9F75  16  16   BIT $28           ; A 16-bit BIT reads N from bit 7 of +$29, the high byte of +$28.
81:9F77  16  16   BPL $81:9F7D      ; Retain the positive magnitude when the probe offset is nonnegative.
81:9F79  16  16   EOR #$FFFF        ; Negate the magnitude with complement and increment.
81:9F7C  16  16   INC A
81:9F7D  16  16   CLC
81:9F7E  16  16   ADC $05           ; Add integer player X.
81:9F80  16  16   STA $0005,X       ; Write only integer fragment X.
81:9F83  16  16   LDA #$0030
81:9F86  16  16   STA $001E,X       ; Initialize the word at slot +$1E to $0030.
81:9F89  16  16   JSL $849086       ; Second random draw, now entered with M16/X16.
81:9F8D  16  16   AND #$000C        ; Select byte offsets 0, 4, 8 or 12.
81:9F90  16  16   TAY
81:9F91  16  16   LDA $CE69,Y       ; Read the first signed motion word from DB:$CE69,Y.
81:9F94  16  16   STA $001A,X       ; Store it in the horizontal component.
81:9F97  16  16   JSL $849086       ; Draw again for the vertical component instead of reusing the prior index.
81:9F9B  16  16   AND #$000C        ; Mask this new result to the same four offsets.
81:9F9E  16  16   TAY
81:9F9F  16  16   LDA $CE71,Y       ; Read vertical motion from DB:$CE71,Y. This base is only eight bytes past the first, so the address sets overlap.
81:9FA2  16  16   STA $001C,X       ; Store the vertical component.
```

### 81:9FA5

Spend one successful iteration and preserve the count across slot searches.

```asm
; Source    M   X   Instruction       Interpretation
81:9FA5  16  16   PLY               ; Recover the saved 16-bit countdown.
81:9FA6  16  16   SEP #$20          ; Return to byte A while leaving both indexes wide.
81:9FA8   8  16   DEY               ; Decrement once after all three draws and slot writes.
81:9FA9   8  16   BMI $81:9FAE      ; Zero becomes $FFFF after the fifth success, ending the burst.
81:9FAB   8  16   JMP $9F17         ; Try another slot without resetting the count.
```

### 81:9FAE

Return with byte widths on exhaustion or normal completion.

```asm
; Source    M   X   Instruction       Interpretation
81:9FAE   8  16   SEP #$10          ; Both exits already have M8. Restore 8-bit indexes.
81:9FB0   8   8   RTS               ; Return to the caller without undoing a partial burst.
```

### 82:82D3

Find the first idle effect slot in the fixed-size pool.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30          ; Widen A and the indexes, leaving the 16-bit Y countdown intact.
82:82D5  16  16   LDX #$1928        ; Start at the first of 31 slot bases.
82:82D8  16  16   LDA $0000,X       ; Test the first two bytes as one word.
82:82DB  16  16   BEQ $82:833B      ; An entirely zero word selects the current address.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance one $20-byte slot.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; The exclusive upper bound is $1D08. The last tested slot is $1CE8.
82:82E6  16  16   BCC $82:82D8      ; Unsigned X below the limit continues searching.
82:82E8  16  16   SEP #$20          ; Return to byte A, keeping X and Y wide.
82:82EA   8  16   LDA #$01          ; Signal failure with A = 1 and Z clear.
82:82EC   8  16   RTL
```

### 82:833B

Report an available effect slot.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; SEP #$22 explicitly sets Z and M, leaving the slot in X and the countdown in Y.
82:833D   8  16   RTL               ; The caller branches on Z before touching the slot.
```

### 84:9086

Advance the game random state once per draw.

```asm
; Source    M   X   Instruction       Interpretation
84:9086   8  16   PHP               ; Save caller flags, allowing both M8 and M16 entry. X and Y remain untouched.
84:9087   8  16   REP #$20          ; Use the full 16-bit state at $0BA6.
84:9089  16  16   LDA $0BA6
84:908C  16  16   ASL A             ; Double the state modulo 65536.
84:908D  16  16   CLC
84:908E  16  16   ADC $0BA6         ; Add the old value with carry cleared to obtain three times the state modulo 65536.
84:9091  16  16   XBA               ; Exchange the product bytes so its high byte is now in the low accumulator.
84:9092  16  16   SEP #$20          ; Finish with byte arithmetic.
84:9094   8  16   STA $0BA7         ; Replace the high state byte with the high product byte.
84:9097   8  16   CLC
84:9098   8  16   ADC $0BA6         ; Add that byte to the old low state byte modulo 256.
84:909B   8  16   STA $0BA6         ; Replace the low state byte. The three fragment masks use only bits from this byte.
84:909E   8  16   PLP               ; Restore the caller mode. A word caller also sees an unmasked high accumulator byte until its AND.
```

### 84:909F

Return the masked-draw source to the caller.

```asm
; Source    M   X   Instruction       Interpretation
84:909F   8  16   RTL               ; The first draw returns M8/X16. The next two return M16/X16 through the same one-byte RTL.
```

## Sources

- `XSharp/Engine/Players/X1ArmorTerrainControl.cs`
- `XSharp.Tests/ArmorTerrainTests.cs`
- `docs/parity/iceless/wall-source.json`
- `docs/parity/x2-spin-wheel/drillable-blocks.md`
- `XSharp/Engine/Entities/PlayerArmorTerrain.cs`
- `XSharp.Tests/Fixtures/Armor/x1-armor-terrain.csv`
- `XSharp.Tests/Fixtures/Armor/x1-armor-terrain-capture.json`
- `XSharp/Engine/NativeX1Terrain.cs`
- `XSharpShared/Engine/Players/X1/X1TerrainDebrisControl.cs`
- `XSharpShared/Engine/Players/X1/X1TerrainDebrisData.g.cs`
- `XSharp.Tests/X1TerrainDebrisTests.cs`
- `XSharp/Engine/Entities/Effects/X1TerrainDebrisEffect.cs`
- `XSharp.Tests/Fixtures/Armor/x1-terrain-debris-capture.json`
- `XSharp.Tests/Fixtures/Armor/x1-terrain-stage1-terrain-debris-births.csv`
- `XSharp.Tests/Fixtures/Armor/x1-terrain-stage1-terrain-debris-spawns.csv`
- `XSharp.Tests/Fixtures/Armor/x1-terrain-stage2-terrain-debris-births.csv`
- `XSharp.Tests/Fixtures/Armor/x1-terrain-stage2-terrain-debris-spawns.csv`

## Open questions

- The two sets of hash-checked CSV files come from controlled map placements. All six burst records allocate five slots each, so partial bursts and competing effect users remain static deductions. No new emulator capture or project test run was made.
- X1ArmorTerrainControl.BootProbe uses a fixed 15-pixel reach, corresponding to horizontal bias zero and a seven-pixel half-width. Native reach depends on the selected collision record. The retained right-side example at (161, 388) gives map target (176, 396) and a derived fragment origin of (177, 396). Other record shapes were not established.
- PlayerArmorTerrain.BreakArmorMap submits its CPU command before spawning debris in both modes. In the ROM the boots path issues it after the burst, while the helmet path issues it before the burst. This ordering difference alone does not establish a visible or audible discrepancy.
- The stage and motion tables use absolute indexed reads. Bank $86 follows the X1 source convention. NativeX1Terrain.SpawnX1TerrainDebris selects rows 0 through 12 for X1 and defaults to row zero outside this range. There is no equivalent stage bound in the reviewed ROM loop. Stage reachability and the outer DBR setup were not traced.
- The ROM initializer leaves +$04 and +$07 intact. The stage 1 boots birth in slot $1968 has Y = 396 + 128/256. X1TerrainDebrisControl.Emit produces integer origins and NativeX1Terrain passes them directly to the effect. X1TerrainDebrisTests compares only integer coordinates at emission, then supplies full captured fractions for movement tests. This leaves recycled-slot fractions unverified at host spawn.
