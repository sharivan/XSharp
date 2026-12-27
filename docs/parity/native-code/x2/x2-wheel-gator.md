# X2 — Wheel Gator arena, player switch latch and wave timing

On the normal X2 USA update path, the player runs before the event pool. Player direct page $09D8 makes +$AB the same byte as $0A83 checked by event $45. A nonzero byte is decremented and the player switch routine returns, including on 1 to 0. The later arena service may therefore read zero and suppress the wave again on that very update. With no other writers, one player call followed by one active arena call per update, and mapped $30 edges on updates 0 and 4, native suppression occurs on both. WheelGatorArena.OnThink tests its local switchDelay before decrementing, which misses the second edge under those inputs. A skipped wave step still permits player correction. The latch is counted in player calls and can outlive four room calls when the player is skipped. The arena independently runs a profile-driven oscillator, publishing two samples per movement step. The stage 08 CPU test and managed fixture reproduce the different results at the four-pass interval. They do not establish display timing on hardware.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $09D8 | +$AB ($0A83) | 1 | Countdown shared by the player switch routine and room suppression. Four is written by an eligible room edge. Every nonzero call to the player handler subtracts one and returns immediately. | `08:95BE`, `08:BECC`, `08:BED0`, `05:863D`, `05:8657` |
| Player direct page $09D8 | +$3A ($0A12) | 2 | Mapped pressed buttons after forced inputs. Bits 4 and 5 in the low byte are independently tested by the player and room. | `08:9450`, `08:9469`, `08:BF09`, `05:8642` |
| Player direct page $09D8 | +$36 ($0A0E) | 2 | Current held input. With a switch edge, holding both masked bits takes the base weapon path. | `08:9465`, `08:BF0F` |
| Player direct page $09D8 | +$33 | 1 | Even weapon array offset. The reviewed switch paths step in twos from zero through $14. | `08:BF05`, `08:BF25`, `08:BF38`, `08:BF4B` |
| Player direct page $09D8 | +$05 ($09DD) | 1 | Low integer X byte used for the horizontal sample lookup. | `05:87AF` |
| Player direct page $09D8 | +$08 ($09E0) | 1 | Low integer Y byte. Correcting the surface retains the adjacent fraction and high byte. | `05:87B3`, `05:87C3` |
| Player direct page $09D8 | +$2C ($0A04) | 1 | Support byte cleared after the player call, then written as $04 on successful arena correction. | `00:CEA8`, `05:87C8` |
| Absolute low memory | $1F24 | 1 | A nonzero value skips the player call at this scheduler site. | `00:CE9F` |
| Absolute low memory | $1F27 | 1 | Event service mode. Zero runs the ordinary active slot scan. | `00:CEE4`, `00:D1D0` |
| Arena event $45 direct page | +$0A | 1 | ID $45 selects offset $8A in the bank-zero event table. | `00:D221` |
| Arena event $45 direct page | +$01 | 1 | Even byte offset from $00 to $14 into the phase table. Absolute $0001 is separate scratch. | `05:8639`, `05:8675`, `05:86A5`, `05:86CA`, `05:86DE`, `05:86E9` |
| Arena event $45 direct page | +$07 | 3 | Height in 1/256 units, low byte first. Only the integer word is initialized here. The high integer byte participates in phase comparisons but is omitted from the ring. | `05:8725`, `05:86F6`, `05:8737`, `05:87A0`, `05:87A6`, `05:87AC` |
| Arena event $45 direct page | +$33 | 3 | Signed little-endian velocity in 1/256 units per movement call. Each movement updates velocity before height. | `05:8761`, `05:8766`, `05:876B`, `05:8778`, `05:878D`, `05:879E` |
| Arena event $45 direct page | +$36 | 1 | Unsigned acceleration magnitude. The outward leg subtracts one extra unit because carry starts clear. | `05:8770`, `05:8776`, `05:878B` |
| Arena event $45 direct page | +$39 | 1 | Profile number. Idle is 5, pulse profiles run from 0 to 4. | `05:8682`, `05:86A7`, `05:86AA`, `05:86CD`, `05:86E4` |
| Arena event $45 direct page | +$3A | 2 | Unsigned integer reference height $0100, compared with the integer word at +$08. | `05:8721`, `05:8723`, `05:86F8`, `05:8717` |
| Arena event $45 direct page | +$3C | 1 | Remaining full cycles of this pulse profile. Reload only after a profile transition. | `05:86AF`, `05:86C4` |
| ROM bank $06 | $D591 | 48 | Six eight-byte profiles. Each holds outward then return data, each a signed 24-bit velocity and one unsigned acceleration. Outward speeds in profile order are 128, 448, 256, 384, 128, 48. Return speeds are their negatives. Accelerations are 4, 32, 16, 24, 4, 2 for both legs. | `05:8756`, `05:875E`, `05:8763`, `05:8768`, `05:876D` |
| ROM bank $06 | $D5C1 | 5 | One byte per non-idle profile. Repeat counts 1, 2, 1, 2, 1 total seven cycles. | `05:86AC` |
| Absolute low memory | $1F53 | 1 | Pending wave request consumed on an idle return and cleared on the final pulse return. | `05:8679`, `05:8699`, `05:86E0` |
| Absolute low memory | $1F54 | 1 | Capture flag. Nonzero bypasses correction independently of wave movement. | `05:864C`, `05:867C` |
| Absolute low memory | $1F57 | 1 | Circular buffer head. Each published pair moves it back by two modulo 128. | `05:871C`, `05:8734`, `05:8746`, `05:87D2` |
| Data bank $06 | $6B00 | 128 | Byte samples indexed by head plus half the low player X, masked to seven bits. | `05:8740`, `05:87D9` |
| Absolute low memory | $1F6C | 1 | Update request incremented once on reset and once per sample pair. | `05:872E`, `05:874F` |
| Absolute low memory | $1F6D | 2 | Two distinct byte parameters. The first is the sample value and the second is the new ring head. | `05:8749`, `05:874C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FC18` | `B3 FD` | `00` | `00:FDB3` | `00:D225` | Event $45 reads the word at $FB8E + 2 * $45 in program bank $00. |
| `05:865C` | `72 86` | `05` | `05:8672` | `05:8649` | Arena phase $00, word indexed by byte offset in program bank $05. Initialize the arena. |
| `05:865E` | `80 86` | `05` | `05:8680` | `05:8649` | Arena phase $02, word indexed by byte offset in program bank $05. Start idle profile 5. |
| `05:8660` | `8A 86` | `05` | `05:868A` | `05:8649` | Arena phase $04, word indexed by byte offset in program bank $05. Reload idle outward speed. |
| `05:8662` | `8D 86` | `05` | `05:868D` | `05:8649` | Arena phase $06, word indexed by byte offset in program bank $05. Continue idle outward movement. |
| `05:8664` | `91 86` | `05` | `05:8691` | `05:8649` | Arena phase $08, word indexed by byte offset in program bank $05. Start idle return. |
| `05:8666` | `94 86` | `05` | `05:8694` | `05:8649` | Arena phase $0A, word indexed by byte offset in program bank $05. Continue idle return. |
| `05:8668` | `AA 86` | `05` | `05:86AA` | `05:8649` | Arena phase $0C, word indexed by byte offset in program bank $05. Load pulse repetitions. |
| `05:866A` | `B5 86` | `05` | `05:86B5` | `05:8649` | Arena phase $0E, word indexed by byte offset in program bank $05. Reload pulse outward speed. |
| `05:866C` | `B8 86` | `05` | `05:86B8` | `05:8649` | Arena phase $10, word indexed by byte offset in program bank $05. Continue pulse outward movement. |
| `05:866E` | `BC 86` | `05` | `05:86BC` | `05:8649` | Arena phase $12, word indexed by byte offset in program bank $05. Start pulse return. |
| `05:8670` | `BF 86` | `05` | `05:86BF` | `05:8649` | Arena phase $14, word indexed by byte offset in program bank $05. Continue pulse return. |
| `00:CEA5` | `28 94 08` | encoded | `08:9428` | `00:CEA4` | Long player call before the event scan. |
| `00:CEEF` | `C1 D1` | `00` | `00:D1C1` | `00:CEEE` | Normal event pool. |
| `00:D1CE` | `11 D2` | `00` | `00:D211` | `00:D1CD` | Ordinary slot processing. |
| `00:FDB4` | `39 86 05` | encoded | `05:8639` | `00:FDB3` | Long call into the room service. |
| `08:946E` | `CC BE` | `08` | `08:BECC` | `08:946D` | Player switch handling and latch decrement. |
| `05:8652` | `AF 87` | `05` | `05:87AF` | `05:8651` | Correction after phase dispatch or suppression. |
| `05:87BA` | `CC 87` | `05` | `05:87CC` | `05:87B9` | Return probe comparison in carry. |
| `05:8673` | `1C 87` | `05` | `05:871C` | `05:8672` | Initialize oscillator reference and ring. |
| `05:86EF` | `88 87` | `05` | `05:8788` | `05:86EE` | Outward acceleration. |
| `05:870E` | `73 87` | `05` | `05:8773` | `05:870D` | Return acceleration. |
| `05:8711` | `32 87` | `05` | `05:8732` | `05:8710` | Publish the return sample pair. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

Establish the default data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Force eight-bit A and indexes before pushing a single byte.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; PLB takes $06. This is the data-bank assumption for the absolute profile loads in bank $05.
```

### 00:CE9F

Player admission in the ordinary scheduler. SEP #$10 at $00:CE77 and SEP #$20 at $00:CE8A give byte register widths.

```asm
; Source    M   X   Instruction       Interpretation
00:CE9F   8   8   LDX $1F24         ; Test the player skip flag.
00:CEA2   8   8   BNE $00:CEA8      ; A nonzero flag bypasses the player call and its switch countdown.
00:CEA4   8   8   JSL $089428       ; Player processing precedes the event loop below.
00:CEA8   8   8   STZ $0A04         ; Clear the player support byte after the call, before any new support from the room.
00:CEAB   8   8   LDA $1F35
00:CEAE   8   8   BNE $00:CECA      ; A nonzero flag jumps to $CECA. The other path processes two more pools and rejoins there.
```

### 00:CEE4

Select the event pool path after the intervening services.

```asm
; Source    M   X   Instruction       Interpretation
00:CEE4   8   8   LDA $1F27
00:CEE7   8   8   BEQ $00:CEEE      ; A clear $1F27 selects the normal scan.
00:CEE9   8   8   JSR $D1E3         ; The alternate scan retains a separate activity test.
00:CEEC   8   8   BRA $00:CEF1      ; Skip the ordinary scan after the alternate call.
```

### 00:CEEE

Run the ordinary event pool.

```asm
; Source    M   X   Instruction       Interpretation
00:CEEE   8   8   JSR $D1C1         ; Event $45 is serviced here if present in an active slot.
```

### 08:9428

Establish the player direct page.

```asm
; Source    M   X   Instruction       Interpretation
08:9428   8   8   PHP               ; Save incoming flags and direct page.
08:9429   8   8   PHD
08:942A   8   8   SEP #$30          ; Use byte accumulator and indexes.
08:942C   8   8   PEA $09D8         ; Push a 16-bit direct-page base.
08:942F   8   8   PLD               ; Set D to $09D8. The later +$AB read aliases the arena latch.
08:9430   8   8   JSL $08D71C       ; Call the player helper before input preparation.
```

### 08:944E

Prepare the two input words, then call the switch handler.

```asm
; Source    M   X   Instruction       Interpretation
08:944E   8   8   REP #$20          ; Use word-width A to update both bytes of each input field.
08:9450  16   8   LDA $3A
08:9452  16   8   STA $A0           ; Keep a copy of the incoming pressed word.
08:9454  16   8   LDA $9C
08:9456  16   8   ORA $9E
08:9458  16   8   AND #$4000
08:945B  16   8   BEQ $08:9463      ; Skip removal of bit $4000 when neither forced input word requests it.
08:945D  16   8   TRB $36
08:945F  16   8   TRB $3A           ; TRB removes the selected bit from the current pressed word.
08:9461  16   8   TRB $A0           ; The saved copy is cleared for that bit as well.
08:9463  16   8   LDA $9C
08:9465  16   8   TSB $36           ; Merge forced held buttons.
08:9467  16   8   LDA $9E
08:9469  16   8   TSB $3A           ; Merge forced presses into the word whose low byte is $0A12.
08:946B  16   8   SEP #$20          ; Return A to byte width before the latch test.
08:946D   8   8   JSR $BECC         ; Call the player switch routine before the subsequent player state dispatch.
```

### 08:95B0

A separate player setup path clears the latch.

```asm
; Source    M   X   Instruction       Interpretation
08:95B0  16   8   SEP #$20          ; The preceding word stores end here.
08:95B2   8   8   INC $0E
08:95B4   8   8   STZ $30
08:95B6   8   8   STZ $88
08:95B8   8   8   STZ $8A
08:95BA   8   8   STZ $7F
08:95BC   8   8   STZ $80
08:95BE   8   8   STZ $AB           ; Reset the same byte that the arena writes. Four player calls are required only without a reset or another writer.
08:95C0   8   8   LDA #$03
08:95C2   8   8   STA $67
08:95C4   8   8   LDA #$08
08:95C6   8   8   STA $2F
08:95C8   8   8   JMP $C335         ; Continue player setup outside this review.
```

### 08:BECB

Shared early return for switch eligibility failures.

```asm
; Source    M   X   Instruction       Interpretation
08:BECB   8   8   RTS               ; Several checks below branch to this RTS.
```

### 08:BECC

Consume one count before testing other player switch conditions.

```asm
; Source    M   X   Instruction       Interpretation
08:BECC   8   8   LDA $AB           ; Direct-page +$AB reads $09D8 + $AB = $0A83.
08:BECE   8   8   BEQ $08:BED3      ; Zero on entry opens the normal switch checks.
08:BED0   8   8   DEC $AB           ; Decrement a nonzero byte exactly once, even when another switch condition would fail.
08:BED2   8   8   RTS               ; Return unconditionally after the decrement. An incoming 1 gives a zero visible to the later arena check.
```

### 08:BED3

Only a zero latch reaches the player eligibility tests.

```asm
; Source    M   X   Instruction       Interpretation
08:BED3   8   8   LDA $1F36
08:BED6   8   8   BNE $08:BECB      ; Reject when $1F36 is nonzero.
08:BED8   8   8   LDA $6E
08:BEDA   8   8   BNE $08:BECB      ; Reject a nonzero player +$6E.
08:BEDC   8   8   LDA $35
08:BEDE   8   8   BNE $08:BECB      ; Reject a nonzero player +$35.
08:BEE0   8   8   LDA $7E
08:BEE2   8   8   LSR A
08:BEE3   8   8   BCS $08:BECB      ; Reject bit 0 of +$7E.
08:BEE5   8   8   LDA $1F45
08:BEE8   8   8   BNE $08:BECB      ; Reject a nonzero $1F45.
08:BEEA   8   8   LDA $02
08:BEEC   8   8   CMP #$18
08:BEEE   8   8   BEQ $08:BECB      ; Reject player substate $18.
08:BEF0   8   8   CMP #$42
08:BEF2   8   8   BEQ $08:BECB      ; Also reject $42.
08:BEF4   8   8   LDA $3B
08:BEF6   8   8   AND #$0C
08:BEF8   8   8   CMP #$0C
08:BEFA   8   8   BNE $08:BF09      ; If both high-byte bits are not present, continue to the ordinary low-byte switch checks.
08:BEFC   8   8   LDA $1FD0
08:BEFF   8   8   BIT #$04
08:BF01   8   8   BEQ $08:BF09      ; Without bit 2 of $1FD0 use ordinary switching.
08:BF03   8   8   LDA #$12
08:BF05   8   8   STA $33           ; This special input writes weapon selector $12.
08:BF07   8   8   BRA $08:BF56      ; Join the selection tail.
```

### 08:BF09

Test the same switch mask as event $45 and walk lower weapon selectors.

```asm
; Source    M   X   Instruction       Interpretation
08:BF09   8   8   LDA $3A
08:BF0B   8   8   BIT #$30          ; Test $30 in the pressed byte. BIT leaves A intact.
08:BF0D   8   8   BEQ $08:BF17      ; If clear, skip the both-held check.
08:BF0F   8   8   LDA $36
08:BF11   8   8   AND #$30
08:BF13   8   8   CMP #$30
08:BF15   8   8   BEQ $08:BF38      ; A switch edge with both switches held selects zero.
08:BF17   8   8   LDA $3A
08:BF19   8   8   BIT #$20
08:BF1B   8   8   BEQ $08:BF41      ; Without bit $20, test the opposite switch.
08:BF1D   8   8   LDA $33
08:BF1F   8   8   BEQ $08:BF32      ; Wrap from selector zero to $14.
08:BF21   8   8   CMP #$02
08:BF23   8   8   BEQ $08:BF38      ; From two the next lower choice is zero.
08:BF25   8   8   DEC $33           ; Two decrements step back one word in the ownership array.
08:BF27   8   8   DEC $33
08:BF29   8   8   LDX $33
08:BF2B   8   8   BIT $1FB9,X       ; BIT uses bit 6 of the indexed entry to set V.
08:BF2E   8   8   BVS $08:BF56      ; An available entry joins the selection tail.
08:BF30   8   8   BRA $08:BF1D      ; Otherwise try the next lower selector.
```

### 08:BF32

Wrap reverse selection.

```asm
; Source    M   X   Instruction       Interpretation
08:BF32   8   8   LDA #$14
08:BF34   8   8   STA $33           ; Write the highest even offset.
08:BF36   8   8   BRA $08:BF29      ; Check this entry before decrementing.
```

### 08:BF38

Select the base weapon.

```asm
; Source    M   X   Instruction       Interpretation
08:BF38   8   8   STZ $33           ; Clear the player weapon selector.
08:BF3A   8   8   LDA #$04
08:BF3C   8   8   STA $1F23         ; Write four to $1F23, a separate byte from the room latch.
08:BF3F   8   8   BRA $08:BF7D      ; Join the base weapon path.
```

### 08:BF41

Walk higher weapon selectors.

```asm
; Source    M   X   Instruction       Interpretation
08:BF41   8   8   BIT #$10
08:BF43   8   8   BEQ $08:BFAC      ; Return if bit $10 was also clear.
08:BF45   8   8   LDA $33
08:BF47   8   8   CMP #$14
08:BF49   8   8   BEQ $08:BF38      ; Wrap $14 to zero.
08:BF4B   8   8   INC $33           ; Two increments advance by one word.
08:BF4D   8   8   INC $33
08:BF4F   8   8   LDX $33
08:BF51   8   8   BIT $1FB9,X       ; Check ownership at the new even offset.
08:BF54   8   8   BVC $08:BF45      ; Repeat while bit 6 is clear. Otherwise continue to $BF56.
```

### 08:BFAC

Exit without a switch edge.

```asm
; Source    M   X   Instruction       Interpretation
08:BFAC   8   8   RTS               ; Return to the player update.
```

### 00:D1C1

Normal event scan, up to 15 slots of 64 bytes.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18        ; Begin at $0D18.
00:D1C6  16   8   TCD               ; The event slot becomes the direct page.
00:D1C7  16   8   SEP #$30          ; Byte A and indexes govern the slot and event dispatch.
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0      ; An empty slot skips its handler.
00:D1CD   8   8   JSR $D211         ; Call through the slot snapshot and dispatch path.
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE      ; A change of mode transfers control to the alternate loop tail.
00:D1D5   8   8   REP #$21          ; Use a 16-bit accumulator and clear carry before calculating the next slot.
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040        ; Advance by $40 bytes.
00:D1DB  16   8   CMP #$10D8
00:D1DE  16   8   BCC $00:D1C6      ; Continue while the next base is below $10D8.
00:D1E0  16   8   SEP #$30
00:D1E2   8   8   RTS
```

### 00:D211

Snapshot the slot and dispatch its event ID.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Preserve integer X before ordinary processing.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Preserve integer Y before ordinary processing.
00:D21B  16   8   SEP #$20          ; Resume byte A for activity and event ID. The pool set X to byte width.
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear bit 7 of slot +$0E.
00:D221   8   8   LDA $0A           ; The arena has ID $45.
00:D223   8   8   ASL A             ; Double in byte width to index 16-bit pointers.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Program-bank indirect jump at $FB8E + $8A reads $00:FC18. The stub RTS returns to the original caller.
```

### 00:FDB3

Arena stub in the event dispatch bank.

```asm
; Source    M   X   Instruction       Interpretation
00:FDB3   8   8   JSL $058639       ; Call the arena with the event slot as direct page and A/X both eight-bit.
00:FDB7   8   8   RTS               ; Return to the pool.
```

### 05:8639

Select a wave phase and independently correct the player.

```asm
; Source    M   X   Instruction       Interpretation
05:8639   8   8   LDX $01           ; The phase byte is already a byte offset into the word table.
05:863B   8   8   BEQ $05:8649      ; Always dispatch initialization, irrespective of the input latch.
05:863D   8   8   LDA $0A83         ; Read the post-player value of the shared latch.
05:8640   8   8   BNE $05:8649      ; Nonzero allows wave movement even if a switch was pressed.
05:8642   8   8   LDA $0A12
05:8645   8   8   BIT #$30          ; Check either switch bit of the pressed byte.
05:8647   8   8   BNE $05:8655      ; On a new eligible edge, write the latch instead of calling a phase.
05:8649   8   8   JSR ($865C,X)     ; Use one of eleven even offsets from $00 through $14. There is no range check here.
05:864C   8   8   LDA $1F54         ; The suppressed and dispatched paths share this capture test.
05:864F   8   8   BNE $05:8654      ; Capture skips the correction.
05:8651   8   8   JSR $87AF         ; Otherwise correct the player using the current ring.
05:8654   8   8   RTL
```

### 05:8655

Delay a single wave movement.

```asm
; Source    M   X   Instruction       Interpretation
05:8655   8   8   LDA #$04
05:8657   8   8   STA $0A83         ; Seed the player countdown with four.
05:865A   8   8   BRA $05:864C      ; Rejoin the capture check without changing the phase or publishing a sample.
```

### 05:8672

Initialize event $45.

```asm
; Source    M   X   Instruction       Interpretation
05:8672   8   8   JSR $871C         ; Seed the oscillator and reset the ring cursor.
05:8675   8   8   INC $01           ; Two direct-page increments select offset $02.
05:8677   8   8   INC $01
05:8679   8   8   STZ $1F53         ; Clear the wave request.
05:867C   8   8   STZ $1F54         ; Clear the capture gate.
05:867F   8   8   RTS
```

### 05:8680

Idle profile entry, outward load and movement.

```asm
; Source    M   X   Instruction       Interpretation
05:8680   8   8   LDA #$05
05:8682   8   8   STA $39           ; Select idle profile 5.
05:8684   8   8   INC $0001         ; Both increments use absolute $0001, outside the event direct page.
05:8687   8   8   INC $0001         ; This second scratch increment also leaves phase +$01 unchanged.
05:868A   8   8   JSR $86E4         ; Load outward data and advance phase by two. Starting at $02 therefore yields $04, which loads again next time unless the threshold was crossed.
05:868D   8   8   JSR $86EE         ; Move once immediately. Offset $06 enters directly here.
05:8690   8   8   RTS
```

### 05:8691

Idle return and request test.

```asm
; Source    M   X   Instruction       Interpretation
05:8691   8   8   JSR $8703         ; Install return data. Offset $0A skips this call.
05:8694   8   8   JSR $870D         ; Return carry reports whether integer height has reached the reference.
05:8697   8   8   BCC $05:86A9      ; Below the reference, finish without changing phase.
05:8699   8   8   LDA $1F53
05:869C   8   8   BNE $05:86A3      ; Only a pending request starts the pulse sequence.
05:869E   8   8   LDA #$04
05:86A0   8   8   STA $01           ; Return to outward reload at $04.
05:86A2   8   8   RTS
```

### 05:86A3

Admit a pending wave.

```asm
; Source    M   X   Instruction       Interpretation
05:86A3   8   8   LDA #$0C
05:86A5   8   8   STA $01           ; Select pulse setup at offset $0C.
05:86A7   8   8   STZ $39           ; Start at profile zero.
05:86A9   8   8   RTS
```

### 05:86AA

Load repeats, outward speed and first pulse sample.

```asm
; Source    M   X   Instruction       Interpretation
05:86AA   8   8   LDX $39
05:86AC   8   8   LDA $D5C1,X       ; Read one repeat byte per profile from assumed DBR $06.
05:86AF   8   8   STA $3C           ; Store the number of full cycles remaining.
05:86B1   8   8   INC $01           ; Advance twice to $0E before falling through.
05:86B3   8   8   INC $01
05:86B5   8   8   JSR $86E4         ; Offset $0E reloads speed while preserving the current repeat count.
05:86B8   8   8   JSR $86EE         ; Offset $10 enters here for subsequent outward updates.
05:86BB   8   8   RTS
```

### 05:86BC

Return from a pulse.

```asm
; Source    M   X   Instruction       Interpretation
05:86BC   8   8   JSR $8703         ; Offset $12 loads the return velocity.
05:86BF   8   8   JSR $870D         ; Offset $14 steps with the existing velocity.
05:86C2   8   8   BCC $05:86E3      ; Wait for the baseline before consuming a repetition.
05:86C4   8   8   DEC $3C           ; Count a full outward and return cycle.
05:86C6   8   8   BEQ $05:86CD      ; Zero advances the profile.
05:86C8   8   8   LDA #$0E
05:86CA   8   8   STA $01           ; With repetitions left, resume at $0E to avoid resetting the counter.
05:86CC   8   8   RTS
```

### 05:86CD

Advance the pulse profile.

```asm
; Source    M   X   Instruction       Interpretation
05:86CD   8   8   INC $39           ; Increment the profile number.
05:86CF   8   8   LDA $39
05:86D1   8   8   STA $39
05:86D3   8   8   CMP #$05
05:86D5   8   8   BEQ $05:86DC      ; Reaching five completes all pulse profiles.
05:86D7   8   8   LDA #$0C
05:86D9   8   8   STA $01           ; Otherwise start the next repeat group.
05:86DB   8   8   RTS
```

### 05:86DC

Acknowledge the completed wave.

```asm
; Source    M   X   Instruction       Interpretation
05:86DC   8   8   LDA #$02
05:86DE   8   8   STA $01           ; Schedule the idle setup for the next call.
05:86E0   8   8   STZ $1F53         ; Clear the shared request after all seven cycles.
05:86E3   8   8   RTS
```

### 05:86E4

Load the outward half.

```asm
; Source    M   X   Instruction       Interpretation
05:86E4   8   8   LDA $39
05:86E6   8   8   JSR $875A         ; Use the first four bytes of the current record.
05:86E9   8   8   INC $01           ; Advance the direct-page phase by two bytes.
05:86EB   8   8   INC $01
05:86ED   8   8   RTS
```

### 05:86EE

Execute one outward step.

```asm
; Source    M   X   Instruction       Interpretation
05:86EE   8   8   JSR $8788         ; Subtract acceleration and one extra unit, then integrate.
05:86F1   8   8   JSR $8732         ; Publish before checking the threshold.
05:86F4   8   8   REP #$20          ; Compare integer height as an unsigned word.
05:86F6  16   8   LDA $08
05:86F8  16   8   CMP $3A
05:86FA  16   8   SEP #$20
05:86FC   8   8   BCS $05:8702      ; Stay in the current phase at or above the reference.
05:86FE   8   8   INC $01           ; Below the reference advance to the return loader.
05:8700   8   8   INC $01
05:8702   8   8   RTS
```

### 05:8703

Load the return half.

```asm
; Source    M   X   Instruction       Interpretation
05:8703   8   8   LDA $39
05:8705   8   8   JSR $8753         ; Use the second four bytes of the current record.
05:8708   8   8   INC $01           ; Advance by two to the return movement entry.
05:870A   8   8   INC $01
05:870C   8   8   RTS
```

### 05:870D

Execute one return step.

```asm
; Source    M   X   Instruction       Interpretation
05:870D   8   8   JSR $8773         ; Add acceleration and integrate.
05:8710   8   8   JSR $8732         ; Publish the new sample pair.
05:8713   8   8   REP #$20
05:8715  16   8   LDA $08
05:8717  16   8   CMP $3A           ; Set carry for integer height at or above the reference.
05:8719  16   8   SEP #$20          ; Restore byte A without disturbing comparison carry.
05:871B   8   8   RTS
```

### 05:871C

Reset reference, integer height and ring cursor.

```asm
; Source    M   X   Instruction       Interpretation
05:871C   8   8   STZ $1F57         ; Start ring cursor at zero.
05:871F   8   8   LDA #$01
05:8721   8   8   STZ $3A           ; Store reference word $0100.
05:8723   8   8   STA $3B
05:8725   8   8   STZ $08           ; Store the integer height word $0100. The fractional byte +$07 is not reset here.
05:8727   8   8   STA $09
05:8729   8   8   LDA #$01
05:872B   8   8   STA $1F6A         ; Set the shared wave service flag.
05:872E   8   8   INC $1F6C         ; Increment the pending update byte.
05:8731   8   8   RTS
```

### 05:8732

Prepend two identical samples.

```asm
; Source    M   X   Instruction       Interpretation
05:8732   8   8   LDY #$02          ; Two loop iterations per movement call.
05:8734   8   8   LDX $1F57
05:8737   8   8   LDA $08           ; Use the low byte of the integer height.
05:8739   8   8   DEX               ; Predecrement the eight-bit index.
05:873A   8   8   CPX #$FF
05:873C   8   8   BNE $05:8740      ; Only $FF requires a wrap to $7F.
05:873E   8   8   LDX #$7F
05:8740   8   8   STA $6B00,X       ; Write the sample at the new cursor.
05:8743   8   8   DEY
05:8744   8   8   BNE $05:8739      ; Repeat exactly once.
05:8746   8   8   STX $1F57         ; Keep the second write position as the new head.
05:8749   8   8   STA $1F6D         ; Publish the sample value.
05:874C   8   8   STX $1F6E         ; Publish the head index separately.
05:874F   8   8   INC $1F6C         ; Increment the pending service byte once per pair.
05:8752   8   8   RTS
```

### 05:8753

Select return data.

```asm
; Source    M   X   Instruction       Interpretation
05:8753   8   8   ASL A             ; Multiply the profile by eight.
05:8754   8   8   ASL A
05:8755   8   8   ASL A
05:8756   8   8   ORA #$04          ; Set bit 2 for the second half.
05:8758   8   8   BRA $05:875D      ; Share the record reader.
```

### 05:875A

Select outward data and read either four-byte half.

```asm
; Source    M   X   Instruction       Interpretation
05:875A   8   8   ASL A             ; Multiply profile by eight, keeping bit 2 clear.
05:875B   8   8   ASL A
05:875C   8   8   ASL A
05:875D   8   8   TAX               ; The return path joins here with byte offset 8p + 4.
05:875E   8   8   LDA $D591,X       ; Load a little-endian 24-bit velocity in three byte accesses, assuming DBR $06.
05:8761   8   8   STA $33           ; Store the fractional velocity byte.
05:8763   8   8   LDA $D592,X
05:8766   8   8   STA $34           ; Store the low integer velocity byte.
05:8768   8   8   LDA $D593,X
05:876B   8   8   STA $35           ; Store the high integer velocity byte.
05:876D   8   8   LDA $D594,X       ; The fourth byte is the unsigned magnitude of acceleration.
05:8770   8   8   STA $36           ; Keep that magnitude separate from velocity.
05:8772   8   8   RTS
```

### 05:8773

Accelerate the return leg.

```asm
; Source    M   X   Instruction       Interpretation
05:8773   8   8   CLC               ; Begin addition with zero carry.
05:8774   8   8   LDA $33
05:8776   8   8   ADC $36           ; Add the acceleration to the fractional byte.
05:8778   8   8   STA $33
05:877A   8   8   LDA $34
05:877C   8   8   ADC #$00          ; Propagate carry to the middle byte.
05:877E   8   8   STA $34
05:8780   8   8   LDA $35
05:8782   8   8   ADC #$00          ; Propagate carry to the high byte.
05:8784   8   8   STA $35
05:8786   8   8   BRA $05:879B      ; Integrate the updated value.
```

### 05:8788

Accelerate the outward leg.

```asm
; Source    M   X   Instruction       Interpretation
05:8788   8   8   CLC               ; Clear carry supplies an initial borrow for SBC.
05:8789   8   8   LDA $33
05:878B   8   8   SBC $36           ; Velocity decreases by acceleration plus one unit of 1/256 pixel per update.
05:878D   8   8   STA $33
05:878F   8   8   LDA $34
05:8791   8   8   SBC #$00          ; Continue the subtraction through the middle byte.
05:8793   8   8   STA $34
05:8795   8   8   LDA $35
05:8797   8   8   SBC #$00          ; Propagate any remaining borrow to the high byte.
05:8799   8   8   STA $35
```

### 05:879B

Integrate the updated 24-bit velocity.

```asm
; Source    M   X   Instruction       Interpretation
05:879B   8   8   CLC               ; Discard the velocity calculation carry.
05:879C   8   8   LDA $07
05:879E   8   8   ADC $33
05:87A0   8   8   STA $07           ; Store the new fractional height.
05:87A2   8   8   LDA $08
05:87A4   8   8   ADC $34
05:87A6   8   8   STA $08           ; Store the integer byte used for ring samples.
05:87A8   8   8   LDA $09
05:87AA   8   8   ADC $35
05:87AC   8   8   STA $09           ; Store the upper integer byte used for the threshold check.
05:87AE   8   8   RTS
```

### 05:87AF

Correct only strictly submerged player probes.

```asm
; Source    M   X   Instruction       Interpretation
05:87AF   8   8   LDX $09DD         ; Take the low byte of integer player X.
05:87B2   8   8   CLC
05:87B3   8   8   LDA $09E0
05:87B6   8   8   ADC #$14          ; Compute the player probe as low Y plus 20 modulo 256.
05:87B8   8   8   TAY
05:87B9   8   8   JSR $87CC         ; Compare surface against the probe.
05:87BC   8   8   BCS $05:87CB      ; Carry set covers equality and larger surface coordinates. Leave player Y unchanged.
05:87BE   8   8   LDA $0002         ; LDA preserves the clear carry from the failed comparison.
05:87C1   8   8   SBC #$0F          ; With that incoming borrow, subtract $10 in total.
05:87C3   8   8   STA $09E0         ; Replace only integer Y low, preserving fraction and upper byte.
05:87C6   8   8   LDA #$04
05:87C8   8   8   STA $0A04         ; Write the whole support byte as $04.
05:87CB   8   8   RTS
```

### 05:87CC

Read the circular surface and return unsigned comparison carry.

```asm
; Source    M   X   Instruction       Interpretation
05:87CC   8   8   STY $0000         ; Keep the probe in absolute scratch.
05:87CF   8   8   TXA
05:87D0   8   8   LSR A             ; One sample per two horizontal pixels.
05:87D1   8   8   CLC
05:87D2   8   8   ADC $1F57         ; Add the head after discarding the shifted-out bit.
05:87D5   8   8   AND #$7F          ; Wrap into 128 entries.
05:87D7   8   8   TAX
05:87D8   8   8   CLC
05:87D9   8   8   LDA $6B00,X       ; Read the selected wave sample.
05:87DC   8   8   ADC #$D0          ; Add 208 modulo 256.
05:87DE   8   8   STA $0002         ; Save the resulting surface in absolute scratch.
05:87E1   8   8   SEC               ; Set carry to exclude borrow from the unsigned comparison.
05:87E2   8   8   SBC $0000         ; Carry clear indicates surface strictly less than probe.
05:87E5   8   8   RTS
```

## Sources

- `docs/bosses/review/wheel-gator/Arena.md`
- `docs/bosses/review/wheel-gator/Timing.md`
- `MegaEDXCore/Research/mmx2-wheel-gator.json`
- `XSharp.Bosses.X2/WheelGatorArena.cs`
- `XSharp.Bosses.X2/Controllers/WheelGatorControl.cs`
- `XSharp.Tests/X2WheelGatorControlTests.cs`
- `XSharp.Tests/X2WheelGatorArenaTests.cs`
- `tools/parity/test_x2_gator_wave.py`
- `tools/parity/native_gator_wave.py`
- `tests/XSharp.LevelSmoke/WheelGatorSmoke.cs`

## Open questions

- test_x2_gator_wave.py follows the X2 USA checkpoint-three route recorded in x2-pool-f59a-07. The five switch cases copy the full state at the end of t679. With single L presses on 680 and 684, post-merge $0A12 & $30 on visits 680..685 is 32,0,0,0,32,0. $0A83 ends at 4,3,2,1,4,3, $1F57 at 72,70,68,66,66,64 and player Y at 1465,1465,1465,1464,1464,1464. One player switch service precedes one arena update on every pass. On 684 $08:BED0 writes zero before $05:8657 writes four. Switching to R on 684 has the same effect. Holding L only suppresses the first wave movement. A second press on 683 is too early. A second on 685 works. Omitting the 682 player countdown in the isolated control delays eligibility and removes the second suppression on 684.
- Stage 08 allocates $45 to $0D18 and $3C to $0D58 at t202. The first arena turn on 203 initializes +$08=$0100. The opening movements at 204 and 205 both load profile five, place velocity 45 in +$33..34 and move the cursor from zero to 126 then 124. Position correction first stores Y=1472 on 293. On 349, door release precedes arena and body. The shared cursor is 92 and sample 253 at player X=3867 sets Y=1469. The forced dive requests a wave after the arena call on 540. The service first sees it on 541 and reaches profile zero setup on 604. See x2-actor-3c for admission and HP.
- Profile lookups assume the normal data bank $06 established at $00:803B and retained or restored by intervening code. The Cx4 transfer, rendering, and display latency are outside this review.
- native_gator_wave.py measures WheelGatorArena.OnThink on explicit schedules. With the owner already active and the crossing gate open, the managed control matches all 476 visits through 679 including the complete sample ring. Keeping the owner inactive or the crossing flag set until 349 freezes the managed phase. Each isolated gate gives sample zero and landing Y=1472 at admission. WheelGatorSmoke expects that Y. After the aligned prefix, the 684 shoulder edge instead leaves managed delay zero and advances one step. Landing at X=3867 first differs on 705 with CPU Y=1464 and managed Y=1465. Measured held-input, three-pass and five-pass spacing controls agree. This isolates the gates and their order. A full host scene, skipped gameplay due to lag and hardware display remain open.
