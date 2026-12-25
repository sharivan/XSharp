# X3 — Wind Turbine and width-dependent gust release

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The X3/02 package has a single type-3 ID $24, event 78 at (4096,864). Housing activation uses X=4408 and waits for a distance below 160. Gust release has two distinct timings. The height branch reaches $02:F819 with M16. SEP #$10 changes index width only, so the word immediate and indexed-indirect operation fall through to slot clearing on movement update 26 at Y=488. Owner absence or routine 4 instead reaches the same bytes with M8 and schedules release for a later dispatch. The managed gust and its current height test defer both cases. This distinction follows from static decoding of the supplied image.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Turbine direct page | +$01 | 1 | Unscaled routine offset. The ordinary sequence is zero, two, four. | `07:E1A9`, `07:E1DB`, `07:E23E` |
| Turbine direct page | +$02 | 1 | Destruction gate. The lethal path clears it. A nonzero value bypasses all local effects and notifications. | `07:E240`, `07:E243`, `07:E245` |
| Turbine direct page | +$05 | 2 | Integer housing X, hardcoded to 4408 on activation. The preceding fraction survives. | `07:E1E8`, `07:E29F`, `07:E2DE` |
| Turbine direct page | +$08 | 2 | Integer housing Y, set to 912. Used for both lift and gust position. | `07:E1ED`, `07:E2A4`, `07:E2D6` |
| Turbine direct page | +$10 | 1 | Saved OR mask seeded from +$11 after the shared initializer. | `07:E1E1`, `07:E219`, `07:E21B` |
| Turbine direct page | +$11 | 1 | Orientation and attribute flags copied to the gust before weapon effects. Positive weapon status clears bits 1 through 3. | `07:E21B`, `07:E236`, `07:E293` |
| Turbine direct page | +$12 | 1 | Display-list byte offset 8, also inherited by debris. | `07:E1D7`, `02:D98C`, `02:D9E5` |
| Turbine direct page | +$20 | 2 | Contact data pointer in the expected bank $06. The first record is centered with half extents 24 and 16. | `07:E1EF`, `07:E1F2` |
| Turbine direct page | +$26 | 1 | Contact damage one from the shared table. The local update only calls the weapon scan. | `02:E182`, `07:E22C` |
| Turbine direct page | +$27 | 1 | 32 initial HP. The scan clears bit 7 before testing the low seven bits. | `02:E187`, `04:CB78`, `04:CB7A` |
| Turbine direct page | +$28 | 1 | Weapon receiver 2. Its row displacement is relative to $06:E4A5. | `02:E18C`, `04:CEEC`, `04:CEF3` |
| Turbine direct page | +$35 | 1 | Running countdown, 5 initially and 6 after each periodic request, including failed ones. | `07:E206`, `07:E21D`, `07:E226` |
| Gust direct page | +$01 | 1 | Routine offset 0, 2 or 4. Owner loss installs 4 through the byte-width interpretation of $02:F819. Height exit skips that write. | `02:F7C7`, `02:F7DB`, `02:F80D`, `02:F814`, `02:F819`, `02:F820` |
| Gust direct page | +$08 | 2 | Integer Y begins at 904. Equality with 504 remains eligible for owner checks. The next upward move reaches 488. | `07:E2AA`, `02:F7FD`, `02:F7FF`, `02:F802` |
| Gust direct page | +$1C | 2 | Signed vertical velocity in units of 1/256 pixel per movement update. Subtraction gives an upward displacement of 16 pixels. | `02:F7E8`, `02:D7A9` |
| Gust direct page | +$1E | 2 | Raw owner address copied from D. Only the active byte and routine 4 are checked. Reuse by another active actor is not distinguished by ID. | `07:E2AD`, `07:E2AE`, `02:F808`, `02:F80A`, `02:F80F` |
| Low WRAM | $09DD | 2 | Integer player X, read separately for proximity and lift eligibility. | `07:E1BD`, `07:E2E1` |
| Low WRAM | $09E0 | 2 | Integer player Y. Lift subtracts six and preserves the preceding fractional byte. | `07:E2D9`, `07:E2F7`, `07:E2FE` |
| Low WRAM | $0A14 | 1 | Updraft bit zero. The negative weapon status skips its normal update until full destruction clears it. | `07:E232`, `07:E276`, `07:E2F3`, `07:E305` |
| Low WRAM | $1F53 | 1 | Shutdown notification written as one on the full destruction route. | `07:E271` |
| Table $06:E28E | +5 * (ID - 1) | 5 | Entry $06:E33D contains assembly $43, runtime index $46, damage 1, HP 32 and receiver 2. | `02:E165`, `02:E16C`, `02:E17F`, `02:E184`, `02:E189`, `02:E18E`, `02:E193` |
| Offset list $06:C1BE | +2 * index | 2 | Signed byte pairs (-16,-16), (16,-4), (-20,8) and (24,16). A zero word follows the fourth pair. | `07:E311`, `07:E314`, `02:DEE7`, `02:DEFD` |
| Fragment lookup $06:A69F | +4 * ID + index | 1 | Four entries at $06:A72F select subtypes 2 through 5. The RNG draw precedes the slot allocation. | `02:D986`, `02:D991`, `02:D99A`, `02:D9CD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FA77` | `BB FB` | `00` | `00:FBBB` | `00:DD24` | Offset $48. Enemy $24 veneer in the low program-bank mirror. |
| `07:E1AF` | `BB E1` | `07` | `07:E1BB` | `07:E1AB` | Offset $00. Wait and initialize. |
| `07:E1B1` | `19 E2` | `07` | `07:E219` | `07:E1AB` | Offset $02. Run the fan. |
| `07:E1B3` | `43 E2` | `07` | `07:E243` | `07:E1AB` | Offset $04. Conditional destruction. |
| `07:E1B5` | `0E E2` | `07` | `07:E20E` | `07:E1AB` | Offset $06. Resume and update. |
| `07:E1B7` | `0E E2` | `07` | `07:E20E` | `07:E1AB` | Offset $08. Same resumption. |
| `07:E1B9` | `14 E2` | `07` | `07:E214` | `07:E1AB` | Offset $0A. Special-hit delegate. |
| `00:F565` | `45 F6` | `00` | `00:F645` | `00:DB1B` | Offset $3E. Effect $1F veneer. |
| `02:F7CD` | `D3 F7` | `02` | `02:F7D3` | `02:F7C9` | Offset $00. Initialize gust. |
| `02:F7CF` | `EF F7` | `02` | `02:F7EF` | `02:F7C9` | Offset $02. Rise and test height and owner. |
| `02:F7D1` | `20 F8` | `02` | `02:F820` | `02:F7C9` | Offset $04. Scheduled release. The height exit also falls through here. |
| `02:D670` | `B9 D6` | `02` | `02:D6B9` | `02:D669` | Offset $04. Gust submission list. |
| `02:D674` | `E3 D6` | `02` | `02:D6E3` | `02:D669` | Offset $08. Housing submission list. |
| `05:E779` | `64 EA` | `05` | `05:EA64` | `02:C433` | Offset $40. Stage 2, patch 8 in DBR $05. |
| `00:DCCD` | `10 DD` | `00` | `00:DD10` | `00:DCCC` | Enemy dispatch. |
| `00:FBBC` | `A9 E1 07` | encoded | `07:E1A9` | `00:FBBB` | Wind turbine body. |
| `07:E1D2` | `5C E1 02` | encoded | `02:E15C` | `07:E1D1` | Five-byte initializer. |
| `07:E209` | `7E E2` | `07` | `07:E27E` | `07:E208` | First gust attempt. |
| `07:E215` | `F6 DD 02` | encoded | `02:DDF6` | `07:E214` | Special-hit delegate. |
| `07:E222` | `7E E2` | `07` | `07:E27E` | `07:E221` | Periodic gust attempt. |
| `07:E229` | `36 D6 02` | encoded | `02:D636` | `07:E228` | Housing bounds and submission. |
| `07:E22D` | `74 CB 04` | encoded | `04:CB74` | `07:E22C` | Weapon scan. |
| `07:E239` | `D4 E2` | `07` | `07:E2D4` | `07:E238` | Lift check. |
| `07:E26A` | `09 E3` | `07` | `07:E309` | `07:E269` | Explosion list. |
| `07:E26D` | `B4 E2` | `07` | `07:E2B4` | `07:E26C` | Terrain patch. |
| `07:E27A` | `28 D9 02` | encoded | `02:D928` | `07:E279` | Release the housing. |
| `07:E281` | `59 D8 02` | encoded | `02:D859` | `07:E280` | Gust allocation. |
| `07:E2D0` | `11 C4 02` | encoded | `02:C411` | `07:E2CF` | Patch lookup. |
| `07:E318` | `D5 DE 02` | encoded | `02:DED5` | `07:E317` | Signed explosion location. |
| `00:F646` | `C7 F7 02` | encoded | `02:F7C7` | `00:F645` | Gust controller. |
| `02:F7F0` | `36 D6 02` | encoded | `02:D636` | `02:F7EF` | Gust bounds check. |
| `02:F7F8` | `8E D7 02` | encoded | `02:D78E` | `02:F7F7` | Gust displacement. |
| `02:F821` | `28 D9 02` | encoded | `02:D928` | `02:F820` | Release the gust. |
| `04:CBB1` | `DC CE` | `04` | `04:CEDC` | `04:CBB0` | Weapon receiver entry. |
| `02:D992` | `35 BE 04` | encoded | `04:BE35` | `02:D991` | Fragment RNG draw. |
| `02:D9CE` | `59 D8 02` | encoded | `02:D859` | `02:D9CD` | Fragment allocation. |
| `07:E254` | `6D D9 02` | encoded | `02:D96D` | `07:E253` | Fragment request 0. |
| `07:E25A` | `6D D9 02` | encoded | `02:D96D` | `07:E259` | Fragment request 1. |
| `07:E260` | `6D D9 02` | encoded | `02:D96D` | `07:E25F` | Fragment request 2. |
| `07:E266` | `6D D9 02` | encoded | `02:D96D` | `07:E265` | Fragment request 3. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DCC0

Ordinary enemy scan. Addresses in bank $00 have the same LoROM bytes in bank $80.

```asm
; Source    M   X   Instruction       Interpretation
00:DCC0   8   8   REP #$20
00:DCC2  16   8   LDA #$0D18        ; Begin with direct page $0D18.
00:DCC5  16   8   TCD
00:DCC6  16   8   SEP #$30          ; Force byte widths for the occupancy check and actor dispatch.
00:DCC8   8   8   LDA $00
00:DCCA   8   8   BEQ $00:DCCF      ; An empty slot bypasses dispatch.
00:DCCC   8   8   JSR $DD10         ; Save position and dispatch the resident enemy.
00:DCCF   8   8   LDA $1F27
00:DCD2   8   8   BNE $00:DCFD      ; A nonzero $1F27 switches to the alternate scan continuation.
00:DCD4   8   8   REP #$21
00:DCD6  16   8   TDC
00:DCD7  16   8   ADC #$0040        ; Add $40 bytes per record.
00:DCDA  16   8   CMP #$10D8
00:DCDD  16   8   BCC $00:DCC5      ; Repeat below $10D8. The ordinary range contains 15 records.
00:DCDF  16   8   SEP #$30
00:DCE1   8   8   RTS
```

### 00:DD10

Dispatch the actor by its byte ID.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Snapshot the previous integer X.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24           ; Snapshot the previous integer Y.
00:DD1A  16   8   SEP #$20          ; Return to byte A. The alternate path joins without taking the snapshot.
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Clear only bit 7 of +$0E.
00:DD20   8   8   LDA $0A
00:DD22   8   8   ASL A             ; Double actor ID $24 for a two-byte pointer.
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Program-bank table at $FA2F, entry $FA77.
```

### 00:FBBB

Enemy $24 veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FBBB   8   8   JSL $07E1A9       ; Enter the bank-$07 controller with byte registers.
00:FBBF   8   8   RTS               ; Return to the short-call slot loop.
```

### 07:E1A9

Turbine routine selector.

```asm
; Source    M   X   Instruction       Interpretation
07:E1A9   8   8   LDX $01           ; Read the unsigned routine offset without scaling.
07:E1AB   8   8   JSR ($E1AF,X)     ; Six local words indexed by 0, 2, 4, 6, 8 and $0A. Two entries share a resumption handler.
07:E1AE   8   8   RTL               ; Return to the long-call veneer after the selected routine returns.
```

### 07:E1BB

Wait at the event and activate at the fixed housing.

```asm
; Source    M   X   Instruction       Interpretation
07:E1BB   8   8   REP #$20
07:E1BD  16   8   LDA $09DD
07:E1C0  16   8   SEC
07:E1C1  16   8   SBC #$1138        ; Subtract the constant housing X of 4408 from integer player X. The event X is not the comparison origin.
07:E1C4  16   8   BPL $07:E1CA      ; Skip negating the difference for a nonnegative delta.
07:E1C6  16   8   EOR #$FFFF
07:E1C9  16   8   INC A
07:E1CA  16   8   CMP #$00A0
07:E1CD  16   8   BPL $07:E20B      ; BPL tests the sign of the comparison result. In stage coordinates a distance of 160 or more returns without initialization.
07:E1CF  16   8   SEP #$20
07:E1D1   8   8   JSL $02E15C       ; Run the shared initializer after the proximity test succeeds.
07:E1D5   8   8   LDA #$08
07:E1D7   8   8   STA $12           ; Select display list offset 8.
07:E1D9   8   8   LDA #$02
07:E1DB   8   8   STA $01           ; Install routine 2.
07:E1DD   8   8   STZ $02           ; Clear the destruction substate.
07:E1DF   8   8   LDA $11
07:E1E1   8   8   STA $10           ; Copy the initialized flags to a mask reapplied by the running handler.
07:E1E3   8   8   REP #$20
07:E1E5  16   8   LDA #$1138
07:E1E8  16   8   STA $05           ; Store 4408 in integer X, preserving +$04.
07:E1EA  16   8   LDA #$0390
07:E1ED  16   8   STA $08           ; Store 912 in integer Y, preserving +$07.
07:E1EF  16   8   LDA #$C1B4
07:E1F2  16   8   STA $20           ; Use the contact record at $06:C1B4.
07:E1F4  16   8   SEP #$20
07:E1F6   8   8   LDA #$00
07:E1F8   8   8   JSL $04B967       ; Select animation zero.
07:E1FC   8   8   LDA #$10
07:E1FE   8   8   STA $39           ; Initialize +$39 to $10.
07:E200   8   8   LDA #$B4
07:E202   8   8   STA $38           ; Initialize +$38 to $B4.
07:E204   8   8   LDA #$05
07:E206   8   8   STA $35           ; Prime five running updates before the next gust.
07:E208   8   8   JSR $E27E         ; Request the first gust immediately. No lift or weapon test occurs on this initialization path.
```

### 07:E20B

Shared activation return.

```asm
; Source    M   X   Instruction       Interpretation
07:E20B  16   8   SEP #$20          ; Waiting joins with M16/X8 and the successful allocation attempt returns M8/X8. Force byte A in either case.
07:E20D   8   8   RTS
```

### 07:E20E

Shared routine 6 and 8 resumption.

```asm
; Source    M   X   Instruction       Interpretation
07:E20E   8   8   LDA #$02
07:E210   8   8   STA $01           ; Replace the primary routine with 2.
07:E212   8   8   BRA $07:E219      ; Run the normal update immediately without reinitializing the gust timer.
```

### 07:E214

Routine $0A.

```asm
; Source    M   X   Instruction       Interpretation
07:E214   8   8   JSL $02DDF6       ; Delegate to the shared special-hit service. This is distinct from local destruction.
07:E218   8   8   RTS
```

### 07:E219

Running order and collision status.

```asm
; Source    M   X   Instruction       Interpretation
07:E219   8   8   LDA $10
07:E21B   8   8   TSB $11           ; OR the saved mask into +$11. This preserves bits that are already set.
07:E21D   8   8   DEC $35           ; Decrement before checking the requested interval.
07:E21F   8   8   BNE $07:E228      ; A positive or wrapped nonzero byte skips allocation.
07:E221   8   8   JSR $E27E         ; Request a gust before the visibility and weapon calls.
07:E224   8   8   LDA #$06
07:E226   8   8   STA $35           ; Reload six even on allocation failure. Normal attempts fall on running updates 5, 11, 17 and so on.
07:E228   8   8   JSL $02D636       ; Update the visibility gate and try to submit the housing.
07:E22C   8   8   JSL $04CB74       ; Scan weapon records, with no separate body contact call in this routine.
07:E230   8   8   BEQ $07:E238      ; A zero result still goes to lift.
07:E232   8   8   BMI $07:E23C      ; A negative result skips lift and schedules destruction.
07:E234   8   8   LDA #$0E
07:E236   8   8   TRB $11           ; Only the nonzero nonnegative return clears bits 1 through 3.
07:E238   8   8   JSR $E2D4         ; Lift can therefore run even when the visibility gate rejected all weapon checks.
07:E23B   8   8   RTS
```

### 07:E23C

Schedule normal destruction.

```asm
; Source    M   X   Instruction       Interpretation
07:E23C   8   8   LDA #$04
07:E23E   8   8   STA $01           ; Select routine 4 for the next admitted update.
07:E240   8   8   STZ $02           ; Select its full cleanup path by clearing +$02. Do not clear the updraft bit on this update.
07:E242   8   8   RTS
```

### 07:E243

Conditional destruction and release.

```asm
; Source    M   X   Instruction       Interpretation
07:E243   8   8   LDA $02
07:E245   8   8   BNE $07:E279      ; Nonzero +$02 jumps directly to local slot clearing. This skips debris, terrain, snow notification and lift-bit clearing.
07:E247   8   8   LDA #$02
07:E249   8   8   STA $0000         ; Write scratch $0000. The fragment helper replaces this with the display offset.
07:E24C   8   8   LDA #$2B
07:E24E   8   8   STA $0001         ; Write scratch $0001. The fragment helper replaces it with random orientation bits.
07:E251   8   8   LDA #$00
07:E253   8   8   JSL $02D96D       ; Request fragment index zero.
07:E257   8   8   LDA #$01
07:E259   8   8   JSL $02D96D       ; Request index one without checking the first result.
07:E25D   8   8   LDA #$02
07:E25F   8   8   JSL $02D96D       ; Request index two.
07:E263   8   8   LDA #$03
07:E265   8   8   JSL $02D96D       ; Request index three. A failed earlier request does not suppress this call.
07:E269   8   8   JSR $E309         ; Walk the signed explosion offset list.
07:E26C   8   8   JSR $E2B4         ; Request the terrain patch after the explosion loop.
07:E26F   8   8   LDA #$01
07:E271   8   8   STA $1F53         ; Write one to the shared shutdown byte.
07:E274   8   8   LDA #$01
07:E276   8   8   TRB $0A14         ; Clear only bit zero of the player updraft field.
07:E279   8   8   JSL $02D928       ; Release directly through $02:D928, bypassing the event-rearm prefix at $02:D917.
07:E27D   8   8   RTS
```

### 07:E27E

Create a linked gust in the small-effect pool.

```asm
; Source    M   X   Instruction       Interpretation
07:E27E   8   8   REP #$10
07:E280   8  16   JSL $02D859       ; Request the first free effect record as a 16-bit X address.
07:E284   8  16   BNE $07:E2B1      ; Nonzero result skips every child write.
07:E286   8  16   INC $0000,X       ; Claim the free record by incrementing its first byte.
07:E289   8  16   LDA #$1F
07:E28B   8  16   STA $000A,X       ; Set effect ID $1F.
07:E28E   8  16   LDA $18
07:E290   8  16   STA $0018,X       ; Copy the initialized +$18 byte.
07:E293   8  16   LDA $11
07:E295   8  16   STA $0011,X       ; Copy the current orientation flags before the later weapon check.
07:E298   8  16   LDA $16
07:E29A   8  16   STA $0016,X       ; Copy the housing assembly ID.
07:E29D   8  16   REP #$20
07:E29F  16  16   LDA $05
07:E2A1  16  16   STA $0005,X       ; Write only integer X.
07:E2A4  16  16   LDA $08
07:E2A6  16  16   SEC
07:E2A7  16  16   SBC #$0008
07:E2AA  16  16   STA $0008,X       ; Write integer housing Y minus eight, starting at 904. Neither fractional byte is overwritten.
07:E2AD  16  16   TDC               ; TDC obtains the current enemy direct-page address.
07:E2AE  16  16   STA $001E,X       ; Store the raw 16-bit owner address in child +$1E. There is no generation field here.
```

### 07:E2B1

Normalize both allocation outcomes.

```asm
; Source    M   X   Instruction       Interpretation
07:E2B1  16  16   SEP #$30          ; Success arrives M16/X16. Failure arrives M8/X16. Make both registers byte wide.
07:E2B3   8   8   RTS
```

### 07:E2B4

Prepare patch 8.

```asm
; Source    M   X   Instruction       Interpretation
07:E2B4   8   8   REP #$21
07:E2B6  16   8   LDA $05
07:E2B8  16   8   CLC
07:E2B9  16   8   ADC #$FFF0
07:E2BC  16   8   STA $002C         ; Store housing X minus 16 in absolute scratch, giving 4392 before cell alignment.
07:E2BF  16   8   LDA $08
07:E2C1  16   8   CLC
07:E2C2  16   8   ADC #$FFE8
07:E2C5  16   8   STA $002E         ; Store housing Y minus 24, giving 888 before alignment.
07:E2C8  16   8   AND #$00FF        ; Mask the temporary A only. The full scratch Y word has already been written.
07:E2CB  16   8   SEP #$20
07:E2CD   8   8   LDA #$08
07:E2CF   8   8   JSL $02C411       ; Pass patch index 8 to the shared lookup.
07:E2D3   8   8   RTS
```

### 07:E2D4

Lift eligibility and flag clear.

```asm
; Source    M   X   Instruction       Interpretation
07:E2D4   8   8   REP #$20
07:E2D6  16   8   LDA $08
07:E2D8  16   8   SEC
07:E2D9  16   8   SBC $09E0
07:E2DC  16   8   BMI $07:E2EF      ; A negative housing Y minus player Y excludes the player below the fan. Equal integer Y is admitted.
07:E2DE  16   8   LDA $05
07:E2E0  16   8   SEC
07:E2E1  16   8   SBC $09DD
07:E2E4  16   8   BPL $07:E2EA      ; Take the magnitude of the integer horizontal difference for ordinary level coordinates.
07:E2E6  16   8   EOR #$FFFF
07:E2E9  16   8   INC A
07:E2EA  16   8   CMP #$0020
07:E2ED  16   8   BMI $07:E2F7      ; BMI after CMP accepts magnitude below 32 in the expected range. No upper height cutoff appears here.
07:E2EF  16   8   SEP #$20
07:E2F1   8   8   LDA #$01
07:E2F3   8   8   TRB $0A14         ; Clear only the low bit on rejection.
07:E2F6   8   8   RTS
```

### 07:E2F7

Apply updraft.

```asm
; Source    M   X   Instruction       Interpretation
07:E2F7  16   8   LDA $09E0
07:E2FA  16   8   SEC
07:E2FB  16   8   SBC #$0006        ; Subtract six pixels directly.
07:E2FE  16   8   STA $09E0         ; Replace the integer player Y word only. Fraction and velocity survive.
07:E301  16   8   SEP #$20
07:E303   8   8   LDA #$01
07:E305   8   8   TSB $0A14         ; Set bit zero in player +$3C.
07:E308   8   8   RTS
```

### 07:E309

Explosion offset iterator.

```asm
; Source    M   X   Instruction       Interpretation
07:E309   8   8   PHP
07:E30A   8   8   SEP #$30
07:E30C   8   8   LDA #$00
07:E30E   8   8   TAX               ; Start an eight-bit byte cursor at zero.
07:E30F   8   8   REP #$20
07:E311  16   8   LDA $C1BE,X       ; Load a two-byte offset pair through DBR=$06.
07:E314  16   8   BEQ $07:E320      ; A zero word at $06:C1C6 terminates the four-entry run.
07:E316  16   8   PHX               ; Preserve X across the explosion helper.
07:E317  16   8   JSL $02DED5       ; Pass the packed signed X/Y offsets in 16-bit A.
07:E31B  16   8   PLX               ; Restore the byte cursor.
07:E31C  16   8   INX
07:E31D  16   8   INX
07:E31E  16   8   BRA $07:E311      ; Advance by two bytes and repeat.
```

### 07:E320

Restore the explosion caller status.

```asm
; Source    M   X   Instruction       Interpretation
07:E320  16   8   PLP               ; Return to the byte widths saved on entry.
```

### 07:E321

Explosion helper return.

```asm
; Source    M   X   Instruction       Interpretation
07:E321   8   8   RTS               ; Resume the destruction handler at its patch call.
```

### 02:E15C

Initialize the housing from a five-byte enemy record.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30
02:E15E  16  16   STZ $30           ; Clear the word beginning at the hit gate.
02:E160  16  16   LDA $0A
02:E162  16  16   AND #$00FF
02:E165  16  16   DEC A             ; Subtract one from the masked byte ID.
02:E166  16  16   STA $0000
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; Compute five times that value. For $24 the byte offset is $AF.
02:E16F  16  16   STA $0000
02:E172  16  16   TAX
02:E173  16  16   STZ $1A           ; Clear the velocity and acceleration words through +$1F.
02:E175  16  16   STZ $1C
02:E177  16  16   STZ $1E
02:E179  16  16   SEP #$20
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01           ; Select routine 2.
02:E17F   8  16   LDA $E290,X
02:E182   8  16   STA $26           ; Copy contact damage one from $06:E33F.
02:E184   8  16   LDA $E291,X
02:E187   8  16   STA $27           ; Copy HP 32 from $06:E340.
02:E189   8  16   LDA $E292,X
02:E18C   8  16   STA $28           ; Copy receiver 2 from $06:E341.
02:E18E   8  16   LDA $E28E,X
02:E191   8  16   STA $16           ; Copy assembly $43 from $06:E33D.
02:E193   8  16   LDA $E28F,X       ; Load lookup index $46. The exchanges around zeroing A form a zero-extended index.
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX
02:E19B   8  16   LDA $7F8200,X
02:E19F   8  16   STA $18           ; Copy the runtime byte from $7F:8246.
02:E1A1   8  16   LDA $7F8300,X
02:E1A5   8  16   STA $11           ; Copy the flags from $7F:8346.
02:E1A7   8  16   STZ $10           ; Clear the saved flags. The housing copies +$11 back into +$10 after this return.
02:E1A9   8  16   SEP #$30          ; Return to M8/X8.
02:E1AB   8   8   RTL
```

### 02:D859

Gust and fragment allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30
02:D85B  16  16   LDX #$1818        ; Start at $1818 with both registers wide.
02:D85E  16  16   LDA $0000,X       ; Check the whole first word, including routine byte +$01.
02:D861  16  16   BEQ $02:D8C1      ; Zero branches to the success return with X still pointing to the record.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Use a 32-byte stride.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18
02:D86C  16  16   BCC $02:D85E      ; Scan below $1D18. This is a 40-record pool.
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; On exhaustion return one with Z clear and 16-bit indexes.
02:D872   8  16   RTL
```

### 02:D8C1

Free record return.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; SEP #$22 sets byte A and the zero flag. X remains 16-bit for the caller.
02:D8C3   8  16   RTL
```

### 00:DB07

Ordinary effect dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:DB07   8   8   REP #$20
00:DB09  16   8   LDA #$1818
00:DB0C  16   8   TCD               ; Install each effect slot as the direct page.
00:DB0D  16   8   SEP #$30          ; Use byte registers for the status and ID reads.
00:DB0F   8   8   LDA $00
00:DB11   8   8   BEQ $00:DB1E      ; Skip inactive records.
00:DB13   8   8   LDA #$80
00:DB15   8   8   TRB $0E           ; Clear the previous submission bit.
00:DB17   8   8   LDA $0A
00:DB19   8   8   ASL A             ; Double the effect ID. $1F becomes $3E.
00:DB1A   8   8   TAX
00:DB1B   8   8   JSR ($F527,X)     ; The short-call word at $00:F565 selects the gust veneer.
00:DB1E   8   8   REP #$21
00:DB20  16   8   TDC
00:DB21  16   8   ADC #$0020        ; Advance the direct-page address by $20 bytes.
00:DB24  16   8   CMP #$1D18
00:DB27  16   8   BCC $00:DB0C      ; Continue below $1D18.
00:DB29  16   8   SEP #$30
00:DB2B   8   8   RTS
```

### 00:F645

Effect $1F veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:F645   8   8   JSL $02F7C7       ; Enter the gust controller with M8/X8.
00:F649   8   8   RTS
```

### 02:F7C7

Gust routine dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:F7C7   8   8   LDX $01           ; Read the routine byte as a byte offset.
02:F7C9   8   8   JSR ($F7CD,X)     ; Three bank-$02 words lead to setup, movement and release.
02:F7CC   8   8   RTL
```

### 02:F7D3

Gust initialization separate from the first upward displacement.

```asm
; Source    M   X   Instruction       Interpretation
02:F7D3   8   8   SEP #$30
02:F7D5   8   8   LDA #$04
02:F7D7   8   8   STA $12           ; Select display offset 4.
02:F7D9   8   8   LDA #$02
02:F7DB   8   8   STA $01           ; Install routine 2.
02:F7DD   8   8   LDA #$01
02:F7DF   8   8   JSL $04B967       ; Start animation selector one.
02:F7E3   8   8   REP #$20
02:F7E5  16   8   LDA #$1000
02:F7E8  16   8   STA $1C           ; Set upward speed $1000 in 8.8 units, equivalent to 16 pixels per movement update.
02:F7EA  16   8   STZ $1A           ; Zero horizontal velocity.
02:F7EC  16   8   SEP #$20          ; Restore byte A before returning.
02:F7EE   8   8   RTS
```

### 02:F7EF

Gust movement and three retirement tests.

```asm
; Source    M   X   Instruction       Interpretation
02:F7EF   8   8   JSL $02D636       ; Run the bounds and submission service before motion.
02:F7F3   8   8   JSL $04B94A       ; Both the out-of-window return and the gust list at $02:D6B9 leave X8. The animation helper saves and restores status with PHP and PLP.
02:F7F7   8   8   JSL $02D78E       ; The movement helper also saves and restores status, preserving byte indexes. Apply velocity before the height test.
02:F7FB   8   8   REP #$20          ; Force M16. No subsequent width change occurs before the height branch.
02:F7FD  16   8   LDA $08
02:F7FF  16   8   CMP #$01F8        ; Compare integer Y against $01F8, decimal 504. Equality still takes the owner path.
02:F802  16   8   BMI $02:F819      ; BMI tests bit 15 of the 16-bit Y minus 504 result. A set sign bit reaches $F819 with M16/X8, skipping $F804 and $F806. Y=488 is the first such value for the ordinary gust, not a separate comparison constant.
02:F804  16   8   REP #$10          ; Only the non-height path widens indexes.
02:F806  16  16   SEP #$20          ; Select M8 before reading owner status.
02:F808   8  16   LDX $1E           ; Load the saved absolute WRAM owner offset.
02:F80A   8  16   LDA $0000,X
02:F80D   8  16   BEQ $02:F819      ; An empty owner reaches $F819 with M8/X16. At this width $F81B loads #$04, $F81D stores +$01 and $F81F returns. Release waits for routine 4.
02:F80F   8  16   LDA $0001,X
02:F812   8  16   CMP #$04
02:F814   8  16   BEQ $02:F819      ; Owner routine 4 takes the same byte-width delayed path. No actor ID or slot-generation comparison appears.
02:F816   8  16   SEP #$10          ; A nonempty owner outside routine 4 leaves the gust active and returns with X8.
02:F818   8   8   RTS
```

### 02:F819

Height exit decoded with the actual M16 entry width.

```asm
; Source    M   X   Instruction       Interpretation
02:F819  16   8   SEP #$10          ; SEP #$10 narrows indexes alone. The height branch retains M16. The two owner branches retain M8 instead.
02:F81B  16   8   LDA #$8504        ; With M16 the high immediate byte is $85, which the M8 path would execute as its store opcode.
02:F81E  16   8   ORA ($60,X)       ; The M16 path consumes $60 as the indexed-indirect operand. The M8 path would execute it as RTS. The OR result does not gate the following release call.
```

### 02:F820

Immediate height release and ordinary routine 4 share the same entry.

```asm
; Source    M   X   Instruction       Interpretation
02:F820  16   8   JSL $02D928       ; Height fallthrough enters M16/X8. A scheduled routine-4 call enters M8/X8. The common slot clear normalizes A internally and returns with M8.
02:F824  16   8   RTS               ; Return to the short-call dispatcher with the slot already cleared.
```

### 02:D928

Common local release without event rearming.

```asm
; Source    M   X   Instruction       Interpretation
02:D928  16   8   REP #$20          ; Force M16 on both direct and delayed release, so the header clears regardless of incoming A width.
02:D92A  16   8   STZ $00           ; Clear status and routine in one word store.
02:D92C  16   8   STZ $02           ; Clear the next substate word.
02:D92E  16   8   STZ $0E           ; Clear the display and animation-flag pair.
02:D930  16   8   SEP #$20          ; Return with byte A. The preceding event flag release is bypassed.
02:D932   8   8   RTL
```

### 02:D78E

Displacement arithmetic used by the gust.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP
02:D78F   8   8   REP #$21          ; Clear carry and widen A.
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A
02:D795  16   8   STA $04           ; Add X velocity to the fractional byte and low integer byte.
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0      ; A negative speed uses sign extension in the remaining integer byte.
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06           ; Commit the high X byte.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract the vertical speed word. For gusts +$1000 moves upward exactly 16 pixels.
02:D7AB  16   8   STA $07           ; Store the fractional and low integer bytes.
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9      ; Skip sign extension for the positive gust word.
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000
02:D7BE   8   8   STA $09           ; Store the high Y byte after propagating borrow.
02:D7C0   8   8   PLP               ; Restore the saved status.
```

### 02:D7C1

Return to the height check.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; The gust next explicitly selects M16.
```

### 02:D636

Housing and gust share the same bounds gate.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D         ; Subtract the camera X word.
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; Reject a biased X coordinate outside the unsigned range 0 through 319.
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60         ; Subtract camera Y.
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; The Y range after adding 32 is 0 through 287 inclusive.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Outside the window only clear +$0E. No release call occurs.
02:D65A   8   8   RTL
```

### 02:D65B

Submit an in-window slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Write $81 before trying to append to the list.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12
02:D665   8   8   BPL $02:D669      ; Use the nonnegative list offset from +$12.
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; The gust uses 4 and the housing uses 8.
```

### 02:D6B9

Gust submission capacity.

```asm
; Source    M   X   Instruction       Interpretation
02:D6B9   8   8   LDA $00EB         ; Read the independent count at $EB.
02:D6BC   8   8   CMP #$20
02:D6BE   8   8   BCS $02:D6CD      ; At 32 or more skip the append without clearing +$0E.
02:D6C0   8   8   ASL A
02:D6C1   8   8   TAX
02:D6C2   8   8   REP #$20
02:D6C4  16   8   TDC
02:D6C5  16   8   STA $07C0,X       ; Store the direct-page pointer in $07C0 indexed by twice the count.
02:D6C8  16   8   SEP #$20
02:D6CA   8   8   INC $00EB         ; Increment the list count only after the write.
02:D6CD   8   8   RTL
```

### 02:D6E3

Housing submission capacity.

```asm
; Source    M   X   Instruction       Interpretation
02:D6E3   8   8   LDA $00ED         ; Read the independent count at $ED.
02:D6E6   8   8   CMP #$20
02:D6E8   8   8   BCS $02:D6F7      ; At 32 or more skip the append without clearing +$0E.
02:D6EA   8   8   ASL A
02:D6EB   8   8   TAX
02:D6EC   8   8   REP #$20
02:D6EE  16   8   TDC
02:D6EF  16   8   STA $0840,X       ; Store the direct-page pointer in $0840 indexed by twice the count.
02:D6F2  16   8   SEP #$20
02:D6F4   8   8   INC $00ED         ; Increment the list count only after the write.
02:D6F7   8   8   RTL
```

### 04:CB74

Housing weapon scan admission.

```asm
; Source    M   X   Instruction       Interpretation
04:CB74   8   8   REP #$50          ; Clear index-width and overflow flags. A remains byte wide.
04:CB76   8  16   LDA $27
04:CB78   8  16   AND #$7F
04:CB7A   8  16   STA $27           ; Clear HP bit 7 before testing the remaining value.
04:CB7C   8  16   BEQ $04:CBBF      ; No HP returns zero.
04:CB7E   8  16   LDA $30
04:CB80   8  16   BNE $04:CBBF      ; Nonzero +$30 blocks the scan.
04:CB82   8  16   LDA $0E
04:CB84   8  16   BEQ $04:CBBF      ; An out-of-window slot returns zero, which still admits lift at $07:E230.
04:CB86   8  16   LDX #$10D8        ; Start the nine-slot weapon scan at $10D8.
04:CB89   8  16   SEP #$20
04:CB8B   8  16   LDA $0000,X
04:CB8E   8  16   BEQ $04:CBB3      ; Skip an inactive weapon.
04:CB90   8  16   LDA $0030,X
04:CB93   8  16   BNE $04:CBB3      ; Skip a weapon whose +$30 gate is set.
04:CB95   8  16   LDA $000A,X
04:CB98   8  16   CMP #$12
04:CB9A   8  16   BNE $04:CBA2      ; Other IDs take the exclusion checks.
04:CB9C   8  16   LDA $2F
04:CB9E   8  16   BNE $04:CBB3      ; For weapon $12 skip this slot when housing +$2F is nonzero.
04:CBA0   8  16   BRA $04:CBAA      ; Otherwise try the overlap service.
```

### 04:CBA2

First eligible weapon overlap.

```asm
; Source    M   X   Instruction       Interpretation
04:CBA2   8  16   CMP #$0C
04:CBA4   8  16   BEQ $04:CBBF      ; ID $0C exits the scan with zero.
04:CBA6   8  16   CMP #$15
04:CBA8   8  16   BEQ $04:CBBF      ; ID $15 also returns zero rather than trying the next slot.
04:CBAA   8  16   JSL $04CC5C       ; Run the shared overlap service.
04:CBAE   8  16   BCC $04:CBB3      ; Carry clear advances to the next weapon.
04:CBB0   8  16   JMP $CEDC         ; A hit transfers to receiver processing.
```

### 04:CBB3

Weapon stride and zero return.

```asm
; Source    M   X   Instruction       Interpretation
04:CBB3   8  16   REP #$21
04:CBB5  16  16   TXA
04:CBB6  16  16   ADC #$0040        ; Advance $40 bytes per slot.
04:CBB9  16  16   TAX
04:CBBA  16  16   CMP #$1318
04:CBBD  16  16   BCC $04:CB89      ; Repeat below $1318.
04:CBBF  16  16   SEP #$30          ; All no-hit branches restore M8/X8 here.
04:CBC1   8   8   LDA #$00          ; Return zero with the zero flag set.
04:CBC3   8   8   RTL
```

### 04:CEDC

Weapon ID and receiver table lookup.

```asm
; Source    M   X   Instruction       Interpretation
04:CEDC   8  16   STZ $33           ; Clear the previous special damage byte.
04:CEDE   8  16   REP #$20
04:CEE0  16  16   STX $1F30         ; Store the 16-bit weapon slot address.
04:CEE3  16  16   LDA $000A,X
04:CEE6  16  16   AND #$00FF
04:CEE9  16  16   STA $0000         ; Save the zero-extended weapon ID as column.
04:CEEC  16  16   LDA $28
04:CEEE  16  16   AND #$00FF
04:CEF1  16  16   ASL A             ; Double receiver 2 for the relative offset word at $06:E4A9.
04:CEF2  16  16   TAY
04:CEF3  16  16   LDA $E4A5,Y       ; Read $00B8, relative to $06:E4A5.
04:CEF6  16  16   CLC
04:CEF7  16  16   ADC $0000         ; Add the weapon column to the row displacement.
04:CEFA  16  16   TAY
04:CEFB  16  16   SEP #$20
04:CEFD   8  16   STZ $0005         ; Clear the second return flag.
04:CF00   8  16   LDA $0000
04:CF03   8  16   STA $1F2F         ; Record the weapon column.
04:CF06   8  16   LDA #$01
04:CF08   8  16   STA $0004         ; Initialize the return code to one.
04:CF0B   8  16   LDA #$00
04:CF0D   8  16   XBA
04:CF0E   8  16   LDA $E4A5,Y       ; Read one byte from $06:E55D plus the column.
04:CF11   8  16   BPL $04:CF22      ; Nonnegative values go to ordinary damage handling.
04:CF13   8  16   STX $0000
04:CF16   8  16   AND #$7F
04:CF18   8  16   TAX
04:CF19   8  16   JSR ($CFE4,X)     ; A high-bit entry dispatches through a different table.
04:CF1C   8  16   LDX $0000
04:CF1F   8  16   JMP $CFA3         ; Rejoin shared hit processing.
```

### 04:CF5C

Ordinary lethal hit return code setup.

```asm
; Source    M   X   Instruction       Interpretation
04:CF5C   8  16   STZ $27           ; Clear the remaining enemy HP.
04:CF5E   8  16   LDA #$06
04:CF60   8  16   STA $0001,X       ; Set weapon routine 6.
04:CF63   8  16   LDA #$FF
04:CF65   8  16   STA $0004         ; Set the result byte to $FF.
04:CF68   8  16   BRA $04:CF9F      ; Continue through shared finalization.
```

### 04:CFBF

Restore weapon-hit result flags at the call boundary.

```asm
; Source    M   X   Instruction       Interpretation
04:CFBF   8  16   LDA $0004
04:CFC2   8  16   PHA               ; Preserve the result byte under the auxiliary flag and X.
04:CFC3   8  16   LDA $0005
04:CFC6   8  16   PHA
04:CFC7   8  16   PHX
04:CFC8   8  16   JSL $04D781       ; Call the common hit helper.
04:CFCC   8  16   PLX
04:CFCD   8  16   REP #$20
04:CFCF  16  16   LDA $0000
04:CFD2  16  16   STA $0033,X       ; Copy two result words to the weapon record.
04:CFD5  16  16   LDA $0002
04:CFD8  16  16   STA $0035,X
04:CFDB  16  16   SEP #$30          ; Restore both byte widths.
04:CFDD   8   8   PLA
04:CFDE   8   8   BEQ $04:CFE2      ; A zero auxiliary byte skips the overflow flag set.
04:CFE0   8   8   SEP #$40
04:CFE2   8   8   PLA               ; Pull the original result last. Its Z and N flags feed the turbine branches.
04:CFE3   8   8   RTL
```

### 02:D96D

Select one debris subtype and orientation before allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:D96D   8   8   PHP
02:D96E   8   8   REP #$30
02:D970  16  16   TAX
02:D971  16  16   AND #$0080
02:D974  16  16   STA $0004         ; Keep argument bit 7 separately. The four turbine requests leave this clear.
02:D977  16  16   TXA
02:D978  16  16   AND #$0003
02:D97B  16  16   STA $0002         ; Keep the low two bits as a per-actor index.
02:D97E  16  16   LDA $0A
02:D980  16  16   AND #$00FF
02:D983  16  16   ASL A
02:D984  16  16   ASL A
02:D985  16  16   CLC
02:D986  16  16   ADC $0002         ; Use actor ID times four plus the fragment index.
02:D989  16  16   TAX
02:D98A  16  16   SEP #$20
02:D98C   8  16   LDA $12
02:D98E   8  16   STA $0000         ; Overwrite scratch byte zero with +$12.
02:D991   8  16   JSL $04BE35       ; Draw orientation before testing the effect pool.
02:D995   8  16   AND #$C0
02:D997   8  16   STA $0001         ; Save the two high random bits in scratch byte one.
02:D99A   8  16   LDA $06A69F,X     ; For ID $24 the four entries at $06:A72F are 2, 3, 4 and 5.
02:D99E   8  16   BPL $02:D9A3      ; All four values are nonnegative, so all four calls reach the allocation path.
02:D9A0   8  16   PLP               ; Negative table entries would restore status and reject that request.
```

### 02:D9A3

Continue a supported debris request.

```asm
; Source    M   X   Instruction       Interpretation
02:D9A3   8  16   ORA $0004         ; Reapply argument bit 7.
02:D9A6   8  16   BRA $02:D9C1      ; Jump to the common effect producer.
```

### 02:D9C1

Produce the shared debris record.

```asm
; Source    M   X   Instruction       Interpretation
02:D9C1   8  16   SEP #$20
02:D9C3   8  16   REP #$10
02:D9C5   8  16   STA $0002         ; Save the selected subtype.
02:D9C8   8  16   LDA #$2B
02:D9CA   8  16   STA $0003         ; Set effect ID $2B independently of the earlier scratch write at the housing.
02:D9CD   8  16   JSL $02D859       ; Request a slot from the same 40-record pool as gusts.
02:D9D1   8  16   BNE $02:DA18      ; Failure leaves no new child and returns carry set.
02:D9D3   8  16   LDA #$01
02:D9D5   8  16   STA $0000,X       ; Mark the record occupied.
02:D9D8   8  16   LDA $16
02:D9DA   8  16   STA $0016,X       ; Copy the assembly and then +$18 from the parent.
02:D9DD   8  16   LDA $18
02:D9DF   8  16   STA $0018,X
02:D9E2   8  16   LDA $0000
02:D9E5   8  16   STA $0012,X       ; Copy the saved display offset.
02:D9E8   8  16   LDA $0003
02:D9EB   8  16   STA $000A,X       ; Write effect ID $2B.
02:D9EE   8  16   LDA $0002
02:D9F1   8  16   STA $000B,X       ; Write subtype 2 through 5 for this actor.
02:D9F4   8  16   LDA $0001
02:D9F7   8  16   AND #$C0
02:D9F9   8  16   EOR $11
02:D9FB   8  16   STA $0011,X       ; XOR the random orientation bits with the parent flags.
02:D9FE   8  16   REP #$20
02:DA00  16  16   STZ $000C         ; Clear the scratch word at $000C.
02:DA03  16  16   LDA $05
02:DA05  16  16   STA $0005,X       ; Copy integer X.
02:DA08  16  16   LDA $08
02:DA0A  16  16   STA $0008,X       ; Copy integer Y.
02:DA0D  16  16   SEP #$20
02:DA0F   8  16   LDA $0002
02:DA12   8  16   STX $0002         ; Publish the record address in scratch.
02:DA15   8  16   PLP               ; Restore the caller widths.
```

### 02:DA16

Debris success.

```asm
; Source    M   X   Instruction       Interpretation
02:DA16   8   8   CLC               ; Return carry clear.
02:DA17   8   8   RTL
```

### 02:DA18

Debris failure.

```asm
; Source    M   X   Instruction       Interpretation
02:DA18   8  16   PLP               ; Restore the saved status on allocation failure.
```

### 02:DA19

Failed debris result.

```asm
; Source    M   X   Instruction       Interpretation
02:DA19   8   8   SEC               ; Return carry set. The turbine still tries the next index.
02:DA1A   8   8   RTL
```

### 02:DED5

Unpack a signed explosion pair.

```asm
; Source    M   X   Instruction       Interpretation
02:DED5  16   8   PHP
02:DED6  16   8   REP #$20
02:DED8  16   8   STA $0004         ; Save the pair in scratch before masking A.
02:DEDB  16   8   AND #$00FF
02:DEDE  16   8   BIT #$0080
02:DEE1  16   8   BEQ $02:DEE6      ; Sign-extend the low X byte only when its high bit is set.
02:DEE3  16   8   ORA #$FF00
02:DEE6  16   8   CLC
02:DEE7  16   8   ADC $05
02:DEE9  16   8   STA $0000         ; Store housing X plus the signed displacement.
02:DEEC  16   8   LDA $0004
02:DEEF  16   8   XBA               ; Move the high Y byte into the low byte.
02:DEF0  16   8   AND #$00FF
02:DEF3  16   8   BIT #$0080
02:DEF6  16   8   BEQ $02:DEFB      ; A nonnegative Y offset skips sign extension.
02:DEF8  16   8   ORA #$FF00
02:DEFB  16   8   CLC
02:DEFC  16   8   CLC
02:DEFD  16   8   ADC $08
02:DEFF  16   8   STA $0002         ; Store housing Y plus the signed displacement.
02:DF02  16   8   LDA #$0508
02:DF05  16   8   STA $0004         ; Set the helper parameter word.
02:DF08  16   8   JSL $04D6AE       ; Request an effect at the computed location.
```

### 02:C411

Resolve the stage-specific patch pointer.

```asm
; Source    M   X   Instruction       Interpretation
02:C411   8   8   PHP
02:C412   8   8   SEP #$30
02:C414   8   8   XBA
02:C415   8   8   LDA #$00
02:C417   8   8   XBA
02:C418   8   8   ASL A             ; Double the byte patch ID. ID 8 gives offset $10.
02:C419   8   8   TAY
02:C41A   8   8   PHD
02:C41B   8   8   PHB
02:C41C   8   8   LDA #$05
02:C41E   8   8   PHA
02:C41F   8   8   PLB               ; Switch data bank to $05 for the patch directory.
02:C420   8   8   PEA $0000
02:C423   8   8   PLD               ; Use page zero for the scratch destination.
02:C424   8   8   REP #$31
02:C426  16  16   LDA $1FAE
02:C429  16  16   AND #$00FF
02:C42C  16  16   ASL A             ; Double the stage byte. Stage 2 gives index 4.
02:C42D  16  16   TAX
02:C42E  16  16   TYA
02:C42F  16  16   ADC $E739,X       ; Add the stage displacement $30 to the patch offset $10.
02:C432  16  16   TAX
02:C433  16  16   LDA $E739,X       ; The word at $05:E779 resolves to $05:EA64.
02:C436  16  16   STA $20           ; Save that patch address in page-zero scratch.
```

## Sources

- `docs/enemies/native/review/X3-WindTurbine.md`
- `XSharp.Enemies.X3/Enemies/Functional/WindTurbine.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3ShatterPiece.cs`
- `XSharp.Tests/X3WindTurbineReviewTests.cs`
- `tests/XSharp.LevelSmoke/WindTurbineSmoke.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/02.xlevel`
- `docs/parity/x3-triad-thunder/README.md`

## Open questions

- WindTurbineGust.OnThink sets retiring for either cause. WindTurbineEmitsIndependentRisingEffectsAndReleasesAfterCrossingTheCutoff expects survival through movement 26 and removal on the next update. The native height path calls $02:D928 in movement 26. The owner-loss path alone has the byte-width store and short return. The value read by the incidental ORA and any visible effect of already submitted display pointers were not measured.
- For authored placements XSharp uses a relative cutoff and an entity reference. The native test uses absolute $01F8 and a raw owner pointer. No live slot-reuse trace was made. The nonzero destruction substate and special-hit entries are decoded without claiming a normal-stage trigger.
- The package establishes placement, not camera admission timing. No emulator, managed tests or builds were run. The patch lookup is verified through the address selection, without a fresh replay of map writes or snow shutdown. Absolute bank-$06 data accesses use the startup convention, while the patch helper explicitly selects bank $05.
