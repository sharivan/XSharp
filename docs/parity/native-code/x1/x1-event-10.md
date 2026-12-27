# X1 — Spark Mandrill BG3 vertical scroll clamp

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The only type 2 ID $10 placements in the thirteen X1 package streams are Spark Mandrill stage 06 rows 56 (4541, 1034, flags $04) and 58 (4631, 1002, flags $00), both subtype $00 and match zero. The handler never reads those coordinates or the subtype. It computes the 16-bit difference camera Y minus the word starting at $1F2D minus 176, clamps its signed result to 0..256 pixels and writes $00BE for BG3 vertical scroll. Only the low byte at $1F2D is initialized here. The unconditional branch at $82:FCE4 bypasses a candidate table animation, including its timer decrement, on every normal visit. There is also a separate producer in the $1928 pool. Selector $19 can allocate a positive-activity event $10, run it immediately, and retire the producer. The later ordinary type 2 pass can update this new slot again in the same scheduler path. A negative-only pass skips it. The controlled stage 06 scan admits both direct markers. In the ordinary event pass they coexist and write the same BG3 scroll. For the separate stage 01 setup and its layer controls see native_x1_stage_composition and test_x1_stage_admission.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 record D=$1D08+$10*i, 0<=i<16 | +$00 | 1 | Activity. The ordinary pass accepts any nonzero value. The restricted pass requires bit seven. The separate producer creates value $01. | `80:D3B9`, `80:D3DA`, `82:F0BC` |
| Type 2 record D=$1D08+$10*i, 0<=i<16 | +$01 | 1 | First-visit state. Must be zero alongside the activity byte for allocation. Incremented once on entry. | `82:830C`, `82:FCA9`, `82:FCAD` |
| Type 2 record D=$1D08+$10*i, 0<=i<16 | +$04 | 2 | Current vertical scroll result in pixels. The first store is transient and the final value is in the inclusive range 0..256. | `82:FCCB`, `82:FCD7`, `82:FCDB`, `82:FCDD` |
| Type 2 record D=$1D08+$10*i, 0<=i<16 | +$06 | 1 | Adjustment pair byte offset. Initialized to zero. Only the bypassed path advances this by two. | `82:FCAF`, `82:FCEA`, `82:FD00` |
| Type 2 record D=$1D08+$10*i, 0<=i<16 | +$07 | 1 | Delay initialized to $30. Its decrement and reload belong to the bypassed path. | `82:FCBC`, `82:FCE6`, `82:FCFE` |
| Type 2 record D=$1D08+$10*i, 0<=i<16 | +$0A | 1 | Dispatch selector $10, doubled to index the type 2 directory. | `82:F0C1`, `80:D3BD`, `80:D3DE` |
| Producer record D=$1928+$20*i, 0<=i<31 | +$0A | 1 | The preceding pool dispatches selector $19. The producer replaces its selector with $10 as the duplicate-search key before retiring. | `80:D36B`, `82:F03D`, `84:A217` |
| Low WRAM | $1F7A | 1 | Zero selects the separate $11 route. Any nonzero value selects the $10 duplicate check. | `82:F033`, `82:F036` |
| Low WRAM | $1F18 | 1 | Zero chooses ordinary type 2 dispatch. Nonzero restricts execution to negative activity bytes. | `80:D2A0`, `80:D2A3` |
| Low WRAM | $1E50 | 2 | Vertical camera origin, read as an integer pixel word. | `82:FCC0` |
| Low WRAM | $1F2D | 1 | Shared adjustment byte. A new record sets it to zero from the first pair. The actual subtraction reads this and the next byte together. | `82:FCB6`, `82:FCC4`, `82:FCF8` |
| Low WRAM | $1F2E | 2 | Optional camera reference. Its first byte overlaps the high byte of the adjustment word read at $82:FCC4. The camera helper clears this reference after use. | `80:D55F`, `80:D57F`, `82:FCC4` |
| Low WRAM | $00BE | 2 | BG3 vertical scroll shadow, written as a word and later transferred low byte first when the display-transfer path runs. | `82:FCDF`, `80:8258`, `80:825D` |
| PPU register | $2112 | 1 | BG3VOFS, written twice through the same byte port. | `80:825A`, `80:825F` |
| Data bank $86 | $E47F | 2 | First adjustment and delay pair, $00 then $30. The adjacent skipped code indexes 30 such pairs with byte stride two and a sign marker at $E4BB. Only the initial pair is read by the active path. | `82:FCB3`, `82:FCB9`, `82:FCEE`, `82:FCFB` |
| Scratch WRAM | $0000,Y | 2 | Matching record addresses written at even byte offsets from $00 through at most $1E, with Y advancing twice per non-self match. | `84:A21E`, `84:A228`, `84:A22A`, `84:A22B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D28E` | `5D D5` | `80` | `80:D55D` | `80:D28D` | Conditional camera helper that can clear the neighboring high byte. |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Restricted $1928 pool dispatch. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Ordinary $1928 pool dispatch. |
| `80:D2A6` | `D2 D3` | `80` | `80:D3D2` | `80:D2A5` | Restricted type 2 pass. |
| `80:D2AB` | `B1 D3` | `80` | `80:D3B1` | `80:D2AA` | Ordinary type 2 pass. |
| `80:F401` | `CC F4` | `80` | `80:F4CC` | `80:D36F` | Selector $19 contributes $32 bytes to the $F3CF word table in program bank $80. The alternate loop also uses this entry at $80:D396. |
| `80:F4CD` | `33 F0 82` | encoded | `82:F033` | `80:F4CC` | Producer veneer in the preceding record pool. |
| `82:F040` | `05 A2 84` | encoded | `84:A205` | `82:F03F` | Return matching type 2 address list size in Y. |
| `82:F048` | `98 83 82` | encoded | `82:8398` | `82:F047` | Tail release of the producer on a duplicate. |
| `82:F0B7` | `07 83 82` | encoded | `82:8307` | `82:F0B6` | Find a free type 2 state word and return Z set with X16 on success. |
| `82:F0CA` | `A9 FC 82` | encoded | `82:FCA9` | `82:F0C9` | Long call with D temporarily pointing to the new record. This bypasses the directory for initialization. |
| `82:F0CF` | `98 83 82` | encoded | `82:8398` | `82:F0CE` | Release the producer after attempting creation, including the full-pool case. |
| `80:F5D0` | `46 F6` | `80` | `80:F646` | `80:D3C1` | Selector $10 contributes offset $20 in the 35-word program-bank directory beginning at $F5B0. The restricted call at $80:D3E2 uses the same table. No local ID bounds check. |
| `80:F647` | `A9 FC 82` | encoded | `82:FCA9` | `80:F646` | Long operand of the type 2 selector $10 veneer. Its RTS resumes the loop after the handler returns. |
| `80:8405` | `E3 81` | `80` | `80:81E3` | `80:8404` | Interrupt transfer path that writes the scroll shadow when enabled. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:E47F` | `03647F` | `82:FCB3` | 1 | 1 | 1 | 1 | Initial adjustment, X zero in normal activation. |
| `86:E480` | `036480` | `82:FCB9` | 1 | 1 | 1 | 1 | Fixed read with reviewed DBR `$86`. Initial delay 48. The adjacent table animation is bypassed in the normal path. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D285

Schedule camera work and the preceding actor pool before the type 2 pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D285   8   8   LDX $1F19
80:D288   8   8   BNE $80:D293      ; A nonzero selector skips the camera helper at $D28D.
80:D28A   8   8   JSR $DDF1
80:D28D   8   8   JSR $D55D         ; This helper consumes the independent word at $1F2E, adjacent to the scroll adjustment byte.
80:D290   8   8   JSR $DEF1
80:D293   8   8   LDX $1F17
80:D296   8   8   BEQ $80:D29D      ; Selector zero chooses the ordinary $1928 pool.
80:D298   8   8   JSR $D380         ; The alternate pass dispatches only negative activity bytes.
80:D29B   8   8   BRA $80:D2A0      ; Both pool paths continue at $D2A0.
```

### 80:D29D

Select the type 2 pass after the ordinary $1928 pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; A producer can initialize the new type 2 record here.
80:D2A0   8   8   LDX $1F18
80:D2A3   8   8   BEQ $80:D2AA      ; With $1F18 zero, dispatch every nonzero activity byte.
80:D2A5   8   8   JSR $D3D2         ; Otherwise dispatch only records whose activity has bit seven set.
80:D2A8   8   8   BRA $80:D2AD      ; Do not run both passes.
```

### 80:D2AA

Call the ordinary type 2 scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:D2AA   8   8   JSR $D3B1         ; A dynamic slot with activity $01 qualifies here.
```

### 80:D55D

Establish a conditional source of the high byte used in the adjustment subtraction.

```asm
; Source    M   X   Instruction       Interpretation
80:D55D   8   8   REP #$31          ; Select 16-bit A and indexes and clear carry.
80:D55F  16  16   LDX $1F2E         ; X receives the word reference at $1F2E. Its low byte is also the upper byte of a word load at $1F2D.
80:D562  16  16   BEQ $80:D582      ; An already-zero reference needs no update.
80:D564  16  16   LDA $0012,X
80:D567  16  16   ADC $1E4D
80:D56A  16  16   SEC
80:D56B  16  16   SBC $0005,X
80:D56E  16  16   STA $1E8D         ; Store the horizontal result after subtracting referenced X.
80:D571  16  16   LDA $0014,X
80:D574  16  16   CLC
80:D575  16  16   ADC $1E50
80:D578  16  16   SEC
80:D579  16  16   SBC $0008,X
80:D57C  16  16   STA $1E90         ; Store the corresponding vertical result.
80:D57F  16  16   STZ $1F2E         ; Clear the reference including $1F2E, before the later type 2 pass when this helper runs.
80:D582  16  16   SEP #$30          ; Resume byte mode.
80:D584   8   8   RTS
```

### 80:D35B

Walk the preceding pool of 31 records with stride $20.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; The producer's slot base lies in $1928..$1CE8.
80:D360  16   8   TCD
80:D361  16   8   SEP #$30          ; Select M8/X8 before the activity test.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; A zero activity byte skips this record.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear the display flag before the handler.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double the selector to form a program-bank word index.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Selector $19 indexes $80:F401 and reaches the producer veneer.
80:D372   8   8   REP #$21          ; Reconstruct the next slot address with carry clear.
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Stop before the first $1D08 event record.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Alternate producer pass using the same dispatch directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD
80:D386  16   8   SEP #$30          ; Narrow A and the indexes after installing D.
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Skip inactive records.
80:D38C   8   8   BPL $80:D39B      ; Nonnegative active records take the display-only path.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Negative records still reach the same selector table.
80:D399   8   8   BRA $80:D3A3      ; Skip the display-only path after the actor returns.
```

### 80:D39B

Finish the alternate producer loop.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Only a set display bit requests the alternate display call.
80:D39F   8   8   JSL $8280B4       ; This path does not invoke the producer.
80:D3A3   8   8   REP #$21          ; Add the record stride with a 16-bit accumulator.
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Repeat below $1D08.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F4CC

Second-stage entry for selector $19 of the preceding pool.

```asm
; Source    M   X   Instruction       Interpretation
80:F4CC   8   8   JSL $82F033       ; Call the separate producer in bank $82 with D still pointing at the $20-byte record.
80:F4D0   8   8   RTS               ; Return to the preceding pool loop.
```

### 82:F033

Separate the producer's two target IDs.

```asm
; Source    M   X   Instruction       Interpretation
82:F033   8   8   LDA $1F7A
82:F036   8   8   BNE $82:F03B      ; A nonzero $1F7A chooses the $10 route.
82:F038   8   8   JMP $F0D2         ; The zero branch instead starts with selector $11 at $F0D2, outside this review.
```

### 82:F03B

Use the producer's type byte as a key for duplicate suppression.

```asm
; Source    M   X   Instruction       Interpretation
82:F03B   8   8   LDA #$10
82:F03D   8   8   STA $0A           ; Temporarily write the desired event ID to this producer's own +$0A.
82:F03F   8   8   JSL $84A205       ; Scan the separate type 2 pool for matching active words.
82:F043   8   8   CPY #$00
82:F045   8   8   BEQ $82:F04B      ; Y zero permits setup and allocation.
82:F047   8   8   JML $828398       ; If a matching record exists, remove this producer immediately.
```

### 84:A205

Count matching event records as a byte length of a scratch list.

```asm
; Source    M   X   Instruction       Interpretation
84:A205   8   8   REP #$30          ; M16 and X16 allow a word vacancy check and absolute record addresses.
84:A207  16  16   LDY #$0000        ; Y starts at byte offset zero.
84:A20A  16  16   LDX #$1D08
84:A20D  16  16   LDA $0000,X
84:A210  16  16   BEQ $84:A22C      ; Ignore records whose first word is zero.
84:A212  16  16   SEP #$20          ; Compare selectors as individual bytes.
84:A214   8  16   LDA $000A,X
84:A217   8  16   CMP $0A           ; Compare the candidate ID to the producer's direct-page key.
84:A219   8  16   REP #$20          ; Widen A while preserving comparison Z.
84:A21B  16  16   BNE $84:A22C      ; Different types do not enter the result list.
84:A21D  16  16   TXA
84:A21E  16  16   STA $0000,Y       ; Save the matching base in scratch WRAM as a little-endian word.
84:A221  16  16   TDC
84:A222  16  16   STA $002C         ; Store the caller's direct page for the self check.
84:A225  16  16   CPX $002C
84:A228  16  16   BEQ $84:A22C      ; Do not advance Y for a self match. The producer itself belongs to a different pool.
84:A22A  16  16   INY
84:A22B  16  16   INY               ; Advance two bytes per match. Sixteen external matches would give Y=$20.
84:A22C  16  16   TXA
84:A22D  16  16   CLC
84:A22E  16  16   ADC #$0010
84:A231  16  16   TAX
84:A232  16  16   CMP #$1E08
84:A235  16  16   BCC $84:A20D      ; Repeat for slot bases below $1E08.
84:A237  16  16   SEP #$30          ; Return in M8/X8. Y remains a byte count.
84:A239   8   8   RTL
```

### 82:F04B

Begin setup only when no matching event was found.

```asm
; Source    M   X   Instruction       Interpretation
82:F04B   8   8   LDA #$04
82:F04D   8   8   STA $00A2         ; Set the global setup byte before searching for space.
82:F050   8   8   PHB               ; Save the incoming data bank.
82:F051   8   8   LDA #$7F
82:F053   8   8   PHA
82:F054   8   8   PLB               ; Use bank $7F for the following word-fill loop.
82:F055   8   8   REP #$30          ; Widen A and X for the descending word offsets.
82:F057  16  16   LDA #$2002
82:F05A  16  16   LDX #$0880
82:F05D  16  16   DEX
82:F05E  16  16   DEX
82:F05F  16  16   BMI $82:F066      ; Leave the loop once the decremented X becomes negative.
82:F061  16  16   STA $D000,X       ; Fill the working buffer by descending word offset.
82:F064  16  16   BRA $82:F05D      ; Repeat until the word at offset zero has been written.
```

### 82:F066

Finish the setup writes before attempting allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:F066  16  16   SEP #$30          ; The BMI at $82:F05F arrives with M16/X16 from REP #$30 at $82:F055. This SEP restores M8/X8.
82:F068   8   8   PLB               ; Restore the original data bank before accessing low WRAM.
82:F069   8   8   LDX $00A3         ; Read the current queue offset.
82:F06C   8   8   LDA #$80
82:F06E   8   8   STA $0500,X
82:F071   8   8   REP #$20          ; Switch only A to 16 bits for the following three words.
82:F073  16   8   LDA #$0BC0
82:F076  16   8   STA $0501,X
82:F079  16   8   LDA #$0880
82:F07C  16   8   STA $0503,X
82:F07F  16   8   LDA #$D000
82:F082  16   8   STA $0505,X       ; Store the final address word of the eight-byte descriptor.
82:F085  16   8   SEP #$20
82:F087   8   8   LDA #$7F
82:F089   8   8   STA $0507,X       ; Store its bank byte.
82:F08C   8   8   TXA
82:F08D   8   8   CLC
82:F08E   8   8   ADC #$08
82:F090   8   8   STA $00A3         ; Advance the queue offset by eight bytes.
82:F093   8   8   LDA #$17
82:F095   8   8   STA $00C0         ; Write the first of the paired screen settings.
82:F098   8   8   LDA #$13
82:F09A   8   8   STA $00C1
82:F09D   8   8   LDA #$02
82:F09F   8   8   STA $00C9
82:F0A2   8   8   LDA #$7F
82:F0A4   8   8   STA $00CA         ; Set the second color control byte.
82:F0A7   8   8   LDA #$55
82:F0A9   8   8   STA $0303
82:F0AC   8   8   LDA #$65
82:F0AE   8   8   STA $0302
82:F0B1   8   8   LDA #$01
82:F0B3   8   8   TSB $00A1         ; Set bit zero before the allocation attempt. A full pool will not undo these writes.
82:F0B6   8   8   JSL $828307       ; The allocator returns M8/X16 with its result in Z.
```

### 82:8307

Find a free $10-byte type 2 record.

```asm
; Source    M   X   Instruction       Interpretation
82:8307   8   8   REP #$30          ; Widen accumulator and index registers.
82:8309  16  16   LDX #$1D08        ; Start at the first record.
82:830C  16  16   LDA $0000,X
82:830F  16  16   BEQ $82:833B      ; Only a zero word at +$00 qualifies, so the activity and state bytes must both be clear.
82:8311  16  16   TXA
82:8312  16  16   CLC
82:8313  16  16   ADC #$0010        ; Advance by $10 bytes.
82:8316  16  16   TAX
82:8317  16  16   CPX #$1E08
82:831A  16  16   BCC $82:830C      ; Try every base through $1DF8 inclusively.
82:831C  16  16   SEP #$20          ; A full pool returns M8/X16.
82:831E   8  16   LDA #$01          ; A=1 clears Z on failure.
82:8320   8  16   RTL
```

### 82:833B

Return the free record address in X.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z while leaving X16 so the producer can address the record.
82:833D   8  16   RTL
```

### 82:F0BA

Allocate as an ordinary positive activity and install the new direct page.

```asm
; Source    M   X   Instruction       Interpretation
82:F0BA   8  16   BNE $82:F0CE      ; Z clear skips all writes and immediate initialization. The producer still retires.
82:F0BC   8  16   INC $0000,X       ; INC in M8 changes the free activity byte from zero to one.
82:F0BF   8  16   LDA #$10
82:F0C1   8  16   STA $000A,X       ; Set the new record's ID to $10. No position or subtype is copied on this path.
82:F0C4   8  16   PHD               ; Preserve the producer's D.
82:F0C5   8  16   PHX               ; Push the allocated event address as a word.
82:F0C6   8  16   PLD               ; Install the allocated record as D.
82:F0C7   8  16   SEP #$10          ; Restore X8 before entering the handler.
```

### 82:F0C9

Initialize the event immediately and retire its producer.

```asm
; Source    M   X   Instruction       Interpretation
82:F0C9   8   8   JSL $82FCA9       ; Direct call to the same body used by the regular type 2 veneer.
82:F0CD   8   8   PLD               ; Return to the producer's direct page. The event remains allocated.
82:F0CE   8   8   JML $828398       ; On success the fallthrough arrives M8/X8 after $82:F0C7 and the event call. On exhaustion $82:F0BA branches here M8/X16. Both paths tail-jump to producer cleanup, which uses no index operands.
```

### 82:8398

Clear the caller's current record.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20          ; The successful and duplicate routes enter M8/X8. Allocation failure enters M8/X16. REP #$20 widens only A and the cleanup preserves the incoming index width.
82:839A  16   8   STZ $00           ; Clear the activity and first state byte of the producer in one word.
82:839C  16   8   STZ $02           ; Clear its next state word.
82:839E  16   8   STZ $0E           ; Clear its display word. The separate event slot is not cleared.
82:83A0  16   8   SEP #$20          ; Restore M8 independently of X width.
82:83A2   8   8   RTL
```

### 80:D3B1

Dispatch the ordinary type 2 records.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20
80:D3B3  16   8   LDA #$1D08        ; Start at $1D08.
80:D3B6  16   8   TCD               ; Set D to the current $10-byte record.
80:D3B7  16   8   SEP #$30          ; M8/X8 governs the activity, selector and handler entry.
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; Skip only zero activity.
80:D3BD   8   8   LDA $0A
80:D3BF   8   8   ASL A             ; Double the byte ID. For $10 the byte offset is $20.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; Dispatch through the program-bank word at $80:F5D0 for selector $10.
80:D3C4   8   8   REP #$21          ; Widen A and clear carry before advancing from D.
80:D3C6  16   8   TDC
80:D3C7  16   8   ADC #$0010
80:D3CA  16   8   CMP #$1E08
80:D3CD  16   8   BCC $80:D3B6      ; Visit the last record at $1DF8 and stop before $1E08.
80:D3CF  16   8   SEP #$30
80:D3D1   8   8   RTS
```

### 80:D3D2

Run the restricted event pass when $1F18 is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D2   8   8   REP #$20
80:D3D4  16   8   LDA #$1D08
80:D3D7  16   8   TCD               ; Install this record in D.
80:D3D8  16   8   SEP #$30          ; Use byte widths for activity and type.
80:D3DA   8   8   LDA $00
80:D3DC   8   8   BPL $80:D3E5      ; Skip every nonnegative activity value, including the producer's $01.
80:D3DE   8   8   LDA $0A
80:D3E0   8   8   ASL A
80:D3E1   8   8   TAX
80:D3E2   8   8   JSR ($F5B0,X)     ; A negative record uses the same program-bank word directory.
80:D3E5   8   8   REP #$21
80:D3E7  16   8   TDC
80:D3E8  16   8   ADC #$0010
80:D3EB  16   8   CMP #$1E08
80:D3EE  16   8   BCC $80:D3D7      ; Advance through sixteen records with a $10-byte stride.
80:D3F0  16   8   SEP #$30
80:D3F2   8   8   RTS
```

### 80:F646

Event $10 directory veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F646   8   8   JSL $82FCA9       ; Call the handler with M8/X8 and D pointing at this event record.
80:F64A   8   8   RTS               ; Return to the scheduler that indexed the veneer.
```

### 82:FCA9

Initialize the adjustment once and clamp the signed camera-relative result.

```asm
; Source    M   X   Instruction       Interpretation
82:FCA9   8   8   LDA $01           ; Read the entry state from event +$01.
82:FCAB   8   8   BNE $82:FCBE      ; Nonzero state skips all four initializations and proceeds directly to the word calculation.
82:FCAD   8   8   INC $01           ; Mark this record initialized.
82:FCAF   8   8   STZ $06           ; Start the local index at zero.
82:FCB1   8   8   LDX #$00
82:FCB3   8   8   LDA $E47F,X       ; With X=0 and the normal data bank $86, read the first adjustment byte at $86:E47F ($00).
82:FCB6   8   8   STA $1F2D         ; M8 changes only $1F2D. It does not initialize the neighboring byte $1F2E.
82:FCB9   8   8   LDA $E480         ; Read the companion value $30 from $86:E480.
82:FCBC   8   8   STA $07           ; Seed the local delay once. The normal path never decrements it.
82:FCBE   8   8   REP #$20          ; Switch to M16 while keeping 8-bit indexes.
82:FCC0  16   8   LDA $1E50         ; Read the current vertical camera origin in integer pixels.
82:FCC3  16   8   SEC
82:FCC4  16   8   SBC $1F2D         ; Subtract the full little-endian word at $1F2D including $1F2E as its upper byte.
82:FCC7  16   8   SEC               ; Set carry again so no borrow from the first difference enters the constant subtraction.
82:FCC8  16   8   SBC #$00B0        ; Subtract 176 pixels modulo 65536.
82:FCCB  16   8   STA $04           ; Save the raw difference in the local word before clamping.
82:FCCD  16   8   BMI $82:FCDB      ; Bit 15 set selects the negative case. This tests the wrapped result.
82:FCCF  16   8   CMP #$0100
82:FCD2  16   8   BCC $82:FCDD      ; Nonnegative results below $0100 pass through.
82:FCD4  16   8   LDA #$0100
82:FCD7  16   8   STA $04           ; Values from $0100 to $7FFF saturate at $0100.
82:FCD9  16   8   BRA $82:FCDD      ; Skip the lower clamp and publish the retained word.
```

### 82:FCDB

Clamp negative differences to zero.

```asm
; Source    M   X   Instruction       Interpretation
82:FCDB  16   8   STZ $04           ; M16 clears both local result bytes.
```

### 82:FCDD

Publish the BG3 Y shadow and bypass the table advance.

```asm
; Source    M   X   Instruction       Interpretation
82:FCDD  16   8   LDA $04           ; All three clamp paths reload the local word.
82:FCDF  16   8   STA $00BE         ; Store both bytes of the vertical scroll shadow at $00BE..$00BF.
82:FCE2  16   8   SEP #$30          ; Restore byte widths.
82:FCE4   8   8   BRA $82:FD02      ; Unconditional branch to RTL. There is no fallthrough to $FCE6.
```

### 82:FCE6

Adjacent table-advance code bypassed by the reviewed handler.

```asm
; Source    M   X   Instruction       Interpretation
82:FCE6   8   8   DEC $07           ; A hypothetical entry here would decrement the delay. Neither verified entry reaches this instruction.
82:FCE8   8   8   BNE $82:FD02      ; A nonzero delay would return without a change.
82:FCEA   8   8   LDX $06
82:FCEC   8   8   INX
82:FCED   8   8   INX               ; Advance the byte index by two, one adjustment and delay pair.
82:FCEE   8   8   LDA $E47F,X       ; Read the next adjustment. At DBR=$86 there are 30 pairs at $E47F..$E4BA followed by $80 at $E4BB.
82:FCF1   8   8   BPL $82:FCF8      ; A nonnegative adjustment would use the selected pair.
82:FCF3   8   8   LDX #$00          ; An adjustment with bit seven set would restart at offset zero.
82:FCF5   8   8   LDA $E47F,X
82:FCF8   8   8   STA $1F2D         ; Publish only the adjustment byte.
82:FCFB   8   8   LDA $E480,X       ; Read the matching delay at base plus index plus one.
82:FCFE   8   8   STA $07           ; Save the selected delay.
82:FD00   8   8   STX $06           ; Retain the even pair offset.
```

### 82:FD02

Return to either long caller.

```asm
; Source    M   X   Instruction       Interpretation
82:FD02   8   8   RTL               ; The event remains active. This handler performs no local retirement, allocation or position test.
```

### 80:8404

Enter the transfer routine from the interrupt path.

```asm
; Source    M   X   Instruction       Interpretation
80:8404   8   8   JSR $81E3         ; The interrupt setup at $80:8172 installs D=0. This call uses M8/X8.
```

### 80:81E3

Select the index width used through the scroll register writes.

```asm
; Source    M   X   Instruction       Interpretation
80:81E3   8   8   REP #$10          ; REP #$10 selects X16 while keeping an eight-bit accumulator.
```

### 80:8258

Transfer the BG3 Y shadow as two ordered byte writes.

```asm
; Source    M   X   Instruction       Interpretation
80:8258   8  16   LDA $BE           ; With D=0 this reads the low byte stored by the event.
80:825A   8  16   STA $2112         ; Write the low byte to BG3VOFS.
80:825D   8  16   LDA $BF           ; Read $00BF, which is nonzero only at the upper clamp for an untouched result.
80:825F   8  16   STA $2112         ; Write the high byte to the same $2112 register.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x1-power-plant.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/06.xlevel`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `docs/parity/native-code/x1/x1-interrupts.md`
- `tools/parity/test_x1_plant_pages.py`
- `tools/parity/test_x1_stage_admission.py`
- `tools/parity/native_x1_stage_composition.py`

## Open questions

- The stage 06 events/native.json metadata retains indices 56 and 58. The inspected entities/entities.json has no origin matching either. MMXCoreLoader exports separate power plant events $0D, $1F and $21 without a dedicated case here for $10. The two active slots do not themselves install water layer controls or enable a visible overlay. Other BG3 writers and actual rendered impact require a scene trace.
- The scanner runs on a stage 06 directory with camera Y 864. Column 141 at camera X 4256 admits marker 56 ($85:9688) into $1D08. The first ordinary pass initializes it. Column 144 at X 4352 then admits 58 ($85:9698) into $1D18 beside marker 59 in the actor pool. The test runs only the event pass. Both direct IDs remain active over 49 more passes. Each initializes +$06 to zero and +$07 to 48 using $82:FCB3 and $82:FCB9 in byte mode, DBR $86. Neither timer decreases and the display pass writes 0 then 1 to $2112. These are controlled camera samples, without continuous play or assumed lifetime beyond the sample.
- The ordinary handler always branches at $82:FCE4. The raw direct edge scan against all thirteen internal instruction starts finds only $82:FCF1 to $82:FCF8 in bank $82. It checks relative branches, direct JSR and JMP, plus all JSL and JML encodings to these starts in banks $02 and $82. No in-bank literal $FCE6 or $FCE5 was found. Computed targets, indirect calls and synthetic returns remain possible. No independent normal caller was established.
- In a separate artificial entry at $82:FCE6 the original delay of 48 counts down before selecting offset 2. The thirty adjustment pairs cycle in 316 direct calls. The byte at $86:E4BB makes the routine wrap to zero. Only $86:E47F..E480 (file $03647F..036480) from normal dispatch count toward reviewed table coverage. The rest of the isolated walk is a control without proven gameplay activation.
- The camera reference word at $1F2E overlaps the high byte of the adjustment word read by $82:FCC4. With an artificial reference $0E68 and $1F19=1, the resulting $6800 adjustment clamps scroll to zero. With the same reference but a call through $80:D55D, $80:D57F clears the reference before the scroll read and the result clamps to 256. No live simultaneous producer is asserted. See x1-actor-03 for a different location where the reference is used by BG2.
