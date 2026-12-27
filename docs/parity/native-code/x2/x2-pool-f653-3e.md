# X2 — Family 1 ID $3E controls half-speed BG3 scrolling

The X2 USA image and stage $04 package agree on the only two placements. Native #27 at (912,1696) and #36 at (1248,1536) both have type 1, ID $3E and parameter 0. The stage pointer at $29:D3D9 leads to $29:E28E, with their records at $29:E35C and $29:E39F. Each new slot tests for another occupied record with the same ID. A surviving slot writes both unsigned camera coordinates divided by two to the BG3 shadows unless bit 7 of $1F3F inhibits writes. Its own position never enters that calculation. The host should preserve slot ordering and the previous shadows while this controller is gated.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM | $1F29 | 1 | Nonzero selects the restricted update. | `80:CF2F`, `80:CF32` |
| Family 1 slot D | +$00 | 1 | Nonzero dispatches normally. Only bit 7 enables restricted dispatch. | `80:D010`, `80:D035`, `80:D039`, `00:DD8B` |
| Family 1 slot D | +$0A | 1 | Family-local selector doubled modulo 256 for the word lookup. | `80:D018`, `80:D03F`, `00:DD75` |
| Family 1 slot D | +$0E | 1 | Bit 7 clears before local dispatch and controls the restricted visibility-only path. | `80:D016`, `80:D03D`, `80:D048` |
| Family 1 slot D | +$01 | 1 | Initialized latch. The scanner reads this as part of its occupancy word. | `01:8AA0`, `01:8AAF`, `08:DEBC` |
| Family 1 slot D | +$0C | 2 | Linked event status address in bank $7E. A zero link suppresses the status clear. | `00:DB4F`, `00:DB51`, `00:DB58`, `00:DD92` |
| WRAM | $1F3F | 1 | Bit 7 suspends both shadow writes. Lower bits cannot suspend this path. | `01:8AB3`, `01:8AB6` |
| WRAM | $1E5D | 2 | Current camera X in pixels. | `01:8AB8`, `01:8ABB` |
| WRAM | $1E60 | 2 | Current camera Y in pixels. | `01:8ABF`, `01:8AC2` |
| WRAM | $002C | 2 | Scratch copy of D used only for self exclusion in the scan. | `08:DED1`, `08:DED4` |
| WRAM | $00BD | 2 | BG3 horizontal scroll shadow, low then high to $2111. | `01:8ABC`, `08:80E6`, `08:80ED` |
| WRAM | $00BF | 2 | BG3 vertical scroll shadow, low then high to $2112. | `01:8AC3`, `08:80F0`, `08:80F7` |
| Family 1 slot D | +$05 | 2 | Marker X from the low 13 bits of packed X. | `00:DD81`, `00:DD86`, `00:DD88` |
| Family 1 slot D | +$08 | 2 | Marker Y from the packed event. | `00:DD69`, `00:DD6F` |
| Family 1 slot D | +$0B | 1 | Unmasked admission parameter. The $3E handler does not read it. | `00:DD7B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6CF` | `0D F8` | `80` | `80:F80D` | `80:D01C` | Ordinary loop. ID $3E indexes $F653 + twice the ID. |
| `80:F6CF` | `0D F8` | `80` | `80:F80D` | `80:D043` | Restricted loop. Same word, conditional dispatch. |
| `80:F80E` | `A0 8A 01` | encoded | `01:8AA0` | `80:F80D` | Long operand of the family 1 bridge. |
| `80:CF35` | `2D D0` | `80` | `80:D02D` | `80:CF34` | Restricted pass in the mirrored code bank. |
| `80:CF3A` | `08 D0` | `80` | `80:D008` | `80:CF39` | Ordinary pass in the mirrored code bank. |
| `01:8AA5` | `B4 DE 08` | encoded | `08:DEB4` | `01:8AA4` | Scan the $1818 pool for other instances. |
| `01:8AAC` | `4B DB 00` | encoded | `00:DB4B` | `01:8AAB` | Duplicate release tail target. |
| `00:DD52` | `70 DA 00` | encoded | `00:DA70` | `00:DD51` | Stage-event allocator dispatcher. |
| `00:DA77` | `97 DA` | `00` | `00:DA97` | `00:DA72` | Type 1 allocator word. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:CF2F

Select the family 1 pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CF2F   8   8   LDX $1F29         ; Read the byte at $1F29 after the preceding controller passes.
80:CF32   8   8   BEQ $80:CF39      ; Zero selects the ordinary loop at $80:D008.
80:CF34   8   8   JSR $D02D         ; Nonzero selects the restricted loop. Both return with byte widths.
80:CF37   8   8   BRA $80:CF3C
```

### 80:CF39

Ordinary pass call.

```asm
; Source    M   X   Instruction       Interpretation
80:CF39   8   8   JSR $D008         ; The two calls rejoin at $80:CF3C.
```

### 80:D008

Ordinary update for forty $20-byte slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818
80:D00D  16   8   TCD               ; Set D to the record, starting at $1818.
80:D00E  16   8   SEP #$30          ; Normalize M and X before examining each slot.
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip a zero activity byte.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E           ; Clear bit 7 of +$0E before dispatch.
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Double the local ID in A8 and use that byte offset in the program-bank word table at $F653.
```

### 80:D01F

Advance the ordinary scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D01F  16   8   REP #$21          ; The live handler returns M16/X8, retirement M8/X16. REP fixes A and carry for either path.
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020
80:D025  16   8   CMP #$1D18
80:D028  16   8   BCC $80:D00D      ; Loop up to but excluding $1D18. The next slot normalizes both widths.
80:D02A  16   8   SEP #$30          ; Leave M8/X8 on return.
80:D02C   8   8   RTS
```

### 80:D02D

Restricted update for the same pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D02D   8   8   REP #$20
80:D02F  16   8   LDA #$1818
80:D032  16   8   TCD
80:D033  16   8   SEP #$30          ; Use M8/X8 before each test.
80:D035   8   8   LDA $00
80:D037   8   8   BEQ $80:D050      ; Zero bypasses this slot.
80:D039   8   8   BPL $80:D048      ; A nonzero positive byte bypasses dispatch for the visibility test. Only negative activity dispatches.
80:D03B   8   8   LDA #$80
80:D03D   8   8   TRB $0E
80:D03F   8   8   LDA $0A
80:D041   8   8   ASL A
80:D042   8   8   TAX
80:D043   8   8   JSR ($F653,X)     ; Clear bit 7 of +$0E first, then call the same program-bank word.
```

### 80:D046

Restricted dispatch return.

```asm
; Source    M   X   Instruction       Interpretation
80:D046  16   8   BRA $80:D050      ; The live M16/X8 and release M8/X16 paths both skip the visibility check.
```

### 80:D048

Restricted visibility path.

```asm
; Source    M   X   Instruction       Interpretation
80:D048   8   8   LDA $0E
80:D04A   8   8   BPL $80:D050      ; A positive activity byte only reaches $00:D859 when +$0E bit 7 is set.
80:D04C   8   8   JSL $00D859       ; Call the common screen-bounds service without running the local controller.
```

### 80:D050

Advance the restricted scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D050   8   8   REP #$21          ; Force A16 and clear carry regardless of the path.
80:D052  16   8   TDC
80:D053  16   8   ADC #$0020
80:D056  16   8   CMP #$1D18
80:D059  16   8   BCC $80:D032      ; Use the same stride and exclusive limit as the ordinary scan.
80:D05B  16   8   SEP #$30          ; Always restore M8/X8.
80:D05D   8   8   RTS
```

### 80:F80D

Family 1 ID $3E long call.

```asm
; Source    M   X   Instruction       Interpretation
80:F80D   8   8   JSL $018AA0       ; Enter bank $01 with D at the slot and M8/X8. The $80 addresses here mirror bank $00.
```

### 80:F811

Short return to the selected pool loop.

```asm
; Source    M   X   Instruction       Interpretation
80:F811  16   8   RTS               ; RTL arrives with M16/X8 when resident or M8/X16 on release. RTS is independent of widths.
```

### 01:8AA0

Check for another slot on first entry.

```asm
; Source    M   X   Instruction       Interpretation
01:8AA0   8   8   LDX $01           ; Use +$01 as a zero versus initialized latch.
01:8AA2   8   8   BNE $01:8AB1      ; Any nonzero value skips the scan.
01:8AA4   8   8   JSL $08DEB4       ; The scan preserves D and returns with byte registers.
01:8AA8   8   8   TYA               ; Test the low byte of twice the number of other matches. The maximum is 78.
01:8AA9   8   8   BEQ $01:8AAF      ; No other match permits initialization.
01:8AAB   8   8   JML $00DB4B       ; Tail-call release so its RTL goes to the bridge. This slot never writes scroll on the duplicate path.
```

### 01:8AAF

Initialize once and refresh the BG3 shadows.

```asm
; Source    M   X   Instruction       Interpretation
01:8AAF   8   8   INC $01           ; Increment +$01 from zero to one and run immediately.
01:8AB1   8   8   REP #$20          ; Select A16 with X still 8 bits.
01:8AB3  16   8   LDX $1F3F         ; Only the byte at $1F3F is tested.
01:8AB6  16   8   BMI $01:8AC6      ; Bit 7 set skips both stores and retains the initialized state.
01:8AB8  16   8   LDA $1E5D
01:8ABB  16   8   LSR A             ; Logical right shift rounds odd camera X down.
01:8ABC  16   8   STA $00BD         ; Publish the full X word.
01:8ABF  16   8   LDA $1E60
01:8AC2  16   8   LSR A             ; Use the same unsigned division for Y.
01:8AC3  16   8   STA $00BF         ; Publish the full Y word.
01:8AC6  16   8   RTL               ; Return with M16/X8. The caller normalizes widths before the next slot.
```

### 08:DEB4

Count same-ID records other than the caller.

```asm
; Source    M   X   Instruction       Interpretation
08:DEB4   8   8   REP #$30
08:DEB6  16  16   LDY #$0000        ; Start Y at zero as a byte offset for a scratch list of words.
08:DEB9  16  16   LDX #$1818
08:DEBC  16  16   LDA $0000,X
08:DEBF  16  16   BEQ $08:DEDB      ; Skip a zero word at +$00..01. The ordinary dispatcher tests only +$00.
08:DEC1  16  16   SEP #$20
08:DEC3   8  16   LDA $000A,X
08:DEC6   8  16   CMP $0A           ; Compare ID bytes without consulting parameters or position.
08:DEC8   8  16   REP #$20
08:DECA  16  16   BNE $08:DEDB
08:DECC  16  16   TXA
08:DECD  16  16   STA $0000,Y       ; Write the matching slot address before checking for self.
08:DED0  16  16   TDC
08:DED1  16  16   STA $002C         ; Keep the caller's D in scratch $002C for CPX.
08:DED4  16  16   CPX $002C
08:DED7  16  16   BEQ $08:DEDB      ; A self-match does not advance Y. The next match can overwrite this scratch entry.
08:DED9  16  16   INY               ; Two increments account for one other match.
08:DEDA  16  16   INY
08:DEDB  16  16   TXA
08:DEDC  16  16   CLC
08:DEDD  16  16   ADC #$0020
08:DEE0  16  16   TAX
08:DEE1  16  16   CMP #$1D18
08:DEE4  16  16   BCC $08:DEBC      ; Scan all forty slots in ascending address order.
08:DEE6  16  16   SEP #$30          ; Restore M8/X8 before the long return.
08:DEE8   8   8   RTL
```

### 00:DB4B

Retire this duplicate and unlink the admission flag.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10          ; Widen X to read the status pointer.
00:DB4F   8  16   LDX $0C
00:DB51   8  16   BEQ $00:DB5C      ; A null pointer skips the bank change.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Temporarily select DBR $7E.
00:DB58   8  16   STZ $0000,X       ; Clear one status byte at the linked address and restore DBR.
00:DB5B   8  16   PLB
00:DB5C   8  16   REP #$20
00:DB5E  16  16   STZ $00           ; Clear words at +$00, +$02 and +$0E.
00:DB60  16  16   STZ $02
00:DB62  16  16   STZ $0E
00:DB64  16  16   SEP #$20
00:DB66   8  16   RTL               ; Return through the original bridge with M8/X16.
```

### 00:DD34

Select the stage-admission pool by event type.

```asm
; Source    M   X   Instruction       Interpretation
00:DD34  16  16   LDA ($14)
00:DD36  16  16   AND #$00FF
00:DD39  16  16   BNE $00:DD98      ; A nonzero status byte skips this record.
00:DD3B  16  16   INY
00:DD3C  16  16   INY
00:DD3D  16  16   LDA ($14),Y
00:DD3F  16  16   STA $18           ; Save the packed record pointer at scratch $18.
00:DD41  16  16   PHB
00:DD42  16  16   SEP #$20
00:DD44   8  16   LDA #$29
00:DD46   8  16   PHA
00:DD47   8  16   PLB               ; Switch DBR to $29 for the event stream.
00:DD48   8  16   REP #$20
00:DD4A  16  16   LDA ($18)
00:DD4C  16  16   AND #$000F        ; The low nibble selects the family. Doubling type 1 gives byte offset 2.
00:DD4F  16  16   ASL A
00:DD50  16  16   TAX
00:DD51  16  16   JSL $00DA70       ; Call the allocator dispatch with M16/X16.
```

### 00:DA70

Dispatch an admission request.

```asm
; Source    M   X   Instruction       Interpretation
00:DA70  16  16   REP #$30
00:DA72  16  16   JMP ($DA75,X)     ; Use a PB $00 word at $DA75 + X. Type 1 reads $DA77.
```

### 00:DA97

Find a free family 1 slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97  16  16   REP #$30
00:DA99  16  16   LDX #$1818
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; A zero word at slot start is free.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Try subsequent $20-byte slots up to $1CF8.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; All forty occupied returns A = 1, Z clear, X = $1D18.
00:DAB0   8  16   RTL
```

### 00:DAFF

Report allocation success.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and M while retaining X16 and the free slot address.
00:DB01   8  16   RTL
```

### 00:DD55

Install a stage record in the selected slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DD55   8  16   BNE $00:DD95      ; On failure skip every status and slot store. The join at $00:DD95 restores M16.
00:DD57   8  16   SEP #$20
00:DD59   8  16   PHB
00:DD5A   8  16   LDA #$7E
00:DD5C   8  16   PHA
00:DD5D   8  16   PLB
00:DD5E   8  16   LDA #$01
00:DD60   8  16   STA ($14)         ; Write 1 to the linked status in bank $7E and restore DBR $29.
00:DD62   8  16   PLB
00:DD63   8  16   LDY #$0001
00:DD66   8  16   LDA ($18),Y
00:DD68   8  16   INY
00:DD69   8  16   STA $0008,X       ; Copy the two Y bytes first.
00:DD6C   8  16   LDA ($18),Y
00:DD6E   8  16   INY
00:DD6F   8  16   STA $0009,X
00:DD72   8  16   LDA ($18),Y
00:DD74   8  16   INY
00:DD75   8  16   STA $000A,X       ; Assign ID $3E for the two stage $04 records.
00:DD78   8  16   LDA ($18),Y
00:DD7A   8  16   INY
00:DD7B   8  16   STA $000B,X       ; Copy the parameter unmasked. Both records use zero.
00:DD7E   8  16   LDA ($18),Y
00:DD80   8  16   INY
00:DD81   8  16   STA $0005,X
00:DD84   8  16   LDA ($18),Y
00:DD86   8  16   AND #$1F          ; Mask off the top three bits of packed X high. Raw words $0390 and $84E0 give X = 912 and 1248.
00:DD88   8  16   STA $0006,X
00:DD8B   8  16   INC $0000,X       ; Increment the activity byte from zero.
00:DD8E   8  16   REP #$20
00:DD90  16  16   LDA $14
00:DD92  16  16   STA $000C,X       ; Preserve the bank $7E status pointer for release.
00:DD95  16  16   REP #$20
00:DD97  16  16   PLB
```

### 08:80E6

Consumption of BG3 shadows in the D = 0 transfer path.

Executed from `7E:20E6` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:80E6  7E:20E6   8  16   LDA $BD           ; The service sets D to zero at $08:800A. Read the two horizontal bytes from $BD and $BE.
08:80E8  7E:20E8   8  16   STA $2111
08:80EB  7E:20EB   8  16   LDA $BE
08:80ED  7E:20ED   8  16   STA $2111         ; The second write to $2111 completes the horizontal pair.
08:80F0  7E:20F0   8  16   LDA $BF           ; Read vertical low and high bytes at $BF and $C0.
08:80F2  7E:20F2   8  16   STA $2112
08:80F5  7E:20F5   8  16   LDA $C0
08:80F7  7E:20F7   8  16   STA $2112         ; The second write to $2112 completes the vertical pair.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/levels/native-spatial-triggers.md`
- `XSharp.LevelSandbox/Assets/Levels/X2/04.xlevel`

## Resident slot during the stage 04 climb

All 3,488 low-WRAM states in the [Stag Final Climb receipt](../../stag-final-climb-source.json)
have the initialized owner at $1838. Its event link $FA89 selects record
27 at (912,1696). Both $1F29 and $1F3F are zero throughout these samples.
Both shadow words equal the corresponding unsigned camera word shifted
right once. These observations cover one route and the saved states at
its display boundaries.

The [scenery import](../../../../XSharp/Engine/Demos/X2Bg3ScrollImport.cs)
matches the event link, family, selector, parameter and integer coordinates
in the active stage package. It reserves only the exact owned address
and keeps the stale position bytes. Rendering remains separate. Omitting
the owner lets a wall flash take $1838 in place of $1898. With the
reservation restored, $1898 supplies the retained Y fraction 128 and
a simultaneous second puff at $18B8 supplies 16. The
[allocation tests](../../../../XSharp.Tests/X2Bg3ScrollImportTests.cs)
exercise both placements, duplicate headers, disabled controllers and
occupied addresses. The optional capture test checks 78 active dust
observations before the first repeated logic counter.

### Ordinary scan work

Under the [small-pool clock](../../../../XSharp.Gameplay.X2/X2SpritePreparationClock.SmallObjects.cs)
convention, the initialized path takes 354 intrinsic master clocks from
$01:8AA0 through RTL. The unaligned direct-page LDX costs 30, the taken
branch 22, REP 22, absolute LDX 32 and untaken BMI 16. Each axis then
costs 40 + 14 + 40 and RTL costs 44. Taking BMI instead costs 22 and
skips both axes, giving 172 for that path.

Compared with an empty ordinary slot, the earlier BEQ saves six clocks,
the dispatch costs 180 and JSL and RTS add 62 and 42. The net additional
work is 632 clocks with writes or 450 when inhibited. The calculation
excludes refresh, DMA and interrupts. It applies only to an initialized
owner on the ordinary path. The owner persists during both normal and
held displays. Its presence alone cannot predict a missed admission.

## Open questions

- Other routes, the order of first admission, writes within a display and visible output remain unverified.
- The live handler contains no direct lifetime check after initialization. The complete set of external releases and gate owners remains untraced.
