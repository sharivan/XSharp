# X1 — Bee Blader's two-pass foreground edits

X1 USA 1.0, SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1. No type 2 placement for ID $1B occurs in the 13 audited stage streams. The Intro deck landing requests command one and wreck settlement requests command two through $83:FE75. A free slot receives mode zero, a one-byte command and two integer coordinates. A full pool drops the request. Each eligible dispatch executes the stage command before inspecting phase. A fresh slot therefore runs the script twice, once while changing phase from zero to one and once just before release. The normal pass can run it on the creation update. The alternate pass skips its positive activity byte. The direct deck-break edit uses no such slot. test_x1_bee_capacity enters the stage 00 body from real rows 40 and 48. The normal descent reaches its first $84:9B43 receiver on admitted visit 21 or 29. At one HP a centered ordinary pellet at (2805,333) or (3445,364) starts the wreck. At 32 HP the same shot leaves 31, while a shot 64 pixels left misses. These test the receiver separately from the long fall. The capacity trials instead seed two recorded pre-hit states after the descent. They apply a centered shot and number the hit zero. USA 1.0 CPU phase, step, X, Y, upward speed, HP, recoil and both horizontal limits agree with 108 and 99 distinct USA Rev 1 observations starting at clip 0 frame 2298 and clip 1 frame 580. The samples supply state and comparison targets, never instruction bytes. The ordinary sweeps from $80:D25A with $1F19=1 reach $82:BAF3 at ages 24/22. The stage-object pass has already run. Deck setup occurs at 25/23 and direct road removal at 26/24 writes 98 map bytes. The deck lands at 82/73. Its command one runs in the event pass that same visit and again on the next, writing 84 bytes each time. The wreck bounces at 86/78 with center Y=576 and settles at 107/98. Command two writes 42 bytes on each of two visits starting at settlement. Occupying fifteen of sixteen objects or fifteen of sixteen events preserves those timings. The six cases agree with the controller and signal measurements in native_bee_capacity over 615 post-hit visits. With sixteen busy objects, $82:BB0A fails. No deck removes the old surface. The wreck bounces at 30/28 on Y=352/384 and retires at 50/48. With sixteen busy events, the direct edit succeeds but both $83:FE75 calls fail. Without command one the next floor produces a bounce at 148/140 on Y=896 and retirement at 168/161. All saturation cases are controlled tests.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 slot at $1D08 + 16*n | +$00 | 1 | Activity. Allocation tests the whole first word, then increments this byte to one. The alternate visitor requires bit seven set. | `82:830C`, `83:FE7B`, `80:D3B9`, `80:D3DC`, `82:839A` |
| Type 2 slot at $1D08 + 16*n | +$01 | 1 | Phase. Zero on successful allocation. Tested after the script, incremented on the first dispatch, cleared with activity on the second. | `82:830C`, `83:FE5C`, `83:FE6A`, `83:FE72`, `82:839A` |
| Type 2 slot at $1D08 + 16*n | +$02 | 2 | Word cleared by retirement. No use by this handler was found. | `82:839C` |
| Type 2 slot at $1D08 + 16*n | +$05 | 2 | Integer X translation in pixels. Copied as a word between scratch and this slot. The fractional byte at offset four is unused here. | `83:FE94`, `83:FE4A`, `83:FE4C` |
| Type 2 slot at $1D08 + 16*n | +$08 | 2 | Integer Y translation in pixels. The fractional byte at offset seven is unused here. | `83:FE9A`, `83:FE4F`, `83:FE51` |
| Type 2 slot at $1D08 + 16*n | +$0A | 1 | Event selector $1B. The visitor doubles this to offset $36. The value survives the release routine. | `83:FE80`, `80:D3BD`, `80:D3BF` |
| Type 2 slot at $1D08 + 16*n | +$0B | 1 | Mode bit seven controls whether to clear or retain translations. Both identified producers pass zero. | `83:FE86`, `83:FE44`, `83:FE46` |
| Type 2 slot at $1D08 + 16*n | +$0C | 1 | Command index, one byte only. The creator never sets +$0D, so reading this as a placement pointer would include stale data. | `83:FE8C`, `83:FE56`, `83:FE64` |
| Type 2 slot at $1D08 + 16*n | +$0E | 2 | Final slot word cleared by release. | `82:839E` |
| Low WRAM mirror | $0000 | 1 | Temporary edit mode read by the creator. | `82:BB6C`, `82:E6AB`, `83:FE83` |
| Low WRAM mirror | $0001 | 1 | Temporary edit number. One for the falling deck or two for the wreck. | `82:BB69`, `82:E6A8`, `83:FE89` |
| Low WRAM mirror | $002C | 2 | Integer horizontal displacement. The event preserves its own copy across visits. | `82:BB59`, `82:E698`, `83:FE91`, `83:FE4C`, `84:8003`, `84:8006` |
| Low WRAM mirror | $002E | 2 | Integer vertical displacement. A negative mode makes the interpreter zero this word. | `82:BB62`, `82:E6A1`, `83:FE97`, `83:FE51`, `84:8009`, `84:800C` |
| Low WRAM mirror | $1F18 | 1 | Selects the ordinary or sign-gated type 2 pass. A skipped pass cannot advance this event's phase. | `80:D2A0`, `80:D2A3` |
| Low WRAM mirror | $1F7A | 1 | Stage ID. Zero permits the Intro deck path and selects row offset $0D in the script directory. | `82:BADA`, `84:8025`, `84:8028` |
| Bee Blader direct page | +$02 | 1 | Even wreck step. Four prepares the bounce, six can queue the settled wreck edit. | `82:BA93`, `82:BAF5`, `82:BB36` |
| Bee Blader direct page | +$2B | 1 | Contact bit two gates the settlement request. | `82:BD4C`, `82:BD4E`, `82:BB4F` |
| Deck object direct page | +$2B | 1 | Any nonzero contact byte triggers the deck landing request. | `82:E682`, `82:E684` |
| Deck object direct page | +$0B | 1 | Doubled body subtype used as a byte index into two parallel coordinate-word arrays. | `82:BB1B`, `82:E5FC`, `82:E5FE`, `82:E603` |
| ROM bank $86 | $DA31 | 8 | Two little-endian X words followed by two Y words for the Intro deck. The lookup itself has no bounds test. | `82:E5FE`, `82:E603` |
| ROM bank $84 | $B8A2 | 1 | Stage-zero directory displacement $0D. Starting at $84:B8AF, commands zero through two each use a little-endian pointer with stride two. | `84:8028`, `84:802C`, `84:8031` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5E6` | `7D F6` | `80` | `80:F67D` | `80:D3C1` | Normal type 2 directory at $80:F5B0 plus twice $1B. The alternate pass shares the same word. |
| `80:F937` | `71 FA` | `80` | `80:FA71` | `80:D55A` | Regular actor $22 at $80:F8F3 plus $44. |
| `82:B8DA` | `90 BA` | `82` | `82:BA90` | `82:B89B` | Wreck phase $0E in the body phase table. |
| `82:BA9A` | `C3 BA` | `82` | `82:BAC3` | `82:BA95` | Step two tests initial contact before checking the stage. |
| `82:BA9C` | `24 BB` | `82` | `82:BB24` | `82:BA95` | Step four can transition to step six. |
| `82:BA9E` | `4A BB` | `82` | `82:BB4A` | `82:BA95` | Step six can allocate the wreck edit. |
| `80:F346` | `84 F3` | `80` | `80:F384` | `80:D358` | Object ID eight at $80:F336 plus $10. |
| `82:E5D4` | `DA E5` | `82` | `82:E5DA` | `82:E5D1` | Initialize the deck. |
| `82:E5D6` | `23 E6` | `82` | `82:E623` | `82:E5D1` | Remove the original road directly. |
| `82:E5D8` | `64 E6` | `82` | `82:E664` | `82:E5D1` | Update falling motion and request the landing edit. |
| `84:B8AF` | `B0 C1` | `84` | `84:C1B0` | `84:802C` | Stage zero command 0 selects a foreground script with 49 map writes per complete invocation. |
| `84:B8B1` | `30 C2` | `84` | `84:C230` | `84:802C` | Stage zero command 1 selects a foreground script with 42 map writes per complete invocation. |
| `84:B8B3` | `A9 C2` | `84` | `84:C2A9` | `84:802C` | Stage zero command 2 selects a foreground script with 21 map writes per complete invocation. |
| `80:D265` | `F4 D2` | `80` | `80:D2F4` | `80:D264` | The falling deck can allocate an edit during this pass. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | The wreck can request a foreground edit after the deck pass. |
| `80:D2A6` | `D2 D3` | `80` | `80:D3D2` | `80:D2A5` | Nonzero visits only slots with a negative activity byte. |
| `80:D2AB` | `B1 D3` | `80` | `80:D3B1` | `80:D2AA` | A new ID $1B can already run here on the creation update. |
| `80:F67E` | `44 FE 83` | encoded | `83:FE44` | `80:F67D` | Enter the edit service by a 24-bit call with D still addressing the type 2 slot. |
| `83:FE59` | `11 80 84` | encoded | `84:8011` | `83:FE58` | Run the stage script while retaining the two offsets. |
| `83:FE61` | `98 83 82` | encoded | `82:8398` | `83:FE60` | Every nonzero phase releases after the script, returning to the wrapper. |
| `83:FE67` | `00 80 84` | encoded | `84:8000` | `83:FE66` | Run the zero-offset entry, which clears all four offset bytes. |
| `83:FE6F` | `98 83 82` | encoded | `82:8398` | `83:FE6E` | A later execution retires it. |
| `83:FE76` | `07 83 82` | encoded | `82:8307` | `83:FE75` | Search the type 2 pool. The result is M8/X16 with Z indicating success. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Enter the regular event switch. |
| `80:FA72` | `8F B8 82` | encoded | `82:B88F` | `80:FA71` | Long-call the Bee Blader controller. |
| `82:BA91` | `51 BD` | `82` | `82:BD51` | `82:BA90` | Update the recoil displacement before reading a crash step. |
| `82:BAF0` | `98 83 82` | encoded | `82:8398` | `82:BAEF` | Retire the body before the later Intro steps. |
| `82:BB0B` | `B9 82 82` | encoded | `82:82B9` | `82:BB0A` | Request a 48-byte object slot. The allocator returns byte A and word indexes. |
| `82:BB27` | `3B BD` | `82` | `82:BD3B` | `82:BB26` | Use the crash contact helper. |
| `82:BB4D` | `3B BD` | `82` | `82:BD3B` | `82:BB4C` | Test the crash contact bit again. |
| `82:BB70` | `75 FE 83` | encoded | `83:FE75` | `82:BB6F` | Create the type 2 edit. The following code proceeds to a separate effect allocation. |
| `80:D301` | `44 D3` | `80` | `80:D344` | `80:D300` | Call the object switch. |
| `80:F385` | `CF E5 82` | encoded | `82:E5CF` | `80:F384` | Long-call the deck producer. |
| `82:E644` | `11 80 84` | encoded | `84:8011` | `82:E643` | Run command zero directly through the translated interpreter entry. |
| `82:E6AF` | `75 FE 83` | encoded | `83:FE75` | `82:E6AE` | Call the same edit allocator as the wreck, using a different script and origin. |
| `82:BAC6` | `3B BD` | `82` | `82:BD3B` | `82:BAC5` | Run the crash contact predicate with selector three. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:DA31` | `035A31` | `82:E5FE` | 2 | 2 | 2 | 4 | Deck center X for the two original highway encounters. |
| `86:DA35` | `035A35` | `82:E603` | 2 | 2 | 2 | 4 | Deck center Y before the direct removal and subsequent fall. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D25A

The object pass precedes regular enemies and type 2 records.

```asm
; Source    M   X   Instruction       Interpretation
80:D25A   8   8   LDX $1F16
80:D25D   8   8   BEQ $80:D264      ; Zero selects the ordinary 48-byte object loop.
80:D25F   8   8   JSR $D316         ; An alternate object pass is outside this path.
80:D262   8   8   BRA $80:D267      ; Both paths converge on the regular enemy selector.
```

### 80:D264

Run ordinary stage objects, then choose the enemy loop.

```asm
; Source    M   X   Instruction       Interpretation
80:D264   8   8   JSR $D2F4         ; The falling deck can allocate an edit during this pass.
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; Zero selects normal regular actors.
80:D26C   8   8   JSR $D51D         ; Otherwise run the alternate actor pass.
80:D26F   8   8   BRA $80:D274      ; Skip the ordinary call.
```

### 80:D271

Run the normal enemy pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; The wreck can request a foreground edit after the deck pass.
```

### 80:D2A0

After intervening services, choose the type 2 visitor.

```asm
; Source    M   X   Instruction       Interpretation
80:D2A0   8   8   LDX $1F18         ; Read the independent type 2 pass gate.
80:D2A3   8   8   BEQ $80:D2AA      ; Zero visits all nonzero activity bytes.
80:D2A5   8   8   JSR $D3D2         ; Nonzero visits only slots with a negative activity byte.
80:D2A8   8   8   BRA $80:D2AD      ; Skip the ordinary pass.
```

### 80:D2AA

Normal type 2 call.

```asm
; Source    M   X   Instruction       Interpretation
80:D2AA   8   8   JSR $D3B1         ; A new ID $1B can already run here on the creation update.
```

### 80:D3B1

Visit sixteen type 2 slots in address order.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20
80:D3B3  16   8   LDA #$1D08        ; Start at $1D08.
80:D3B6  16   8   TCD               ; D points at this slot.
80:D3B7  16   8   SEP #$30          ; Set byte accumulator and index widths before each dispatch.
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; Only an activity byte of zero skips the slot.
80:D3BD   8   8   LDA $0A
80:D3BF   8   8   ASL A             ; Double the event ID to form a byte offset into 16-bit pointers.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; ID $1B uses entry $80:F5E6. The indexed JSR reads the pointer in program bank $80.
80:D3C4   8   8   REP #$21          ; Clear carry and widen A for the address increment.
80:D3C6  16   8   TDC
80:D3C7  16   8   ADC #$0010        ; Advance by 16 bytes.
80:D3CA  16   8   CMP #$1E08
80:D3CD  16   8   BCC $80:D3B6      ; Stop before $1E08.
80:D3CF  16   8   SEP #$30
80:D3D1   8   8   RTS
```

### 80:D3D2

Alternate visitor uses the same table with a sign gate.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D2   8   8   REP #$20
80:D3D4  16   8   LDA #$1D08
80:D3D7  16   8   TCD               ; Install the current slot as direct page.
80:D3D8  16   8   SEP #$30          ; Force M8/X8 again.
80:D3DA   8   8   LDA $00
80:D3DC   8   8   BPL $80:D3E5      ; Zero and positive activity skip dispatch. A newly allocated edit has activity one.
80:D3DE   8   8   LDA $0A
80:D3E0   8   8   ASL A
80:D3E1   8   8   TAX
80:D3E2   8   8   JSR ($F5B0,X)     ; Only negative entries reach the same word table.
80:D3E5   8   8   REP #$21
80:D3E7  16   8   TDC
80:D3E8  16   8   ADC #$0010
80:D3EB  16   8   CMP #$1E08
80:D3EE  16   8   BCC $80:D3D7      ; Use the same stride and exclusive end.
80:D3F0  16   8   SEP #$30
80:D3F2   8   8   RTS
```

### 80:F67D

Type 2 ID $1B wrapper for USA 1.0.

```asm
; Source    M   X   Instruction       Interpretation
80:F67D   8   8   JSL $83FE44       ; Enter the edit service by a 24-bit call with D still addressing the type 2 slot.
80:F681   8   8   RTS               ; After the handler's long return, return to the indexed JSR caller.
```

### 83:FE44

Mode bit seven clear applies a translated command.

```asm
; Source    M   X   Instruction       Interpretation
83:FE44   8   8   LDA $0B           ; Test only the sign bit of the saved mode byte.
83:FE46   8   8   BMI $83:FE64      ; A negative mode selects the zero-offset entry.
83:FE48   8   8   REP #$20          ; Widen A only. X and Y remain byte-wide.
83:FE4A  16   8   LDA $05
83:FE4C  16   8   STA $002C         ; Copy the integer X word into absolute scratch $002C.
83:FE4F  16   8   LDA $08
83:FE51  16   8   STA $002E         ; Copy integer Y into $002E.
83:FE54  16   8   SEP #$20          ; Restore M8 before fetching the command.
83:FE56   8   8   LDA $0C           ; Read exactly one byte. The following stale byte has no role.
83:FE58   8   8   JSL $848011       ; Run the stage script while retaining the two offsets.
83:FE5C   8   8   LDA $01           ; Check phase after the script restores D and the caller widths.
83:FE5E   8   8   BEQ $83:FE72      ; Zero advances phase and retains the slot.
83:FE60   8   8   JML $828398       ; Every nonzero phase releases after the script, returning to the wrapper.
```

### 83:FE64

Mode bit seven set discards both translations.

```asm
; Source    M   X   Instruction       Interpretation
83:FE64   8   8   LDA $0C           ; Use the same command byte as the translated path.
83:FE66   8   8   JSL $848000       ; Run the zero-offset entry, which clears all four offset bytes.
83:FE6A   8   8   LDA $01
83:FE6C   8   8   BEQ $83:FE72      ; The first execution also keeps the slot in this mode.
83:FE6E   8   8   JML $828398       ; A later execution retires it.
```

### 83:FE72

Finish the first dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:FE72   8   8   INC $01           ; Both branches arrive only when phase is zero. Increment it to one.
83:FE74   8   8   RTL
```

### 82:8398

Release the active record without wiping the entire slot.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20          ; Switch to word stores.
82:839A  16   8   STZ $00           ; Clear activity and phase together, satisfying the allocator's word test.
82:839C  16   8   STZ $02           ; Clear offsets two and three.
82:839E  16   8   STZ $0E           ; Clear the last two bytes. Positions, ID, mode and command survive.
82:83A0  16   8   SEP #$20          ; Restore M8 and return to the long-call wrapper.
82:83A2   8   8   RTL
```

### 83:FE75

Create the edit dynamically from a producer.

```asm
; Source    M   X   Instruction       Interpretation
83:FE75   8   8   JSL $828307       ; Search the type 2 pool. The result is M8/X16 with Z indicating success.
```

### 82:8307

Find the first slot whose initial word is zero.

```asm
; Source    M   X   Instruction       Interpretation
82:8307   8   8   REP #$30          ; Widen A and both indexes for a word test and absolute slot index.
82:8309  16  16   LDX #$1D08        ; Begin with the lowest type 2 address.
82:830C  16  16   LDA $0000,X       ; Read both activity and phase, even though the ordinary visitor tests only activity.
82:830F  16  16   BEQ $82:833B      ; A zero word returns the current address in X.
82:8311  16  16   TXA
82:8312  16  16   CLC
82:8313  16  16   ADC #$0010        ; Advance by the record size, 16 bytes.
82:8316  16  16   TAX
82:8317  16  16   CPX #$1E08
82:831A  16  16   BCC $82:830C      ; Exclusive bound $1E08 means exactly sixteen candidates ending at $1DF8.
82:831C  16  16   SEP #$20          ; On exhaustion restore byte A but retain 16-bit X.
82:831E   8  16   LDA #$01          ; A one clears Z. The creator must skip all stores.
82:8320   8  16   RTL
```

### 82:833B

Shared successful allocation return.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; SEP #$22 sets M and Z. Index width remains 16 and X still holds the address.
82:833D   8  16   RTL
```

### 83:FE79

Populate a successful allocation through absolute indexed writes.

```asm
; Source    M   X   Instruction       Interpretation
83:FE79   8  16   BNE $83:FE9D      ; Failure branches directly to the common width reset. No retry is queued here.
83:FE7B   8  16   INC $0000,X       ; Raise the free low byte from zero to one. Phase was already zero.
83:FE7E   8  16   LDA #$1B
83:FE80   8  16   STA $000A,X       ; Write ID $1B.
83:FE83   8  16   LDA $0000
83:FE86   8  16   STA $000B,X       ; Copy mode from absolute scratch $0000.
83:FE89   8  16   LDA $0001
83:FE8C   8  16   STA $000C,X       ; Copy only the command byte from $0001. Offset $0D is untouched.
83:FE8F   8  16   REP #$20          ; Select word transfers for both integer coordinates.
83:FE91  16  16   LDA $002C
83:FE94  16  16   STA $0005,X       ; Store X without overwriting the fractional byte.
83:FE97  16  16   LDA $002E
83:FE9A  16  16   STA $0008,X       ; Store Y without changing the ID at offset $0A.
83:FE9D  16  16   SEP #$30          ; Success arrives with M16, failure with M8. Both leave with M8/X8.
83:FE9F   8   8   RTL
```

### 84:8000

Zero-offset interpreter entry for negative edit modes.

```asm
; Source    M   X   Instruction       Interpretation
84:8000   8   8   PHP               ; Save processor status.
84:8001   8   8   SEP #$30          ; Force both widths to eight bits.
84:8003   8   8   STZ $002C         ; Clear X low.
84:8006   8   8   STZ $002D         ; Clear X high.
84:8009   8   8   STZ $002E         ; Clear Y low.
84:800C   8   8   STZ $002F         ; Clear Y high.
84:800F   8   8   BRA $84:8014      ; Join after the alternate entry's status save.
```

### 84:8011

Translated entry used by the observed code paths.

```asm
; Source    M   X   Instruction       Interpretation
84:8011   8   8   PHP               ; Save status without clearing caller offsets.
84:8012   8   8   SEP #$30          ; Converge in byte mode.
```

### 84:8014

Resolve the command using the current stage at execution time.

```asm
; Source    M   X   Instruction       Interpretation
84:8014   8   8   XBA               ; Exchange around a zero load to clear the hidden high byte.
84:8015   8   8   LDA #$00
84:8017   8   8   XBA
84:8018   8   8   ASL A             ; Shift the byte command to obtain a word-table offset. Commands zero through two all leave carry clear.
84:8019   8   8   TAY
84:801A   8   8   PHD               ; Save slot D.
84:801B   8   8   PHB               ; Save DBR.
84:801C   8   8   LDA #$84
84:801E   8   8   PHA
84:801F   8   8   PLB               ; Set the directory and script bank to $84.
84:8020   8   8   PEA $0000
84:8023   8   8   PLD               ; Set D to zero for the interpreter.
84:8024   8   8   TYA
84:8025   8   8   LDX $1F7A         ; The stage ID is a live global, not a field of this slot.
84:8028   8   8   ADC $B8A2,X       ; Add the stage displacement and the carry from ASL. The result is eight bits.
84:802B   8   8   TAX
84:802C   8   8   LDA $B8A2,X       ; Read the selected little-endian pointer low byte.
84:802F   8   8   STA $20           ; Write the low byte of the script address.
84:8031   8   8   LDA $B8A3,X       ; Read the high byte from the next address.
84:8034   8   8   STA $21           ; Complete the bank $84 script pointer.
```

### 84:80E9

Interpreter exit after script handling.

```asm
; Source    M   X   Instruction       Interpretation
84:80E9  16  16   PLB               ; Restore DBR. The ordinary record terminator arrives with M16/X16.
84:80EA  16  16   PLD               ; Restore slot D before phase is inspected.
84:80EB  16  16   PLP               ; Restore the caller's status and both width flags.
```

### 84:80EC

Return from the interpreter.

```asm
; Source    M   X   Instruction       Interpretation
84:80EC   8   8   RTL               ; For both ID $1B call sites PLP restores M8/X8.
```

### 80:D500

Caller width evidence for the regular Bee Blader body.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD               ; D points at a regular slot, initially $0E68.
80:D506  16   8   SEP #$30          ; Set M8/X8 for dispatch.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip inactive bodies.
80:D50C   8   8   JSR $D546         ; Enter the regular event switch.
```

### 80:D546

Select the regular body by ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save the old X word.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save the old Y word.
80:D550  16   8   SEP #$20          ; Restore byte A without widening the indexes.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear flag bit seven.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; ID $22 selects the wrapper at the word entry $80:F937.
```

### 80:FA71

Regular ID $22 wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:FA71   8   8   JSL $82B88F       ; Long-call the Bee Blader controller.
80:FA75   8   8   RTS
```

### 82:B88F

Enter the regular actor phase table.

```asm
; Source    M   X   Instruction       Interpretation
82:B88F   8   8   LDA $33
82:B891   8   8   TSB $11           ; Restore stored status bits.
82:B893   8   8   JSL $82806E       ; Run the common position gate.
82:B897   8   8   BCS $82:B89E      ; Even on the carry path, phase $0E reenters the dispatcher.
82:B899   8   8   LDX $01
82:B89B   8   8   JMP ($B8CC,X)     ; Phase $0E uses the word at $82:B8DA.
```

### 82:B89E

Exception for an active wreck.

```asm
; Source    M   X   Instruction       Interpretation
82:B89E   8   8   LDA $01
82:B8A0   8   8   CMP #$0E
82:B8A2   8   8   BEQ $82:B899      ; Phase $0E returns to $82:B899 for dispatch.
```

### 82:BA90

Select the crash step after any remaining recoil.

```asm
; Source    M   X   Instruction       Interpretation
82:BA90   8   8   JSR $BD51         ; Update the recoil displacement before reading a crash step.
82:BA93   8   8   LDX $02           ; Offsets zero, two, four and six index four words.
82:BA95   8   8   JMP ($BA98,X)     ; Step six can request command two. Step two can create the separate deck.
```

### 82:BD51

Apply remaining horizontal recoil in the producer.

```asm
; Source    M   X   Instruction       Interpretation
82:BD51   8   8   LDA $0B9C
82:BD54   8   8   LSR A
82:BD55   8   8   BCC $82:BD63      ; Skip on an even clock byte.
82:BD57   8   8   LDA $3E
82:BD59   8   8   BEQ $82:BD63      ; Zero remaining displacement leaves X unchanged.
82:BD5B   8   8   DEC $3E           ; Spend one unit.
82:BD5D   8   8   REP #$20
82:BD5F  16   8   DEC $05           ; Decrement integer X by one pixel in word mode.
82:BD61  16   8   SEP #$20
82:BD63   8   8   RTS
```

### 82:BADA

Stage gate in crash step two after first contact.

```asm
; Source    M   X   Instruction       Interpretation
82:BADA   8   8   LDA $1F7A
82:BADD   8   8   BEQ $82:BAF3      ; Only stage zero follows the ordinary Intro deck path.
82:BADF   8   8   JSL $84A4AB       ; A nonzero stage calls the separate effect routine.
82:BAE3   8   8   REP #$20
82:BAE5  16   8   LDA $3B
82:BAE7  16   8   STA $1E5E         ; Restore a saved horizontal limit.
82:BAEA  16   8   LDA $31
82:BAEC  16   8   STA $1E60         ; Restore the other horizontal limit.
82:BAEF  16   8   JML $828398       ; Retire the body before the later Intro steps.
```

### 82:BAF3

Intro crash advances independently of deck allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:BAF3   8   8   LDA #$04
82:BAF5   8   8   STA $02           ; Advance the body to step four before asking for a deck slot.
82:BAF7   8   8   REP #$20
82:BAF9  16   8   LDA #$0100
82:BAFC  16   8   STA $1C           ; Set vertical velocity.
82:BAFE  16   8   SEP #$20
82:BB00   8   8   LDA #$30
82:BB02   8   8   STA $1E           ; Set the acceleration byte.
82:BB04   8   8   LDA #$0A
82:BB06   8   8   JSL $848F07       ; Select the next animation.
82:BB0A   8   8   JSL $8282B9       ; Request a 48-byte object slot. The allocator returns byte A and word indexes.
```

### 82:82B9

Separate stage object allocation for the deck.

```asm
; Source    M   X   Instruction       Interpretation
82:82B9   8   8   REP #$30          ; Widen A and both indexes.
82:82BB  16  16   LDX #$1628
82:82BE  16  16   LDA $0000,X       ; Check this stage object's first word.
82:82C1  16  16   BEQ $82:833B      ; Zero takes the shared success return.
82:82C3  16  16   TXA
82:82C4  16  16   CLC
82:82C5  16  16   ADC #$0030        ; Stride 48 bytes through the deck-capable pool.
82:82C8  16  16   TAX
82:82C9  16  16   CPX #$1928
82:82CC  16  16   BCC $82:82BE      ; Stop before $1928.
82:82CE  16  16   SEP #$20
82:82D0   8  16   LDA #$01          ; Failure clears Z with byte A equal to one.
82:82D2   8  16   RTL
```

### 82:BB0E

Initialize a deck only after successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:BB0E   8  16   BNE $82:BB20      ; Failure skips the slot writes while body step four remains selected.
82:BB10   8  16   INC $0000,X       ; Activate the independent object.
82:BB13   8  16   LDA #$08
82:BB15   8  16   STA $000A,X       ; Write stage object ID eight.
82:BB18   8  16   LDA $0B
82:BB1A   8  16   ASL A
82:BB1B   8  16   STA $000B,X       ; Double the body subtype into a coordinate-table byte index.
82:BB1E   8  16   STX $37           ; Store the allocated word address in the body.
```

### 82:BB24

Step four advances on contact.

```asm
; Source    M   X   Instruction       Interpretation
82:BB24   8   8   LDA #$07
82:BB26   8   8   JSR $BD3B         ; Use the crash contact helper.
82:BB29   8   8   BEQ $82:BB46      ; A zero result delays the transition.
82:BB2B   8   8   REP #$20
82:BB2D  16   8   LDA #$0220
82:BB30  16   8   STA $1C           ; Set the next velocity word.
82:BB32  16   8   SEP #$20
82:BB34   8   8   LDA #$06
82:BB36   8   8   STA $02           ; Select step six, the wreck settlement path.
```

### 82:BD3B

Shared crash contact predicate.

```asm
; Source    M   X   Instruction       Interpretation
82:BD3B   8   8   JSR $BCA9         ; Prepare the crash effect state.
82:BD3E   8   8   JSR $BBBC         ; Update the body.
82:BD41   8   8   JSL $8491BE       ; Run horizontal terrain handling.
82:BD45   8   8   JSL $84AB77       ; Update the vertical contact state.
82:BD49   8   8   JSR $BCCD         ; Run the crash follow-up before reading contact.
82:BD4C   8   8   LDA $2B
82:BD4E   8   8   AND #$04          ; Only bit two of body offset $2B contributes to the caller's Z result.
82:BD50   8   8   RTS
```

### 82:BB4A

Request edit two at the settled wreck.

```asm
; Source    M   X   Instruction       Interpretation
82:BB4A   8   8   LDA #$07
82:BB4C   8   8   JSR $BD3B         ; Test the crash contact bit again.
82:BB4F   8   8   BEQ $82:BBB4      ; Clear bit two skips allocation.
82:BB51   8   8   REP #$20
82:BB53  16   8   LDA $05
82:BB55  16   8   SEC
82:BB56  16   8   SBC #$0044
82:BB59  16   8   STA $002C         ; Translate X by minus 68 pixels, using the actual post-recoil integer coordinate.
82:BB5C  16   8   LDA $08
82:BB5E  16   8   SEC
82:BB5F  16   8   SBC #$0020
82:BB62  16   8   STA $002E         ; Translate Y by minus 32 pixels.
82:BB65  16   8   SEP #$20
82:BB67   8   8   LDA #$02
82:BB69   8   8   STA $0001         ; Set command two.
82:BB6C   8   8   STZ $0000         ; Set mode zero for the translated path.
82:BB6F   8   8   JSL $83FE75       ; Create the type 2 edit. The following code proceeds to a separate effect allocation.
```

### 80:D2F4

Ordinary stage-object loop for the deck producer.

```asm
; Source    M   X   Instruction       Interpretation
80:D2F4   8   8   REP #$20
80:D2F6  16   8   LDA #$1628
80:D2F9  16   8   TCD               ; D selects a 48-byte object, starting at $1628.
80:D2FA  16   8   SEP #$30          ; Use M8/X8 for the object dispatcher.
80:D2FC   8   8   LDA $00
80:D2FE   8   8   BEQ $80:D303      ; Skip inactive entries.
80:D300   8   8   JSR $D344         ; Call the object switch.
80:D303   8   8   LDA $1F16
80:D306   8   8   BNE $80:D331      ; A newly set pass gate can leave the normal iteration path.
80:D308   8   8   REP #$21
80:D30A  16   8   TDC
80:D30B  16   8   ADC #$0030        ; Advance 48 bytes.
80:D30E  16   8   CMP #$1928
80:D311  16   8   BCC $80:D2F9      ; Continue below $1928.
80:D313  16   8   SEP #$30
80:D315   8   8   RTS
```

### 80:D344

Resolve the deck's separate object table.

```asm
; Source    M   X   Instruction       Interpretation
80:D344   8   8   REP #$20
80:D346  16   8   LDA $05
80:D348  16   8   STA $22           ; Save previous X.
80:D34A  16   8   LDA $08
80:D34C  16   8   STA $24           ; Save previous Y.
80:D34E  16   8   SEP #$20          ; Restore M8, keeping byte indexes.
80:D350   8   8   LDA #$80
80:D352   8   8   TRB $0E           ; Clear flag bit seven.
80:D354   8   8   LDA $0A
80:D356   8   8   ASL A
80:D357   8   8   TAX
80:D358   8   8   JMP ($F336,X)     ; ID eight selects entry $80:F346.
```

### 80:F384

Stage object ID eight wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:F384   8   8   JSL $82E5CF       ; Long-call the deck producer.
80:F388   8   8   RTS
```

### 82:E5CF

Deck lifecycle dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:E5CF   8   8   LDX $01           ; Use the phase byte as an even byte offset.
82:E5D1   8   8   JMP ($E5D4,X)     ; Setup, direct road removal and falling are distinct handlers.
```

### 82:E5DA

Initialize a falling deck from the producer's subtype.

```asm
; Source    M   X   Instruction       Interpretation
82:E5DA   8   8   LDA #$02
82:E5DC   8   8   STA $01           ; Select the next phase.
82:E5DE   8   8   STZ $18
82:E5E0   8   8   LDA $7F8323
82:E5E4   8   8   AND #$FE
82:E5E6   8   8   STA $11           ; Install masked flags.
82:E5E8   8   8   LDA #$27
82:E5EA   8   8   STA $16
82:E5EC   8   8   LDA #$04
82:E5EE   8   8   STA $12
82:E5F0   8   8   LDA #$01
82:E5F2   8   8   STA $27
82:E5F4   8   8   LDA #$7F
82:E5F6   8   8   STA $26
82:E5F8   8   8   STZ $2C           ; Clear the deck's local latch.
82:E5FA   8   8   REP #$20
82:E5FC  16   8   LDX $0B           ; Read the doubled byte index with X8, while A is a word.
82:E5FE  16   8   LDA $DA31,X       ; Assuming the ordinary DBR $86, offsets zero and two resolve X to 2672 and 3312.
82:E601  16   8   STA $05           ; Set the integer X word.
82:E603  16   8   LDA $DA35,X       ; Corresponding Y values are 392 and 424.
82:E606  16   8   STA $08           ; Set the integer Y word.
82:E608  16   8   STZ $1A           ; Clear horizontal velocity.
82:E60A  16   8   STZ $1C           ; Clear vertical velocity.
82:E60C  16   8   LDA #$DA27
82:E60F  16   8   STA $20           ; Install the descriptor word.
82:E611  16   8   SEP #$20
82:E613   8   8   LDA #$38
82:E615   8   8   STA $1E           ; Store the acceleration byte.
82:E617   8   8   STZ $1A
82:E619   8   8   LDA #$18
82:E61B   8   8   STA $28           ; Initialize the byte counter to 24.
82:E61D   8   8   LDA #$00
82:E61F   8   8   JML $848F07       ; Tail-call animation setup.
```

### 82:E623

The initial road removal bypasses the type 2 pool.

```asm
; Source    M   X   Instruction       Interpretation
82:E623   8   8   DEC $28
82:E625   8   8   BEQ $82:E663      ; Only a decrement to zero returns here. The initialized 24 becomes 23 and falls through.
82:E627   8   8   LDA #$04
82:E629   8   8   STA $01           ; Select falling phase four.
82:E62B   8   8   REP #$20
82:E62D  16   8   LDA $05
82:E62F  16   8   SEC
82:E630  16   8   SBC #$0080
82:E633  16   8   STA $002C         ; Set horizontal translation to deck X minus 128.
82:E636  16   8   LDA $08
82:E638  16   8   SEC
82:E639  16   8   SBC #$0028
82:E63C  16   8   STA $002E         ; Set vertical translation to deck Y minus 40.
82:E63F  16   8   SEP #$20
82:E641   8   8   LDA #$00
82:E643   8   8   JSL $848011       ; Run command zero directly through the translated interpreter entry.
82:E647   8   8   LDA $0BD3
82:E64A   8   8   AND #$04
82:E64C   8   8   BEQ $82:E65F      ; Skip the player adjustment if the ground bit is clear.
82:E64E   8   8   REP #$20
82:E650  16   8   INC $0BB0         ; Increment player integer Y by one.
82:E653  16   8   INC $0BB0         ; Increment it once more.
82:E656  16   8   SEP #$20
82:E658   8   8   LDA #$04
82:E65A   8   8   TSB $0BD4         ; Set bit two of the player status byte.
82:E65D   8   8   INC $2C           ; Increment the local deck latch.
```

### 82:E663

Direct edit early return.

```asm
; Source    M   X   Instruction       Interpretation
82:E663   8   8   RTL               ; A zero result from the counter decrement returns without the edit.
```

### 82:E664

Deck landing requests command one.

```asm
; Source    M   X   Instruction       Interpretation
82:E664   8   8   JSL $8281E8       ; Update vertical motion before checking contacts.
82:E668   8   8   REP #$20
82:E66A  16   8   LDA $1C
82:E66C  16   8   CMP #$FB00
82:E66F  16   8   BPL $82:E678      ; Use the sign of the word comparison against $FB00.
82:E671  16   8   LDA #$FB00
82:E674  16   8   STA $1C           ; Clamp the velocity to $FB00 when the negative branch is taken.
82:E676  16   8   STZ $1E           ; Clear the acceleration word.
82:E678  16   8   SEP #$20
82:E67A   8   8   JSL $84AB77       ; Run vertical contact handling.
82:E67E   8   8   JSL $8491BE       ; Resolve horizontal terrain before reading the final contact byte.
82:E682   8   8   LDA $2B
82:E684   8   8   BEQ $82:E6C9      ; Any nonzero contact byte enters this path, unlike the wreck's bit-two test.
82:E686   8   8   LDA #$30
82:E688   8   8   LDX #$03
82:E68A   8   8   LDY #$01
82:E68C   8   8   JSL $84A33C       ; Request the landing shake before the edit.
82:E690   8   8   REP #$20
82:E692  16   8   LDA $05
82:E694  16   8   SEC
82:E695  16   8   SBC #$0070
82:E698  16   8   STA $002C         ; Translate X by minus 112 pixels.
82:E69B  16   8   LDA $08
82:E69D  16   8   SEC
82:E69E  16   8   SBC #$0018
82:E6A1  16   8   STA $002E         ; Translate Y by minus 24 pixels.
82:E6A4  16   8   SEP #$20
82:E6A6   8   8   LDA #$01
82:E6A8   8   8   STA $0001         ; Set the command byte to one.
82:E6AB   8   8   STZ $0000         ; Set mode zero to retain offsets.
82:E6AE   8   8   JSL $83FE75       ; Call the same edit allocator as the wreck, using a different script and origin.
```

### 82:E6C9

No deck contact.

```asm
; Source    M   X   Instruction       Interpretation
82:E6C9   8   8   JML $82808F       ; Skip the landing event and tail-call the regular presentation service.
```

### 82:BAC3

First crash contact precedes the stage gate.

```asm
; Source    M   X   Instruction       Interpretation
82:BAC3   8   8   LDA #$03
82:BAC5   8   8   JSR $BD3B         ; Run the crash contact predicate with selector three.
82:BAC8   8   8   BEQ $82:BB20      ; The missing contact path skips stage selection.
82:BACA   8   8   LDA #$22
82:BACC   8   8   JSL $8088CD       ; Call the common command service.
82:BAD0   8   8   LDA #$20
82:BAD2   8   8   LDX #$03
82:BAD4   8   8   LDY #$01
82:BAD6   8   8   JSL $84A33C       ; Request impact shake before testing the stage.
```

### 82:E65F

Continue after the direct command.

```asm
; Source    M   X   Instruction       Interpretation
82:E65F   8   8   JML $82808F       ; Tail transfer after either player-adjustment path.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/parity/x1-intro/README.md`
- `docs/parity/x1-intro/event-reservations.md`
- `XSharp.Bosses.X1/BeeBlader.cs`
- `XSharp.Bosses.X1/BeeBladerDeck.cs`
- `XSharp/Engine/Entities/Logical/MapPatch.cs`
- `XSharp.Tests/IntroBeeBladerTests.cs`
- `tools/parity/test_x1_bee_capacity.py`
- `tools/parity/native_bee_capacity.py`
- `docs/parity/x1-intro/bee-blader.csv`
- `XSharp.Bosses.X1/BeeBladerMotion.cs`
- `XSharp.Bosses.X1/HighwayImpactDebrisMotion.cs`

## Open questions

- The 13 X1 stage streams have no placed ID $1B. Stage zero is established through the Bee Blader crash path. The two direct calls to the creator both use translated mode. No live negative-mode caller, indirect producer or additional stage is established here.
- In the historical .NET host the first mismatch is deck creation at 24/22 under object saturation. BeeBladerDeck.Launch creates a live deck without a slot. BeeBlader.OnThink already scheduled DeckBreak. With event saturation the first mismatch is DeckLand at 82/73, while the CPU rejects the request. Both managed bodies still use the configured landing surface. Check the reservations and subsequent map edits independently. The fixture observes signals before level-output binding.
- The separate Intro event-reservations study uses USA Rev 1. Its wrapper $80:F667 and its recorded sample timings must not be used as address or execution proof for this USA 1.0 image. The local wrapper here is $80:F67D.
- The comparison fixes vertical camera Y=256, suppresses player movement and uses alternating clock values 1 and 2 preserving parity after the shot. This excludes optional explosion visits. The independent ascending-clock trial stops at the $84:A46D device boundary. The tests do not establish natural pool exhaustion, display timing, interrupt effects, held updates or an uninterrupted movie run.
