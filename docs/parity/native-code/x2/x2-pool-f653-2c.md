# X2 — Linked Rideroid effects and terminal marker timing

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. None of the thirteen primary ROM streams or the supplied placement inventory contains a type 1 ID $2C row. The Rideroid paths at $03:9885 and $03:9AB8 create it dynamically through $03:8BD1. The child initializes on one visit without sampling the parent. Every later visit copies the linked integer coordinates before testing its own sequence end flag. Selector $12 reaches that flag after two advance calls and $13 after twenty. Local release occurs on the following visit, after one more coordinate copy and without consuming the terminal countdown. The ordinary camera route queues the address of this child record when there is capacity. Link copying and sequence advancement do not depend on visibility.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Caller record at D | +$10 | 1 | Bit 6 gates the mounted hit path. | `03:9878`, `03:987A` |
| Caller record at D | +$33 | 1 | Owner facing combined with +$11 when constructing the effect. | `03:9881`, `03:8BEF` |
| Type 1 effect record, 32 bytes | +$01 | 1 | Initialization flag. Zero enters setup, any nonzero value follows the owner. | `01:F139`, `01:F13D` |
| Type 1 effect record, 32 bytes | +$05 | 2 | Integer X copied on every linked follow visit, including release. | `01:F15B`, `01:F15E` |
| Type 1 effect record, 32 bytes | +$08 | 2 | Integer Y copied under the same condition. | `01:F160`, `01:F163` |
| Type 1 effect record, 32 bytes | +$0A | 1 | Type 1 ID $2C in the $F653 directory. | `03:8BDF`, `80:D018`, `80:D03F` |
| Type 1 effect record, 32 bytes | +$0B | 1 | Selector $12 or $13 at the verified calls. Used without a local bounds check. | `03:8BE5`, `01:F14F` |
| Type 1 effect record, 32 bytes | +$0C | 2 | Nullable owner record address. The supplied producer writes its own direct-page base. | `03:8BF7`, `01:F157`, `01:F159` |
| Type 1 effect record, 32 bytes | +$0E | 1 | Visibility status. A camera miss clears the byte, while a hit writes $81 before attempting insertion. | `00:D87B`, `00:D882` |
| Type 1 effect record, 32 bytes | +$0F | 1 | End flag in bit 7, tested before every advance. The general loop branch is bypassed by local expiration. | `01:F167`, `01:F169`, `08:C6CD` |
| Type 1 effect record, 32 bytes | +$11 | 1 | Attributes sampled from the owner once and filtered through $71. | `03:8BF1`, `01:F149` |
| Type 1 effect record, 32 bytes | +$12 | 1 | Byte displacement four in the visibility queue table. | `03:8BEA`, `00:D886` |
| Type 1 effect record, 32 bytes | +$13 | 1 | Current countdown in dispatched ticks. An end flag overrides this count on the following visit. | `08:C677`, `08:C6C7` |
| Type 1 effect record, 32 bytes | +$14 | 2 | Pointer to the current control step in bank $2F. | `08:C6A9`, `08:C6C1`, `08:C681` |
| Type 1 effect record, 32 bytes | +$16 | 1 | Group $1E selects a three-byte directory entry. | `01:F14D`, `08:C697` |
| Absolute low RAM mirror | +$00EB | 1 | Used queue entries. Capacity is 32 pointers. | `00:D8DA`, `00:D8DF`, `00:D8EB` |
| Absolute low RAM mirror | +$07C0 | 64 | Little-endian two-byte actor addresses. Address insertion happens only in range and below capacity. | `00:D8E2`, `00:D8E6` |
| Selector directory $2F:D1E0 | +$24 | 2 | Relative $0149 at $2F:D204 resolves to $2F:D329. First duration 2, then a terminal flag with duration 16. The child releases on its third follow visit. | `03:9AB8`, `08:C6BD`, `08:C6BF`, `01:F169` |
| Selector directory $2F:D1E0 | +$26 | 2 | Relative $0151 at $2F:D206 resolves to $2F:D331. Nine nonterminal steps total 20 ticks. The final duration of 24 is not consumed. Release is on follow visit 21. | `03:9885`, `08:C6BD`, `08:C6BF`, `01:F169` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6AB` | `B3 F7` | `80` | `80:F7B3` | `80:D01C` | Ordinary type 1 selector at $F653 + $58. |
| `80:F6AB` | `B3 F7` | `80` | `80:F7B3` | `80:D043` | Same selector under the negative-status filter. The standard producer sets status one. |
| `80:F7B4` | `39 F1 01` | encoded | `01:F139` | `80:F7B3` | Long operand of the linked effect bridge. |
| `03:9886` | `D1 8B` | `03` | `03:8BD1` | `03:9885` | Mounted hit request using $13. |
| `03:9AB9` | `D1 8B` | `03` | `03:8BD1` | `03:9AB8` | Companion request using $12. |
| `03:8BD5` | `97 DA 00` | encoded | `00:DA97` | `03:8BD4` | Shared type 1 allocator. |
| `01:F152` | `90 C6 08` | encoded | `08:C690` | `01:F151` | Start the selected control sequence. |
| `01:F16C` | `5C DB 00` | encoded | `00:DB5C` | `01:F16B` | Local release. |
| `01:F170` | `73 C6 08` | encoded | `08:C673` | `01:F16F` | Tick the current step. |
| `01:F174` | `59 D8 00` | encoded | `00:D859` | `01:F173` | Process visibility after each advance. |
| `2F:A05A` | `E0 D1 2F` | encoded | `2F:D1E0` | `08:C6A5` | Directory entry $1E at $2F:A000 + 3 * $1E. The word read and $08:C6AD bank read form one long address. |
| `00:D893` | `DA D8` | `00` | `00:D8DA` | `00:D88C` | Queue handler at displacement four. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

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

### 80:F7B3

Type 1 bridge for local ID $2C.

```asm
; Source    M   X   Instruction       Interpretation
80:F7B3   8   8   JSL $01F139       ; Enter the two-path controller in bank $01.
80:F7B7   8   8   RTS
```

### 03:9874

Rideroid mounted reaction caller.

```asm
; Source    M   X   Instruction       Interpretation
03:9874   8   8   LDA #$0E
03:9876   8   8   TRB $11           ; Clear owner attribute bits 1..3 before requesting the effect.
03:9878   8   8   BIT $10
03:987A   8   8   BVC $03:98A9      ; A clear mounted bit skips this branch.
03:987C   8   8   LDA $1F2D
03:987F   8   8   STA $3A           ; Save the hit direction.
03:9881   8   8   STA $33           ; Copy it into the facing field used by the request.
03:9883   8   8   LDA #$13
03:9885   8   8   JSR $8BD1         ; Parameter $13 requests the longer sequence.
```

### 03:9AB2

Second Rideroid caller.

```asm
; Source    M   X   Instruction       Interpretation
03:9AB2   8   8   LDA #$08
03:9AB4   8   8   STA $2F           ; Write eight to the owner motion field.
03:9AB6   8   8   LDA #$12
03:9AB8   8   8   JSR $8BD1         ; Pass selector $12 to the same effect producer.
03:9ABB   8   8   LDA #$03
03:9ABD   8   8   JSL $08C690       ; The owner initializes its own sequence 3 regardless of allocation outcome.
```

### 03:8BD1

Reserve an effect slot.

```asm
; Source    M   X   Instruction       Interpretation
03:8BD1   8   8   STA $0000         ; Remember the requested selector outside the caller direct page.
03:8BD4   8   8   JSL $00DA97       ; The type 1 allocator returns byte A and 16-bit indexes on either outcome.
```

### 03:8BD8

Populate the linked effect without a coordinate copy.

```asm
; Source    M   X   Instruction       Interpretation
03:8BD8   8  16   BNE $03:8BFC      ; Z clear skips all child writes. The routine itself has no retry or substitute allocation.
03:8BDA   8  16   INC $0000,X       ; Mark the candidate active by incrementing its zero header byte.
03:8BDD   8  16   LDA #$2C
03:8BDF   8  16   STA $000A,X       ; Set ID $2C.
03:8BE2   8  16   LDA $0000
03:8BE5   8  16   STA $000B,X       ; Copy the saved selector verbatim.
03:8BE8   8  16   LDA #$04
03:8BEA   8  16   STA $0012,X       ; Select visibility queue offset four.
03:8BED   8  16   LDA $11
03:8BEF   8  16   ORA $33
03:8BF1   8  16   STA $0011,X       ; Combine the owner attributes and facing at creation only.
03:8BF4   8  16   REP #$20          ; Use a word store for the owner pointer.
03:8BF6  16  16   TDC
03:8BF7  16  16   STA $000C,X       ; TDC supplied the direct-page address of the caller.
03:8BFA  16  16   SEP #$20
03:8BFC   8  16   SEP #$10          ; Both paths restore narrow indexes before RTS.
03:8BFE   8   8   RTS
```

### 00:DA97

Type 1 first-free scan.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30          ; Widen A and indexes.
00:DA99  16  16   LDX #$1818        ; Start at $1818.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; Check both leading bytes for zero.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Advance 32 bytes.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Stop below $1D18 exclusive.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Full pool returns one, with Z clear and wide indexes.
00:DAB0   8  16   RTL
```

### 00:DAFF

First free record found.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and narrow A. Preserve the 16-bit X address.
00:DB01   8  16   RTL
```

### 01:F139

Initialize once, with no owner or camera test.

```asm
; Source    M   X   Instruction       Interpretation
01:F139   8   8   LDA $01
01:F13B   8   8   BNE $01:F155      ; Any nonzero lifecycle byte takes the follow path.
01:F13D   8   8   INC $01           ; Increment the initial zero to one. This is a flag, not a jump-table offset.
01:F13F   8   8   LDA $7F8225
01:F143   8   8   STA $18           ; Store the page byte from the fixed long address.
01:F145   8   8   LDA $11
01:F147   8   8   AND #$71
01:F149   8   8   STA $11           ; Retain attribute bits 0, 4, 5 and 6.
01:F14B   8   8   LDA #$1E
01:F14D   8   8   STA $16           ; Select group $1E.
01:F14F   8   8   LDA $0B           ; Pass the unmasked producer parameter.
01:F151   8   8   JML $08C690       ; Tail-call sequence initialization and return to the bridge without processing visibility.
```

### 01:F155

Follow integer coordinates, then test the previous sequence marker.

```asm
; Source    M   X   Instruction       Interpretation
01:F155   8   8   REP #$30          ; Use word A and indexes.
01:F157  16  16   LDX $0C           ; Read the owner address in the low RAM mirror.
01:F159  16  16   BEQ $01:F165      ; A zero link leaves the existing position untouched. There is no check of the linked active byte or ID.
01:F15B  16  16   LDA $0005,X
01:F15E  16  16   STA $05           ; Copy owner integer X to child +$05.
01:F160  16  16   LDA $0008,X
01:F163  16  16   STA $08           ; Copy integer Y. Neither fraction is changed.
01:F165  16  16   SEP #$30          ; Return to byte mode.
01:F167   8   8   LDA $0F
01:F169   8   8   BPL $01:F16F      ; Only a nonnegative flag byte permits another advance.
01:F16B   8   8   JML $00DB5C       ; Bit 7 releases locally without treating the owner pointer as a camera link.
```

### 01:F16F

Advance before testing visibility.

```asm
; Source    M   X   Instruction       Interpretation
01:F16F   8   8   JSL $08C673       ; An advance that loads a terminal marker is still followed by the camera route.
01:F173   8   8   JML $00D859       ; Tail-call visibility for the just-updated child.
```

### 08:C690

Resolve the selector through the animation control directory.

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP               ; Save caller widths.
08:C691   8   8   PHB
08:C692   8   8   REP #$30          ; Widen both accumulator and indexes.
08:C694  16  16   STA $000E         ; Save the selector, later masked to its low byte.
08:C697  16  16   LDA $16
08:C699  16  16   AND #$00FF
08:C69C  16  16   STA $000C         ; Store the zero-extended group.
08:C69F  16  16   ASL A
08:C6A0  16  16   CLC
08:C6A1  16  16   ADC $000C         ; Compute three bytes per group.
08:C6A4  16  16   TAX
08:C6A5  16  16   LDA $2FA000,X     ; Group $1E uses the word at $2F:A05A.
08:C6A9  16  16   STA $14           ; Store the table address as an intermediate pointer.
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X     ; Read the third byte of the same entry as the bank.
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB               ; Use that bank for relative selector reads.
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E
08:C6B8  16  16   AND #$00FF
08:C6BB  16  16   ASL A             ; The masked selector doubles without carry out.
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y       ; Read a relative word at table + 2 * selector.
08:C6BF  16  16   ADC $14           ; Add the table base. The selected sequence begins at the low word of the sum.
```

### 08:C673

Shared tick path for this effect.

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP
08:C674   8   8   PHB
08:C675   8   8   SEP #$30
08:C677   8   8   DEC $13           ; Decrement the current byte duration.
08:C679   8   8   BNE $08:C6D8      ; If nonzero, return via bank and status restoration.
08:C67B   8   8   LDA #$2F
08:C67D   8   8   PHA
08:C67E   8   8   PLB               ; Use the control stream bank $2F.
08:C67F   8   8   REP #$21          ; Widen A, clear carry and retain byte indexes.
08:C681  16   8   LDA $14
08:C683  16   8   ADC #$0003        ; Each step occupies three bytes.
08:C686  16   8   LDY $0F
08:C688  16   8   BPL $08:C6C1      ; A nonterminal step loads its successor directly. The effect exits before reentering with a terminal flag.
08:C68A  16   8   STA $14
08:C68C  16   8   ADC ($14)
08:C68E  16   8   BRA $08:C6C1      ; The general helper can also follow a loop displacement for other callers.
```

### 08:C6C1

Common control-step loader.

```asm
; Source    M   X   Instruction       Interpretation
08:C6C1  16  16   STA $14           ; Store the next pointer. Initialization arrives with word indexes and ordinary ticks with byte indexes.
08:C6C3  16  16   SEP #$30          ; Normalize both widths immediately.
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13           ; Reload duration even for a terminal step.
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; Copy the byte of flags that the next effect visit tests.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17           ; Save the next pose index.
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17           ; Mark the pose pending.
08:C6D8   8   8   PLB               ; Restore the original data bank.
08:C6D9   8   8   PLP               ; Restore caller status.
```

### 08:C6DA

Return in the widths used by this child.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; RTL also serves the initial tail call.
```

### 00:D859

Visibility gate for an updated effect.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; The wrapped comparison keeps relative X in [-32,288).
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; The Y test keeps [-16,240).
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; A miss clears +$0E but does not release this slot.
00:D87D   8   8   RTL
```

### 00:D87E

Select the interior queue.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Set visibility byte $81.
00:D884   8   8   SEP #$30          ; Force narrow A and indexes.
00:D886   8   8   LDX $12
00:D888   8   8   BPL $00:D88C      ; The producer supplied nonnegative offset four.
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Offset four selects the word at $00:D893.
```

### 00:D8DA

Queue the effect address.

```asm
; Source    M   X   Instruction       Interpretation
00:D8DA   8   8   LDA $00EB
00:D8DD   8   8   CMP #$20
00:D8DF   8   8   BCS $00:D8EE      ; A count of 32 or more skips the write without killing the child.
00:D8E1   8   8   ASL A
00:D8E2   8   8   TAX               ; Double the record count for a two-byte address.
00:D8E3   8   8   REP #$20
00:D8E5  16   8   TDC
00:D8E6  16   8   STA $07C0,X       ; Insert the direct-page pointer at $07C0 + 2 * count.
00:D8E9  16   8   SEP #$20
00:D8EB   8   8   INC $00EB         ; Increment the queue count only after insertion.
00:D8EE   8   8   RTL
```

### 00:DB5C

Local expiration.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear the active and lifecycle bytes together.
00:DB60  16   8   STZ $02           ; Clear the two subordinate bytes.
00:DB62  16   8   STZ $0E           ; Clear visibility and flags. No write through the former owner address.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

## Sources

- `docs/parity/native-code/x2/x2-actor-rideroid-g.md`
- `docs/enemies/native/review/X2-RideroidG.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-actor-fishern.md`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidG.cs`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidGMotion.cs`
- `docs/parity/native-code/x2/x2-actor-tiranos.md`

## Open questions

- Static control and timer analysis only. The counts assume uninterrupted child dispatch and unchanged sequence data. Paused scheduling, allocation failure and additional writers can change elapsed frames. No rendering or gameplay comparison was performed.
- The linked effect checks only whether +$0C is zero. A retired or reused owner can therefore supply other coordinates. No observation confirms that reuse occurs within these short lifetimes. Other producers may use different parameters.
- The reviewed RideroidG and RideroidGMotion classes do not expose this linked slot request. Evidence for the independent projectile $21 does not establish this effect. The hostile projectile numbered $2C in the Fishern review belongs to the different $FA37 table.
