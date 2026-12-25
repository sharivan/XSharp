# X2 — Intro five-item batches and delayed group activation

X2 USA headerless SHA-1 637079014421563283CDED6AEAA0604597B2E33C, static review. The 13 default X2 streams contain 529 type 2 records and no direct ID $06. Stage 00 ID $07 markers 38 and 45 at (5552,912) and (6352,912) can construct it. ID $06 ignores the copied coordinates and overwrites its inherited parameter. It attempts a batch of five type 0 ID $09 slots at (5552,972) and rolls back a partial batch on failure. Success starts a 300-update countdown. Every active visit tests player X after the allocation attempt or countdown step, including the first successful visit. The allowed interval is [5376,6400). Successful children survive controller retirement. The five selectors stagger initial waits, with selector 2 eligible for a separate type 3 allocation. Dispatch forces byte widths. The allocator returns byte A and word indexes. The successful batch retains word indexes through the range test, while retry and wait paths use byte indexes. Code common to both does not use X or Y. The next slot pass explicitly resets both widths.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 controller DP, $1D18 + $10 times slot | +$00 | 1 | Status byte 1 admits ordinary dispatch and skips the restricted negative-status pass. The retirement word also clears the adjacent mode. | `04:DC42`, `80:D066`, `80:D087`, `00:DB5E` |
| Type 2 controller DP, $1D18 + $10 times slot | +$01 | 1 | Mode is a zero versus nonzero gate. Initialization increments 0 to 1. | `04:DC4F`, `04:DB31`, `04:DB46` |
| Type 2 controller DP, $1D18 + $10 times slot | +$02 | 1 | Even offset into the two local words. Zero allocates and 2 waits. A failed batch leaves this byte at zero. | `04:DB48`, `04:DB4B`, `04:DBC4`, `04:DBF7` |
| Type 2 controller DP, $1D18 + $10 times slot | +$03 | 1 | Group index 0 through 15 wraps after 16 successful waits. All five items receive this index and share one group flag. | `04:DB39`, `04:DB8B`, `04:DBEE`, `04:DBF3` |
| Type 2 controller DP, $1D18 + $10 times slot | +$0A | 1 | Type 2 selector $06 assigned by the opening-stage constructor. The scan doubles it to address the directory. | `04:DC47`, `80:D06A`, `80:D08B` |
| Type 2 controller DP, $1D18 + $10 times slot | +$0B | 1 | Initially inherited from the constructor. Reused for successful allocation count 0 through 5 and the next zero-based item selector. Reset on rollback or wait expiry. | `04:DC4C`, `04:DB37`, `04:DB9D`, `04:DBB4`, `04:DBC9`, `04:DBE2`, `04:DBF5` |
| Type 2 controller DP, $1D18 + $10 times slot | +$0E | 2 | Little-endian countdown $012C. The 300th decrement selects allocation for the following active visit. No new batch is attempted on the expiry visit. | `04:DBBC`, `04:DBC0`, `04:DBE7`, `00:DB62` |
| Data bank absolute scratch | $0000 | 10 | Five temporary little-endian low-WRAM addresses. Index is 2 times the item selector. The same data bank resolves the pointers for reverse rollback. The list is used only within the attempt. | `04:DBAB`, `04:DBD6`, `04:DBD9` |
| Player WRAM | $09DD | 2 | Unsigned integer X in pixels. The active check keeps 5376 through 6399 inclusive, regardless of Y. Initialization skips it. | `04:DBFC`, `04:DBFF`, `04:DC04` |
| Shared WRAM | $1F61 | 1 | Reset on controller initialization. The middle item permits the extra actor request below 3. The extra actor increments the byte when initializing. | `04:DB3B`, `07:F2B6`, `02:B5F4` |
| Long-address WRAM | $7FCD6A | 2 | Two consecutive bytes zeroed independently on initialization. No later test in this handler. | `04:DB3E`, `04:DB42` |
| Long-address WRAM | $7FCD70 | 16 | One byte per group, indexed by +$03 masked to four bits. Reset per allocated member, set to 2 by the additional actor and tested at bit 1 by group members. | `04:DB98`, `02:B5F0`, `07:F35D` |
| Type 0 item, $1518 + $30 times slot | +$00 | 2 | First word must be zero for allocation. The constructor writes status 1 and mode 0. Rollback clears this word only. | `00:DA82`, `04:DB7A`, `04:DB82`, `04:DBD9` |
| Type 0 item, $1518 + $30 times slot | +$05 | 2 | Integer X = 5552 for every initially allocated member. Copied to the optional actor and effect. | `04:DB6D`, `07:F2CC`, `07:F2FF` |
| Type 0 item, $1518 + $30 times slot | +$08 | 2 | Integer Y = 972 for each item. This differs from marker Y = 912. | `04:DB73`, `07:F2D1`, `07:F304` |
| Type 0 item, $1518 + $30 times slot | +$0A | 1 | Type 0 ID $09 selects the item veneer by a doubled byte index. | `04:DB7F`, `00:D001` |
| Type 0 item, $1518 + $30 times slot | +$0B | 1 | Selector 0 through 4. Determines the stagger and whether this member can request a type 3 actor. | `04:DB9F`, `07:F259`, `07:F2B0` |
| Type 0 item, $1518 + $30 times slot | +$26 | 1 | Live delay. Starts at twice the one-based member number, later replaced by its complement to 12, then by a group-dependent value. | `07:F25D`, `07:F270`, `07:F33F`, `07:F34F`, `07:F359`, `07:F367`, `07:F371` |
| Type 0 item, $1518 + $30 times slot | +$2C | 1 | Batch group index, distinct from the selector. Forwarded to the additional actor and used to access the group flags. | `04:DB8D`, `07:F2EE`, `07:F35B` |
| Type 0 item, $1518 + $30 times slot | +$2D | 1 | Saved initial count reused after startup to compute 12 minus that count. | `07:F25F`, `07:F33D` |
| Type 3 ID $13 slot | +$33 | 2 | Low-WRAM address of the owning type 0 item, obtained from the direct-page register. | `07:F2C8`, `07:F2C9` |
| Type 3 ID $13 slot | +$36 | 1 | Group index copied from the middle item. Indexes $7FCD70 when initialization publishes the group signal. | `07:F2F0`, `02:B5EC` |
| Type 1 ID $15 effect | +$1A | 2 | Low-WRAM item address. This link also originates in the direct-page register. | `07:F2FB`, `07:F2FC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F844` | `9C F8` | `80` | `80:F89C` | `80:D06E` | Type 2 directory at $80F838 plus 2 times ID $06. The 35-word inventory is indexed by a doubled byte ID. |
| `80:F89D` | `31 DB 04` | encoded | `04:DB31` | `80:F89C` | Recorded JSL operand in the type 2 ID $06 ROM veneer. |
| `04:DB5A` | `5E DB` | `04` | `04:DB5E` | `04:DB4D` | First of two bank 04 words, substate zero attempts a complete group. |
| `04:DB5C` | `E5 DB` | `04` | `04:DBE5` | `04:DB4D` | Second bank 04 word, substate 2 handles the countdown. The dispatch itself has no bounds check. |
| `04:DB51` | `FA DB` | `04` | `04:DBFA` | `04:DB50` | Local range predicate called after either substate returns. |
| `04:DB57` | `5C DB 00` | encoded | `00:DB5C` | `04:DB56` | JML long operand selecting the local-slot retirement helper in bank 00. |
| `04:DB63` | `7D DA 00` | encoded | `00:DA7D` | `04:DB62` | Type 0 first-free scan. Each successful slot is made busy before the next call. |
| `00:F5AC` | `F9 F5` | `00` | `00:F5F9` | `00:D005` | Bank 00 item table at $F59A plus 2 times ID $09. |
| `00:F5FA` | `2A F2 07` | encoded | `07:F22A` | `00:F5F9` | Long dispatch from type 0 ID $09 to the five group members. |
| `07:F22F` | `37 F2` | `07` | `07:F237` | `07:F22C` | Bank 07 item mode table at $F22F plus offset 0 to initialize. |
| `07:F231` | `70 F2` | `07` | `07:F270` | `07:F22C` | Bank 07 item mode table at $F22F plus offset 2 to count down. |
| `07:F233` | `7E F2` | `07` | `07:F27E` | `07:F22C` | Bank 07 item mode table at $F22F plus offset 4 to dispatch active motion. |
| `07:F2A4` | `B0 F2` | `07` | `07:F2B0` | `07:F280` | First active substate word in bank 07. Test the member number and shared count. |
| `07:F2A6` | `46 F3` | `07` | `07:F346` | `07:F280` | Second active substate word at offset 2. Run the motion and delay checks. |
| `07:F2C0` | `E5 DA 00` | encoded | `00:DAE5` | `07:F2BF` | Request a type 3 record for the middle item. |
| `07:F2F4` | `97 DA 00` | encoded | `00:DA97` | `07:F2F3` | Request a separate type 1 effect after allocating the type 3 actor. |
| `80:FCBE` | `D0 B5 02` | encoded | `02:B5D0` | `80:FCBD` | Long entry for the additional type 3 actor. |
| `02:B5D5` | `DB B5` | `02` | `02:B5DB` | `02:B5D2` | First bank 02 mode word. A fresh actor starts here with mode zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D05E

Ordinary type 2 scan, shown in the bank 80 ROM mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:D05E   8   8   REP #$20
80:D060  16   8   LDA #$1D18        ; First of 16 small records in low WRAM.
80:D063  16   8   TCD               ; Use this slot as direct page for the entire call.
80:D064  16   8   SEP #$30          ; Force byte A and indexes for each visit, including after a previous handler returned with word X.
80:D066   8   8   LDA $00
80:D068   8   8   BEQ $80:D071      ; Skip zero status. The constructor writes positive status 1.
80:D06A   8   8   LDA $0A
80:D06C   8   8   ASL A             ; Double the event ID to obtain a word offset.
80:D06D   8   8   TAX
80:D06E   8   8   JSR ($F838,X)     ; ID $06 reads $F844 in the program bank. The inventory records the bank 80 mirror.
80:D071   8   8   REP #$21          ; Force word A and clear carry before advancing the saved direct page.
80:D073  16   8   TDC
80:D074  16   8   ADC #$0010
80:D077  16   8   CMP #$1E18
80:D07A  16   8   BCC $80:D063      ; Stride $10, end exclusive $1E18.
80:D07C  16   8   SEP #$30          ; Return with byte A and indexes.
80:D07E   8   8   RTS
```

### 80:D07F

Restricted type 2 scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D07F   8   8   REP #$20
80:D081  16   8   LDA #$1D18        ; Start at the same small-slot base.
80:D084  16   8   TCD
80:D085  16   8   SEP #$30          ; Force both widths to bytes before dispatch.
80:D087   8   8   LDA $00
80:D089   8   8   BPL $80:D092      ; Skip all nonnegative statuses. The newly constructed ID $06 has status 1.
80:D08B   8   8   LDA $0A
80:D08D   8   8   ASL A
80:D08E   8   8   TAX
80:D08F   8   8   JSR ($F838,X)     ; Negative-status records use the same local pointer table.
80:D092   8   8   REP #$21          ; Discard any carry left by the handler before stepping.
80:D094  16   8   TDC
80:D095  16   8   ADC #$0010
80:D098  16   8   CMP #$1E18
80:D09B  16   8   BCC $80:D084      ; Continue at the next $10-byte record below $1E18.
80:D09D  16   8   SEP #$30
80:D09F   8   8   RTS
```

### 04:DC40

Successful ID $07 constructor stores that feed this controller.

```asm
; Source    M   X   Instruction       Interpretation
04:DC40   8  16   LDA #$01
04:DC42   8  16   STA $0000,X       ; With X holding the small-slot address returned by $00DACB, mark the new record active.
04:DC45   8  16   LDA #$06
04:DC47   8  16   STA $000A,X       ; Assign type 2 ID $06.
04:DC4A   8  16   LDA $0E
04:DC4C   8  16   STA $000B,X       ; Copy parent +$0E into child +$0B. The first child update clears it.
04:DC4F   8  16   STZ $0001,X       ; Start mode, substate and group number at zero.
04:DC52   8  16   STZ $0002,X
04:DC55   8  16   STZ $0003,X
04:DC58   8  16   REP #$20
04:DC5A  16  16   LDA $05
04:DC5C  16  16   STA $0005,X       ; Copy the marker X into child +$05.
04:DC5F  16  16   LDA $08
04:DC61  16  16   STA $0008,X       ; Copy marker Y too. The batch itself uses fixed coordinates.
04:DC64  16  16   SEP #$20
04:DC66   8  16   LDA #$04
04:DC68   8  16   STA $01           ; Advance the parent mode to 4.
04:DC6A   8  16   SEP #$10          ; Restore byte indexes before returning to the parent scan.
04:DC6C   8   8   RTL
```

### 80:F89C

Assigned type 2 ID $06 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F89C   8   8   JSL $04DB31       ; Long call into bank 04 with the small slot still selected by DP.
80:F8A0   8   8   RTS               ; Return to the local indexed JSR.
```

### 04:DB31

Initialize once, without evaluating the player position.

```asm
; Source    M   X   Instruction       Interpretation
04:DB31   8   8   LDX $01
04:DB33   8   8   BNE $04:DB4B      ; Any nonzero mode enters the active dispatcher.
04:DB35   8   8   LDA #$00
04:DB37   8   8   STA $0B           ; Use the inherited parameter byte as a new batch count, starting at zero.
04:DB39   8   8   STA $03           ; Start with group number 0.
04:DB3B   8   8   STA $1F61         ; Clear the shared byte later tested against 3 by the middle child.
04:DB3E   8   8   STA $7FCD6A       ; Reset the first long-address shared byte.
04:DB42   8   8   STA $7FCD6B       ; Reset the adjacent byte independently.
04:DB46   8   8   INC $01           ; Mode becomes 1. It is a nonzero gate, not a word-table offset.
04:DB48   8   8   STZ $02           ; Select allocation substate 0. Return without attempting a batch or testing X.
04:DB4A   8   8   RTL
```

### 04:DB4B

Active dispatch precedes the horizontal retirement check.

```asm
; Source    M   X   Instruction       Interpretation
04:DB4B   8   8   LDX $02           ; Use +$02 as an even byte offset. X starts in byte mode on entry from the scan.
04:DB4D   8   8   JSR ($DB5A,X)     ; Call one of two bank 04 words. Success can return X16 while failure and countdown return X8.
04:DB50   8   8   JSR $DBFA         ; Always test player X after the selected action. This call and its continuation are independent of index width.
04:DB53   8   8   BCS $04:DB56      ; Carry set retires the controller even after a successful group allocation.
04:DB55   8   8   RTL               ; Carry clear leaves it active.
```

### 04:DB56

Out-of-range tail call.

```asm
; Source    M   X   Instruction       Interpretation
04:DB56   8   8   JML $00DB5C       ; Long jump clears the small controller only. There is no batch rollback on this path.
```

### 04:DB5E

Allocate five type 0 records and retain their addresses until the batch succeeds.

```asm
; Source    M   X   Instruction       Interpretation
04:DB5E   8   8   SEP #$20          ; Force byte A then word indexes for slot addresses.
04:DB60   8   8   REP #$10
04:DB62   8  16   JSL $00DA7D       ; Request a free $30-byte slot. Re-enter here for each subsequent member.
04:DB66   8  16   BNE $04:DBC7      ; A nonzero result rolls back only the members reserved in this attempt.
04:DB68   8  16   REP #$20
04:DB6A  16  16   LDA #$15B0
04:DB6D  16  16   STA $0005,X       ; Write integer X $15B0 = 5552, independent of the parent marker.
04:DB70  16  16   LDA #$03CC
04:DB73  16  16   STA $0008,X       ; Write integer Y $03CC = 972. Fractional bytes are not initialized here.
04:DB76  16  16   SEP #$20
04:DB78   8  16   LDA #$01
04:DB7A   8  16   STA $0000,X       ; Set status 1 so the next allocation cannot choose this slot again.
04:DB7D   8  16   LDA #$09
04:DB7F   8  16   STA $000A,X       ; Assign item ID $09.
04:DB82   8  16   STZ $0001,X       ; Clear the three child state bytes.
04:DB85   8  16   STZ $0002,X
04:DB88   8  16   STZ $0003,X
04:DB8B   8  16   LDA $03
04:DB8D   8  16   STA $002C,X       ; Copy group number 0 through 15 into item +$2C.
04:DB90   8  16   PHX               ; Save the 16-bit allocated address while reusing X for the group index.
04:DB91   8  16   XBA               ; XBA, load zero and XBA again zero-extend the group byte for TAX.
04:DB92   8  16   LDA #$00
04:DB94   8  16   XBA
04:DB95   8  16   TAX
04:DB96   8  16   LDA #$00
04:DB98   8  16   STA $7FCD70,X     ; Clear the same group flag for every successful member. This write is not undone on failure.
04:DB9C   8  16   PLX               ; Recover the allocated slot address.
04:DB9D   8  16   LDA $0B
04:DB9F   8  16   STA $000B,X       ; Assign the old successful count as selector 0 through 4.
04:DBA2   8  16   REP #$20
04:DBA4  16  16   AND #$00FF        ; Zero-extend the selector, then double it for a two-byte pointer list.
04:DBA7  16  16   ASL A
04:DBA8  16  16   TAY
04:DBA9  16  16   TXA               ; Keep the allocated address in A. TYX changes X to the byte offset.
04:DBAA  16  16   TYX
04:DBAB  16  16   STA $0000,X       ; Save the low-WRAM address at absolute $0000 + 2 times selector, outside controller DP.
04:DBAE  16  16   TAX               ; Restore X from A before returning to byte arithmetic.
04:DBAF  16  16   SEP #$20
04:DBB1   8  16   LDA $0B
04:DBB3   8  16   INC A
04:DBB4   8  16   STA $0B           ; Increment the successful count only after recording this pointer.
04:DBB6   8  16   CMP #$05
04:DBB8   8  16   BNE $04:DB62      ; Keep allocating on this same visit until count is exactly 5.
04:DBBA   8  16   LDA #$2C
04:DBBC   8  16   STA $0E           ; Write timer low byte $2C.
04:DBBE   8  16   LDA #$01
04:DBC0   8  16   STA $0F           ; Write high byte $01 for $012C = 300 future countdown visits.
04:DBC2   8  16   LDA #$02
04:DBC4   8  16   STA $02           ; Set substate 2. Count remains 5 until timer expiry.
04:DBC6   8  16   RTS               ; Return A8 with indexes still 16-bit. The range check uses neither index.
```

### 04:DBC7

Rollback after a full item pool.

```asm
; Source    M   X   Instruction       Interpretation
04:DBC7   8  16   REP #$30          ; Use word A and indexes for saved addresses and the two-byte clear.
04:DBC9  16  16   LDA $0B
04:DBCB  16  16   AND #$00FF        ; Read only the low count byte. Failed allocations can have zero through four predecessors.
04:DBCE  16  16   BEQ $04:DBE0      ; Count zero avoids reading any scratch pointer.
04:DBD0  16  16   DEC A
04:DBD1  16  16   ASL A
04:DBD2  16  16   TAX               ; X = 2 times (successful count minus 1).
04:DBD3  16  16   LDA #$0000
04:DBD6  16  16   LDY $0000,X       ; Read a previously allocated address in reverse selector order.
04:DBD9  16  16   STA $0000,Y       ; Clear exactly the first word of that slot. This releases status and mode together.
04:DBDC  16  16   DEX
04:DBDD  16  16   DEX
04:DBDE  16  16   BPL $04:DBD6      ; Step backward by two until the offset underflows from zero to $FFFE.
04:DBE0  16  16   SEP #$30          ; Restore both widths to bytes.
04:DBE2   8   8   STZ $0B           ; Clear the count. Substate and group remain unchanged for a retry if the range test passes.
04:DBE4   8   8   RTS
```

### 04:DBE5

Countdown substate.

```asm
; Source    M   X   Instruction       Interpretation
04:DBE5   8   8   REP #$20
04:DBE7  16   8   DEC $0E           ; Decrement the full little-endian timer once per active wait visit.
04:DBE9  16   8   SEP #$20
04:DBEB   8   8   BEQ $04:DBEE      ; SEP preserved Z. Only the decrement to zero advances the group.
04:DBED   8   8   RTS               ; Return to the player-X test while waiting.
```

### 04:DBEE

Advance group on timer expiry.

```asm
; Source    M   X   Instruction       Interpretation
04:DBEE   8   8   LDA $03
04:DBF0   8   8   INC A
04:DBF1   8   8   AND #$0F          ; Mask the incremented group to four bits, wrapping 15 to 0.
04:DBF3   8   8   STA $03           ; Publish the next group number.
04:DBF5   8   8   STZ $0B           ; Restart the batch count at zero.
04:DBF7   8   8   STZ $02           ; Return to allocation on the next active visit, never on this countdown visit.
04:DBF9   8   8   RTS
```

### 04:DBFA

Unsigned player-X test, shown with byte indexes from wait or retry.

```asm
; Source    M   X   Instruction       Interpretation
04:DBFA   8   8   REP #$20
04:DBFC  16   8   LDA $09DD         ; Read the player integer X word. The X16 success path uses the same instructions.
04:DBFF  16   8   CMP #$1900
04:DC02  16   8   BCS $04:DC09      ; At or beyond $1900 = 6400, retire.
04:DC04  16   8   CMP #$1500
04:DC07  16   8   BCS $04:DC0C      ; At or above $1500 = 5376 and below 6400, keep the controller.
04:DC09  16   8   SEP #$21          ; Both outside paths select byte A and set carry.
04:DC0B   8   8   RTS
```

### 04:DC0C

In-range return.

```asm
; Source    M   X   Instruction       Interpretation
04:DC0C  16   8   SEP #$20
04:DC0E   8   8   REP #$01          ; Clear carry without changing index width.
04:DC10   8   8   RTS
```

### 00:DA7D

First free type 0 slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7D   8  16   REP #$30          ; Use 16-bit A and indexes for the free-word test.
00:DA7F  16  16   LDX #$1518        ; Start at $1518.
00:DA82  16  16   LDA $0000,X
00:DA85  16  16   BEQ $00:DAFF      ; An entire zero word at +$00 is free. A zero status alone is insufficient.
00:DA87  16  16   TXA
00:DA88  16  16   CLC
00:DA89  16  16   ADC #$0030        ; Advance one $30-byte slot.
00:DA8C  16  16   TAX
00:DA8D  16  16   CPX #$1818
00:DA90  16  16   BCC $00:DA82      ; Sixteen slots end immediately before $1818.
00:DA92  16  16   SEP #$20
00:DA94   8  16   LDA #$01          ; Failure returns byte A = 1, Z clear and X16.
00:DA96   8  16   RTL
```

### 00:DAFF

Common successful allocator exit.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP #$22 selects byte A and sets Z explicitly. X remains a 16-bit address.
00:DB01   8  16   RTL
```

### 00:DB5C

Retire the current DP record.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear status and mode as a word.
00:DB60  16   8   STZ $02           ; Clear substate and group number as a word.
00:DB62  16   8   STZ $0E           ; Clear the countdown. No linked record or item address is followed.
00:DB64  16   8   SEP #$20          ; Restore byte A while leaving index width as received.
00:DB66   8   8   RTL
```

### 00:D001

Type 0 item dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:D001   8   8   LDA $0A
00:D003   8   8   ASL A             ; Double the item ID, giving byte offset $12 for ID $09.
00:D004   8   8   TAX
00:D005   8   8   JMP ($F59A,X)     ; Read the local word from $F59A plus this offset. The bank 00 item scan uses byte widths.
```

### 00:F5F9

Type 0 ID $09 veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:F5F9   8   8   JSL $07F22A       ; Enter the child controller with its own $30-byte DP.
00:F5FD   8   8   RTS
```

### 07:F22A

Child mode dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:F22A   8   8   LDX $01           ; The batch initializer cleared this byte to zero.
07:F22C   8   8   JMP ($F22F,X)     ; Use an even byte offset into the bank 07 mode table.
```

### 07:F237

Derive a different startup countdown for every selector.

```asm
; Source    M   X   Instruction       Interpretation
07:F237   8   8   LDA $7F821E
07:F23B   8   8   STA $18           ; Copy the first common attribute.
07:F23D   8   8   LDA $7F831E
07:F241   8   8   STA $11           ; Copy the second common attribute.
07:F243   8   8   LDA #$04
07:F245   8   8   STA $12           ; Initialize +$12 to 4.
07:F247   8   8   LDA #$47
07:F249   8   8   STA $20           ; Write the descriptor low byte.
07:F24B   8   8   LDA #$E6
07:F24D   8   8   STA $21           ; Write descriptor high byte for word $E647.
07:F24F   8   8   LDA #$20
07:F251   8   8   STA $16           ; Select the shared assembly index.
07:F253   8   8   LDA #$00
07:F255   8   8   JSL $08C690       ; Initialize script zero.
07:F259   8   8   LDA $0B           ; Load the ordinal copied from controller +$0B.
07:F25B   8   8   INC A
07:F25C   8   8   ASL A
07:F25D   8   8   STA $26           ; Store 2 times (ordinal + 1), producing 2, 4, 6, 8 and 10.
07:F25F   8   8   STA $2D           ; Retain the same value for the later complementary delay.
07:F261   8   8   STZ $2A           ; Reset the local phase bytes.
07:F263   8   8   STZ $2B
07:F265   8   8   REP #$20
07:F267  16   8   STZ $2E           ; Clear both bytes at +$2E.
07:F269  16   8   SEP #$20
07:F26B   8   8   LDA #$02
07:F26D   8   8   STA $01           ; Select mode 2 for the next update.
07:F26F   8   8   RTL
```

### 07:F270

Stagger each member.

```asm
; Source    M   X   Instruction       Interpretation
07:F270   8   8   DEC $26           ; Decrement only the live count.
07:F272   8   8   BEQ $07:F275      ; Enter mode 4 only on reaching zero.
07:F274   8   8   RTL
```

### 07:F275

Activate the next child mode.

```asm
; Source    M   X   Instruction       Interpretation
07:F275   8   8   LDA #$04
07:F277   8   8   STA $01           ; Select mode 4.
07:F279   8   8   STZ $02           ; Clear both subordinate state bytes for initial dispatch.
07:F27B   8   8   STZ $03
07:F27D   8   8   RTL
```

### 07:F27E

First active child dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:F27E   8   8   LDX $02
07:F280   8   8   JSR ($F2A4,X)     ; New members have offset zero into the local table at $F2A4.
```

### 07:F2B0

Only the center selector can request an additional actor.

```asm
; Source    M   X   Instruction       Interpretation
07:F2B0   8   8   LDA $0B
07:F2B2   8   8   CMP #$02
07:F2B4   8   8   BNE $07:F321      ; Selectors other than 2 branch directly to motion setup.
07:F2B6   8   8   LDA $1F61
07:F2B9   8   8   CMP #$03
07:F2BB   8   8   BCS $07:F321      ; A shared count at least 3 also bypasses the request.
07:F2BD   8   8   REP #$10
07:F2BF   8  16   JSL $00DAE5       ; Request a type 3 slot using word indexes.
07:F2C3   8  16   BEQ $07:F2C6      ; Z set means the slot address is in X.
07:F2C5   8  16   RTS               ; Failure returns before motion setup. The child keeps substate zero for another attempt.
```

### 07:F2C6

Initialize the type 3 actor, then try an effect.

```asm
; Source    M   X   Instruction       Interpretation
07:F2C6   8  16   REP #$30
07:F2C8  16  16   TDC
07:F2C9  16  16   STA $0033,X       ; Store the calling item DP as a word at actor +$33.
07:F2CC  16  16   LDA $05
07:F2CE  16  16   STA $0005,X       ; Copy item integer X.
07:F2D1  16  16   LDA $08
07:F2D3  16  16   STA $0008,X       ; Copy item integer Y.
07:F2D6  16  16   SEP #$20
07:F2D8   8  16   LDA #$01
07:F2DA   8  16   STA $0000,X       ; Activate the new actor.
07:F2DD   8  16   LDA #$13
07:F2DF   8  16   STA $000A,X       ; Set type 3 ID $13.
07:F2E2   8  16   STZ $000B,X       ; Zero the parameter and three state bytes.
07:F2E5   8  16   STZ $0001,X
07:F2E8   8  16   STZ $0002,X
07:F2EB   8  16   STZ $0003,X
07:F2EE   8  16   LDA $2C
07:F2F0   8  16   STA $0036,X       ; Copy the group index into actor +$36.
07:F2F3   8  16   JSL $00DA97       ; Try a type 1 effect only after committing the actor.
07:F2F7   8  16   BNE $07:F321      ; Failure still reaches motion setup. The new actor is retained.
```

### 07:F2F9

Optional effect setup.

```asm
; Source    M   X   Instruction       Interpretation
07:F2F9   8  16   REP #$30
07:F2FB  16  16   TDC
07:F2FC  16  16   STA $001A,X       ; Store the calling item DP at effect +$1A.
07:F2FF  16  16   LDA $05
07:F301  16  16   STA $0005,X       ; Copy integer X.
07:F304  16  16   LDA $08
07:F306  16  16   STA $0008,X       ; Copy integer Y.
07:F309  16  16   SEP #$20
07:F30B   8  16   LDA #$01
07:F30D   8  16   STA $0000,X       ; Mark the effect active.
07:F310   8  16   LDA #$15
07:F312   8  16   STA $000A,X       ; Select type 1 ID $15.
07:F315   8  16   STZ $000B,X       ; Clear the effect parameter and three state bytes.
07:F318   8  16   STZ $0001,X
07:F31B   8  16   STZ $0002,X
07:F31E   8  16   STZ $0003,X
```

### 07:F321

Prepare motion and the complementary delay.

```asm
; Source    M   X   Instruction       Interpretation
07:F321   8   8   REP #$20          ; The bypass paths have X8 and the allocation paths have X16. This common tail only uses A.
07:F323  16   8   LDA #$0410
07:F326  16   8   STA $1A           ; Start horizontal velocity at $0410 in 8.8 units.
07:F328  16   8   STZ $1C           ; Clear upward velocity.
07:F32A  16   8   SEP #$20
07:F32C   8   8   LDA #$28
07:F32E   8   8   STA $1F           ; Set horizontal deceleration to $28.
07:F330   8   8   STZ $1E           ; Set vertical acceleration to zero.
07:F332   8   8   STZ $04           ; Clear the X and Y fractional bytes.
07:F334   8   8   STZ $07
07:F336   8   8   STZ $27           ; Clear two additional local bytes.
07:F338   8   8   STZ $28
07:F33A   8   8   LDA #$0C
07:F33C   8   8   SEC
07:F33D   8   8   SBC $2D           ; Subtract the saved startup count from 12.
07:F33F   8   8   STA $26           ; The new countdown by ordinal is 10, 8, 6, 4 and 2.
07:F341   8   8   LDA #$02
07:F343   8   8   STA $02           ; Select motion substate 2.
07:F345   8   8   RTS
```

### 07:F346

Advance while the horizontal velocity high byte is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
07:F346   8   8   LDA $1B
07:F348   8   8   BEQ $07:F34F      ; When the high byte reaches zero, service the complementary countdown instead.
07:F34A   8   8   JSL $00D919       ; Subtract both acceleration bytes and integrate both coordinates.
07:F34E   8   8   RTS
```

### 07:F34F

Wait after the motion segment.

```asm
; Source    M   X   Instruction       Interpretation
07:F34F   8   8   LDA $26
07:F351   8   8   BEQ $07:F357      ; A count already at zero selects the delay based on group flags.
07:F353   8   8   DEC A
07:F354   8   8   STA $26           ; A decrement to zero still returns this visit.
07:F356   8   8   RTS
```

### 07:F357

Consult the shared group flag.

```asm
; Source    M   X   Instruction       Interpretation
07:F357   8   8   LDA #$1E
07:F359   8   8   STA $26           ; Default the next counter to 30.
07:F35B   8   8   LDX $2C
07:F35D   8   8   LDA $7FCD70,X     ; Read the group byte indexed by the original controller group number.
07:F361   8   8   BIT #$02
07:F363   8   8   BEQ $07:F373      ; If bit 1 is clear, retain 30.
07:F365   8   8   LDA #$5A
07:F367   8   8   STA $26           ; Bit 1 set selects 90 initially.
07:F369   8   8   LDA $2B
07:F36B   8   8   CMP #$08
07:F36D   8   8   BCC $07:F373      ; Keep 90 for +$2B below 8.
07:F36F   8   8   LDA #$3C
07:F371   8   8   STA $26           ; Otherwise reduce the count to 60. Later transitions are outside this excerpt.
```

### 00:DAE5

Secondary type 3 allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8  16   REP #$30
00:DAE7  16  16   LDX #$0D18        ; Fifteen $40-byte slots begin at $0D18.
00:DAEA  16  16   LDA $0000,X
00:DAED  16  16   BEQ $00:DAFF      ; The shared Z-set return requires a zero first word.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8
00:DAF8  16  16   BCC $00:DAEA      ; Stop before $10D8.
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; Return Z clear when all are occupied.
00:DAFE   8  16   RTL
```

### 00:DA97

Optional type 1 allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8  16   REP #$30
00:DA99  16  16   LDX #$1818        ; Forty $20-byte slots begin at $1818.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; A zero first word reaches the same success return.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Stop before the small controller pool at $1D18.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Failure returns Z clear.
00:DAB0   8  16   RTL
```

### 80:FCBD

Type 3 ID $13 veneer recorded in the opening-stage review.

```asm
; Source    M   X   Instruction       Interpretation
80:FCBD   8   8   JSL $02B5D0       ; Long call to the actor that receives the group index at +$36.
80:FCC1   8   8   RTS
```

### 02:B5D0

Additional actor mode dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:B5D0   8   8   LDX $01
02:B5D2   8   8   JMP ($B5D5,X)     ; The cleared mode selects the first local pointer.
```

### 02:B5DB

Publish the group signal when the additional actor initializes.

```asm
; Source    M   X   Instruction       Interpretation
02:B5DB   8   8   JSL $00DA22       ; Call common initialization. It returns byte A and byte indexes on this path.
02:B5DF   8   8   REP #$20
02:B5E1  16   8   LDA #$C393
02:B5E4  16   8   STA $20           ; Install the local descriptor.
02:B5E6  16   8   SEP #$20
02:B5E8   8   8   LDA $11
02:B5EA   8   8   STA $35           ; Copy the attribute to +$35.
02:B5EC   8   8   LDX $36           ; Use the group number forwarded by the center item.
02:B5EE   8   8   LDA #$02
02:B5F0   8   8   STA $7FCD70,X     ; Write value 2 into the group byte cleared by the controller. The items test bit 1.
02:B5F4   8   8   INC $1F61         ; Increment the global byte during actor initialization, later than the item allocation request.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x2-event-review.md`
- `docs/levels/native-spatial-triggers.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/00.xlevel`

## Open questions

- Static ROM control flow and packaged placements do not establish camera admission frames, pool pressure, slot ordering in a live run or the frequency of group activation. No visual identity is inferred.
- The exporter type 2 switch has no X2 ID $07 or $06 case for this path. The coverage matrix lists the two $07 records as open. This does not exclude unrelated standalone actor implementations.
- Child analysis covers stagger, first allocation attempts and the first group-dependent delay. Later actor movement, effect lifetime, decrements of $1F61, and the wider roles of $7FCD6A and $7FCD6B remain outside this trace.
