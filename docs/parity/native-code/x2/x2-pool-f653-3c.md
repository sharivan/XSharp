# X2 — Stage 05 floor-block bursts and missed allocations

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The type 1 ID $3C producer uses one positive-status $20-byte slot. It emits type 3 ID $54 with parameter $80 into a separate pool. Counting the successful approach test as visit zero, attempts occur at visits 1 + 11k. Full pools consume attempts on the same schedule without advancing X. The next successful child therefore occupies the same coordinate a failed attempt would have used. No per-failure spatial gap is introduced. The last attempt schedules local release on the very next visit. The restricted type 1 walker does not advance a normal camera-admitted producer, so visit counts are not unconditional frame counts. The normal enemy pass precedes the producer pass, meaning new blocks cannot have run in that earlier pass.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 1 record at D | +$00 | 1 | A newly admitted record has status one. The ordinary walker checks nonzero and the restricted walker tests sign. | `00:DD8B`, `80:D010`, `80:D035`, `80:D039` |
| Type 1 record at D | +$01 | 1 | Main displacement. Zero initializes, two runs actions and four releases. | `05:958A`, `05:959E`, `05:95F9` |
| Type 1 record at D | +$02 | 1 | Action byte. The cooldown writes two directly, preventing another proximity gate. | `05:95A0`, `05:95BF`, `05:95F1`, `05:9602` |
| Type 1 record at D | +$05 | 2 | Integer X cursor in pixels. A success copies then adds 16. After k successes the next position is start + 16k. | `05:95B0`, `05:95D9`, `05:95DB`, `05:95E2` |
| Type 1 record at D | +$08 | 2 | Integer Y equals 1495 for all four native producers and all of their children. | `05:95E4`, `05:95E6` |
| Type 1 record at D | +$0B | 1 | Subtype reads one count byte via the data bank. No range test in the setup. | `00:DD7B`, `05:9595`, `05:9597` |
| Type 1 record at D | +$0C | 2 | Camera row link installed during admission. The normal teardown here bypasses linked status clearing. | `00:DD92`, `05:9605` |
| Type 1 record at D | +$11 | 1 | Remaining allocation attempts. A miss consumes one without advancing X. | `05:959A`, `05:95F3` |
| Type 1 record at D | +$12 | 1 | Cooldown countdown. The final stored ten is never decremented by the ordinary release state. | `05:95ED`, `05:95FC`, `05:95F9` |
| Type 3 child at X | +$00 | 2 | Leading word used by the allocator. Only the active low byte is incremented by the parent. | `00:DAEA`, `05:95CA` |
| Type 3 child at X | +$05 | 2 | Integer child X from the preincrement cursor. | `05:95DB` |
| Type 3 child at X | +$08 | 2 | Integer child Y copied without displacement. | `05:95E6` |
| Type 3 child at X | +$0A | 2 | ID $54 and subtype $80 written separately. The subtype sign selects the active branch. | `05:95CF`, `05:95D4`, `05:94B3` |
| Low RAM | +$09DD | 2 | Integer player X read only while waiting for the first approach. | `05:95B3` |
| Low RAM | +$1F29 | 1 | Selects the restricted type 1 pass when nonzero. | `00:CF2F`, `00:CF32` |
| Stage 05 type 1 source in bank $29 | +$E89C | 7 | Index 102, subtype 0 at (6216,1495). Five attempts, last on visit 45. With no misses the X range is 6216..6280. | `00:DD4A`, `05:9597`, `05:95DB` |
| Stage 05 type 1 source in bank $29 | +$E8B4 | 7 | Index 105, subtype 1 at (6456,1495). Four attempts through visit 34, successful X range 6456..6504. | `00:DD4A`, `05:9597`, `05:95DB` |
| Stage 05 type 1 source in bank $29 | +$E8CC | 7 | Index 108, subtype 2 at (6680,1495). Eight attempts through visit 78, successful X range 6680..6792. | `00:DD4A`, `05:9597`, `05:95DB` |
| Stage 05 type 1 source in bank $29 | +$E8D4 | 7 | Index 109, subtype 3 at (6840,1495). Eleven attempts through visit 111, successful X range 6840..7000. | `00:DD4A`, `05:9597`, `05:95DB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6CB` | `03 F8` | `80` | `80:F803` | `80:D01C` | Ordinary selector $3C at $F653 + $78 in bank $80. |
| `80:F6CB` | `03 F8` | `80` | `80:F803` | `80:D043` | Same word reached only for negative active statuses by the restricted walker. |
| `80:F804` | `8A 95 05` | encoded | `05:958A` | `80:F803` | Long operand of the constructor bridge. |
| `05:958F` | `95 95` | `05` | `05:9595` | `05:958C` | Main state zero. |
| `05:9591` | `A3 95` | `05` | `05:95A3` | `05:958C` | Main state two. |
| `05:9593` | `05 96` | `05` | `05:9605` | `05:958C` | Main state four. |
| `05:9598` | `8B D8` | `06` | `06:D88B` | `05:9597` | Absolute indexed operand. DBR $06 provides an unscaled count array of four observed bytes. |
| `05:95A8` | `AE 95` | `05` | `05:95AE` | `05:95A5` | Approach test. |
| `05:95AA` | `C4 95` | `05` | `05:95C4` | `05:95A5` | Allocation attempt. |
| `05:95AC` | `FC 95` | `05` | `05:95FC` | `05:95A5` | Cooldown. |
| `05:95C5` | `E5 DA 00` | encoded | `00:DAE5` | `05:95C4` | Request a 64-byte enemy record. |
| `05:9606` | `5C DB 00` | encoded | `00:DB5C` | `05:9605` | Release without following the WRAM row link. |
| `00:DD52` | `70 DA 00` | encoded | `00:DA70` | `00:DD51` | Camera admission allocation. |
| `00:DA77` | `97 DA` | `00` | `00:DA97` | `00:DA72` | Type 1 word at base + 2. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CEE4

Choose an enemy pass first.

```asm
; Source    M   X   Instruction       Interpretation
00:CEE4   8   8   LDA $1F27
00:CEE7   8   8   BEQ $00:CEEE      ; A zero $1F27 selects the ordinary enemy pass.
00:CEE9   8   8   JSR $D1E3         ; Otherwise run the restricted pass.
00:CEEC   8   8   BRA $00:CEF1      ; Continue at the common scheduler tail.
```

### 00:CEEE

Ordinary enemy processing.

```asm
; Source    M   X   Instruction       Interpretation
00:CEEE   8   8   JSR $D1C1         ; This 64-byte slot pass happens before the type 1 producer pass.
```

### 00:CF2F

Choose the subsequent type 1 pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CF2F   8   8   LDX $1F29
00:CF32   8   8   BEQ $00:CF39      ; A zero $1F29 selects the ordinary pass.
00:CF34   8   8   JSR $D02D         ; The restricted pass considers the sign of the active status.
00:CF37   8   8   BRA $00:CF3C      ; Skip the ordinary call.
```

### 00:CF39

Ordinary type 1 scheduling.

```asm
; Source    M   X   Instruction       Interpretation
00:CF39   8   8   JSR $D008         ; Process the ordinary constructor pool.
```

### 80:D008

Ordinary type 1 pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818
80:D00D  16   8   TCD               ; D is the current slot in the $1818 pool.
80:D00E  16   8   SEP #$30          ; Select byte A and indexes on every iteration.
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip inactive records.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E           ; Clear the visibility high bit.
80:D018   8   8   LDA $0A           ; Read the local ID.
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Use twice the ID as the byte displacement in the program-bank table.
```

### 80:D01F

Advance the ordinary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D01F   8   8   REP #$21          ; Widen A and clear carry after the handler returns.
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020        ; Advance the direct-page base by 32 bytes.
80:D025  16   8   CMP #$1D18
80:D028  16   8   BCC $80:D00D      ; Stop at $1D18 exclusive, after forty slots.
80:D02A  16   8   SEP #$30
80:D02C   8   8   RTS
```

### 80:D02D

Restricted type 1 pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D02D   8   8   REP #$20
80:D02F  16   8   LDA #$1818
80:D032  16   8   TCD
80:D033  16   8   SEP #$30          ; Set both widths to eight.
80:D035   8   8   LDA $00
80:D037   8   8   BEQ $80:D050      ; Skip zero active bytes.
80:D039   8   8   BPL $80:D048      ; A positive active byte skips dispatch.
80:D03B   8   8   LDA #$80
80:D03D   8   8   TRB $0E           ; Clear the previous visibility high bit.
80:D03F   8   8   LDA $0A
80:D041   8   8   ASL A
80:D042   8   8   TAX
80:D043   8   8   JSR ($F653,X)     ; Only negative active values reach this second use of the same table.
80:D046   8   8   BRA $80:D050      ; Continue to the next slot.
```

### 80:D048

Restricted fallback and stride.

```asm
; Source    M   X   Instruction       Interpretation
80:D048   8   8   LDA $0E
80:D04A   8   8   BPL $80:D050      ; Skip the visibility service when +$0E is nonnegative.
80:D04C   8   8   JSL $00D859       ; Refresh visibility without advancing controller state.
80:D050   8   8   REP #$21
80:D052  16   8   TDC
80:D053  16   8   ADC #$0020        ; Advance one 32-byte slot.
80:D056  16   8   CMP #$1D18
80:D059  16   8   BCC $80:D032      ; Continue below $1D18.
80:D05B  16   8   SEP #$30
80:D05D   8   8   RTS
```

### 80:F803

ID $3C bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F803   8   8   JSL $05958A       ; Call the constructor in bank $05. The following short return unwinds the table call.
80:F807   8   8   RTS
```

### 05:958A

Select initialization, an active action or local release.

```asm
; Source    M   X   Instruction       Interpretation
05:958A   8   8   LDX $01
05:958C   8   8   JMP ($958F,X)     ; Use the state directly as byte displacement 0, 2 or 4 into the three-word table.
```

### 05:9595

Set a count of attempts, not guaranteed spawns.

```asm
; Source    M   X   Instruction       Interpretation
05:9595   8   8   LDX $0B           ; Use the subtype without scaling or masking.
05:9597   8   8   LDA $D88B,X       ; DBR $06 supplies counts 5, 4, 8 and 11 for the four observed indices.
05:959A   8   8   STA $11           ; Save the count as one byte.
05:959C   8   8   LDA #$02
05:959E   8   8   STA $01           ; Select main state two.
05:95A0   8   8   STZ $02           ; Begin with the player X gate.
05:95A2   8   8   RTL
```

### 05:95A3

Dispatch the current action.

```asm
; Source    M   X   Instruction       Interpretation
05:95A3   8   8   LDX $02
05:95A5   8   8   JMP ($95A8,X)     ; Offsets 0, 2 and 4 select the approach test, one allocation and the cooldown.
```

### 05:95AE

One-sided horizontal window.

```asm
; Source    M   X   Instruction       Interpretation
05:95AE   8   8   REP #$20
05:95B0  16   8   LDA $05
05:95B2  16   8   SEC
05:95B3  16   8   SBC $09DD         ; Subtract player X from the current marker X as a word.
05:95B6  16   8   BMI $05:95C1      ; Reject a negative difference.
05:95B8  16   8   CMP #$0030
05:95BB  16   8   BCS $05:95C1      ; Reject an unsigned difference of 48 or more. The admitted interval is [X-47, X] for these coordinates.
05:95BD  16   8   LDX #$02
05:95BF  16   8   STX $02           ; Arm the first attempt for the next visit. No Y check occurs here.
05:95C1  16   8   SEP #$20          ; Return with byte A on every branch.
05:95C3   8   8   RTL
```

### 05:95C4

Enter the independent enemy allocator.

```asm
; Source    M   X   Instruction       Interpretation
05:95C4   8   8   JSL $00DAE5       ; The initial call has byte registers. Both allocator returns leave M=8, X=16.
```

### 05:95C8

Allocation outcome with a 16-bit returned slot index.

```asm
; Source    M   X   Instruction       Interpretation
05:95C8   8  16   BNE $05:95E9      ; Z clear bypasses every child write and both X cursor changes. X/Y are wide here on success and failure.
05:95CA   8  16   INC $0000,X       ; Activate the free slot.
05:95CD   8  16   LDA #$54
05:95CF   8  16   STA $000A,X       ; Assign the type 3 ID $54.
05:95D2   8  16   LDA #$80
05:95D4   8  16   STA $000B,X       ; Subtype bit 7 selects the active block path.
05:95D7   8  16   REP #$20          ; Switch to word A while X remains wide.
05:95D9  16  16   LDA $05
05:95DB  16  16   STA $0005,X       ; Copy the current integer X before moving the parent.
05:95DE  16  16   CLC
05:95DF  16  16   ADC #$0010
05:95E2  16  16   STA $05           ; Advance only the producer by 16 pixels.
05:95E4  16  16   LDA $08
05:95E6  16  16   STA $0008,X       ; Give the child the original integer Y.
```

### 05:95E9

Converge a successful word store and a failed byte result.

```asm
; Source    M   X   Instruction       Interpretation
05:95E9  16  16   SEP #$30          ; Success arrives M16/X16, failure M8/X16. SEP forces both to eight regardless.
05:95EB   8   8   LDA #$0A
05:95ED   8   8   STA $12           ; Load ten cooldown visits even on failure.
05:95EF   8   8   LDA #$04
05:95F1   8   8   STA $02           ; Select the cooldown action.
05:95F3   8   8   DEC $11           ; Charge one attempt unconditionally.
05:95F5   8   8   BNE $05:95FB      ; Keep the active state only if a further attempt remains.
05:95F7   8   8   LDA #$04
05:95F9   8   8   STA $01           ; Select the main release state, bypassing this final cooldown.
05:95FB   8   8   RTL
```

### 05:95FC

Countdown without another player test.

```asm
; Source    M   X   Instruction       Interpretation
05:95FC   8   8   DEC $12           ; Decrement once per dispatched cooldown visit.
05:95FE   8   8   BNE $05:9604      ; Stay until zero.
05:9600   8   8   LDA #$02
05:9602   8   8   STA $02           ; The following visit allocates directly, eleven visits since the last attempt.
05:9604   8   8   RTL
```

### 05:9605

Local release.

```asm
; Source    M   X   Instruction       Interpretation
05:9605   8   8   JML $00DB5C       ; Jump into the state-clearing tail at $00:DB5C, after the camera status clear in $00:DB4B.
```

### 00:DAE5

Confirm the width and failure contract of the child allocator.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8   8   REP #$30          ; Set both widths to 16 before the first slot test.
00:DAE7  16  16   LDX #$0D18        ; Start at $0D18.
00:DAEA  16  16   LDA $0000,X
00:DAED  16  16   BEQ $00:DAFF      ; A zero leading word selects success.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Stride $40.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8
00:DAF8  16  16   BCC $00:DAEA      ; Fifteen candidate slots precede $10D8.
00:DAFA  16  16   SEP #$20          ; Narrow only A on failure.
00:DAFC   8  16   LDA #$01          ; Load one to clear Z. X still equals $10D8.
00:DAFE   8  16   RTL
```

### 00:DAFF

Success contract.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z, leave indexes wide. X names the free record, which is not yet marked active.
00:DB01   8  16   RTL
```

### 00:DD4A

Camera row allocation by family.

```asm
; Source    M   X   Instruction       Interpretation
00:DD4A  16  16   LDA ($18)
00:DD4C  16  16   AND #$000F        ; Use the low four type bits from the source event.
00:DD4F  16  16   ASL A
00:DD50  16  16   TAX               ; Type 1 has table displacement two.
00:DD51  16  16   JSL $00DA70       ; Dispatch into the family allocator. Both paths return byte A and word indexes.
```

### 00:DD55

Publish the admitted record with a positive active byte.

```asm
; Source    M   X   Instruction       Interpretation
00:DD55   8  16   BNE $00:DD95      ; A failed admission skips the claim. This is distinct from a failed child attempt after admission.
00:DD57   8  16   SEP #$20
00:DD59   8  16   PHB
00:DD5A   8  16   LDA #$7E
00:DD5C   8  16   PHA
00:DD5D   8  16   PLB
00:DD5E   8  16   LDA #$01
00:DD60   8  16   STA ($14)         ; Write one into the bank-$7E camera row status.
00:DD62   8  16   PLB
00:DD63   8  16   LDY #$0001
00:DD66   8  16   LDA ($18),Y
00:DD68   8  16   INY
00:DD69   8  16   STA $0008,X
00:DD6C   8  16   LDA ($18),Y
00:DD6E   8  16   INY
00:DD6F   8  16   STA $0009,X       ; Complete integer Y.
00:DD72   8  16   LDA ($18),Y
00:DD74   8  16   INY
00:DD75   8  16   STA $000A,X       ; Preserve the event ID.
00:DD78   8  16   LDA ($18),Y
00:DD7A   8  16   INY
00:DD7B   8  16   STA $000B,X       ; Preserve the original parameter.
00:DD7E   8  16   LDA ($18),Y
00:DD80   8  16   INY
00:DD81   8  16   STA $0005,X
00:DD84   8  16   LDA ($18),Y
00:DD86   8  16   AND #$1F          ; Retain the low 13 X bits across both copied bytes.
00:DD88   8  16   STA $0006,X
00:DD8B   8  16   INC $0000,X       ; Increment a zero header byte to one. The restricted pass will therefore skip this constructor.
00:DD8E   8  16   REP #$20
00:DD90  16  16   LDA $14
00:DD92  16  16   STA $000C,X       ; Store the camera link. Local retirement does not follow it.
```

### 00:DA70

Pool selector.

```asm
; Source    M   X   Instruction       Interpretation
00:DA70  16  16   REP #$30
00:DA72  16  16   JMP ($DA75,X)     ; Choose the allocator using the doubled type.
```

### 00:DA97

Parent pool allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97  16  16   REP #$30
00:DA99  16  16   LDX #$1818        ; The first candidate is $1818.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; Both header bytes must be zero.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Advance 32 bytes.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Stop at $1D18 exclusive.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; A nonzero result rejects admission.
00:DAB0   8  16   RTL
```

### 00:DB5C

Constructor teardown.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear active and main state.
00:DB60  16   8   STZ $02           ; Clear the two action bytes.
00:DB62  16   8   STZ $0E           ; Clear the visibility and flag pair. Keep the camera status untouched.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

### 05:9490

Child setup distinguishes the generated subtype.

```asm
; Source    M   X   Instruction       Interpretation
05:9490   8   8   JSL $00DA22       ; Initialize the ordinary enemy slot.
05:9494   8   8   LDA #$01
05:9496   8   8   STA $27           ; Seed child health at one.
05:9498   8   8   STA $26
05:949A   8   8   LDA #$30
05:949C   8   8   TSB $11
05:949E   8   8   STZ $12
05:94A0   8   8   STZ $2F
05:94A2   8   8   REP #$20
05:94A4  16   8   LDA #$D886
05:94A7  16   8   STA $20           ; Assign the bank-$06 descriptor.
05:94A9  16   8   SEP #$20
05:94AB   8   8   LDA #$02
05:94AD   8   8   STA $01
05:94AF   8   8   STZ $02           ; Default to the alarm-wait action.
05:94B1   8   8   LDA $0B
05:94B3   8   8   BPL $05:94B9      ; A positive or zero subtype retains that action.
05:94B5   8   8   LDA #$02
05:94B7   8   8   STA $02           ; A generated $80 subtype starts at action two, bypassing the $1F57 alarm gate.
05:94B9   8   8   RTL
```

## Sources

- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-actor-tiranos.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/05.xlevel`
- `docs/enemies/native/review/X2-BleckerSpotlight.md`

## Open questions

- The four ID $3C rows agree across the supplied ROM, placement inventory and X2 stage 05 events/native.json. The four origins had no direct authored entity in entities/entities.json. This does not exclude an indirect engine or script consumer.
- These schedules assume a single admitted record with no external mutation and count visits to its routine. Camera timing, pauses, competing allocations, slot reuse, foreground edits and in-game drawing have not been tested. Restricting the type 1 pass can delay the burst, and jumping past its initial X window can prevent activation.
- The destination actor has separate code for terrain and falling. Only the branch distinguishing a generated block from an alarm-driven block is traced here. No parent link, child link or explicit child +$03 clear is written by this constructor. The local release does not clear the camera row status. A subsequent scene rebuild can affect that status independently.
