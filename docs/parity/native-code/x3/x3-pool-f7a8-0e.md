# X3 — Ordinary Tornado Fang allocation, movement and contact

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Selection $10 indexes the ordinary player weapon table to obtain Tornado Fang $0E. The pool has no direct stage-placement family. Its allocator scans nine slots, while pairing reads bit 6 of only two peers in the first three and never tests their IDs. The first shot has eight movement updates, the paired actors have eighteen, and both enter acceleration on update 60. The terrain comparison uses the same negative word in both directions after integration. From rest the first leftward displacement is -32 subpixels, then stored VX becomes -768 or -1024. The next displacement is -800 or -1056. The rightward branch retains +32 then +64. During drilling, fifteen phase-six movement steps alternate with fourteen phase-eight reload steps. The sixteenth phase-six check starts acceleration on update 30. These ordinary cases match X3TornadoFangControl and its focused test expectations.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon D | +$00 | 1 | Bit 6 marks the first shot while its lifetime remains positive. A copied peer starts at one. | `80:DBA7`, `01:AA37`, `01:AA8F`, `01:AB41` |
| Weapon D | +$01 | 1 | Even stage offset. Both six and eight enter the same contact handler. Ten retires. | `01:A9F6`, `01:AA09`, `01:AC33`, `01:AB49` |
| Weapon D | +$02 | 1 | Even substate offset. Rows, wait, acceleration and two contact phases occupy zero through eight. | `01:AAB6`, `01:AAE7`, `01:AAF7`, `01:AC37`, `01:AC50` |
| Weapon D | +$03 | 1 | Zero-based row number, reset at launch and on every contact restart. Only the temporary offset at $0000 is scaled by five. | `01:AA0B`, `01:AB9D`, `01:AADE`, `01:AACF` |
| Weapon D | +$0A | 1 | Ordinary ID $0E local to the player weapon directory. | `80:DBFF`, `01:AA92`, `01:AA94` |
| Weapon D | +$0B | 1 | Zero is single, one is split, $81 is the mirrored peer, two is the contact path. The two low bits index a byte directory. | `01:AA24`, `01:AA99`, `01:AB97`, `01:ABAC`, `01:AC2F` |
| Weapon D | +$0E | 1 | Previous status after bit 7 was cleared by dispatch. Zero schedules deferred cleanup. | `80:DBFD`, `01:AB43`, `01:AB49` |
| Weapon D | +$11 | 1 | Player flags OR six. Bit 6 is read through V of word BIT at +$10. | `01:AA22`, `01:8CA7`, `01:AB1F` |
| Weapon D | +$1A | 2 | Signed horizontal velocity in 8.8 units. The terrain comparison follows movement. | `01:ABC0`, `02:D7EF`, `02:D793`, `01:AB29`, `01:AB33` |
| Weapon D | +$1C | 2 | Signed vertical velocity in 8.8 units. Reflection starts at +768 before the first subtraction of 16. | `01:ABCD`, `01:AC72`, `02:D7D9`, `02:D7A9` |
| Weapon D | +$1E | 1 | Signed amount subtracted from VY. Zero for ordinary acceleration and 16 for the arc. | `01:AB01`, `01:AC5E`, `02:D7C6` |
| Weapon D | +$1F | 1 | Signed amount subtracted from VX. Facing chooses +32 or -32. Reflection clears it. | `01:AAFF`, `01:AC5A`, `02:D7DC` |
| Weapon D | +$27 | 1 | Contact budget. The seventh stage-six or stage-eight dispatch schedules removal. | `01:AA13`, `01:AC1D`, `01:AC23` |
| Weapon D | +$30 | 1 | Contact countdown. Starts at sixteen and skips the decrement on offset-eight reloads. | `01:AA1B`, `01:AC2B`, `01:AAC5`, `01:AACB` |
| Weapon D | +$33 | 4 | Two adjacent contact words supply X and Y to the small effect. | `01:AC0A`, `01:AC0F` |
| Weapon D | +$37 | 1 | Total launch timer. Rows and the wait decrement it, so a single shot waits 52 updates and the split path waits 42 before the acceleration transition. | `01:AA44`, `01:AAD4`, `01:AAF1` |
| Weapon D | +$3A | 1 | Marker lifetime. The nonzero-to-zero transition clears active bit 6. | `01:AA40`, `01:AB37`, `01:AB3B`, `01:AB41` |
| Weapon D | +$3B | 1 | Duration of the current live row. The sentinel never writes it. | `01:ABD6`, `01:AADA` |
| Weapon D | +$3E | 2 | Signed terrain comparison word -768 or -1024 for both facings. | `01:AA6F`, `01:AB23`, `01:AB2D` |
| Low WRAM | $0A0D | 1 | Player weapon count, tested before pairing. A successful peer increments it. Stage ten decrements it. | `01:AB57`, `01:AA8A`, `01:AC7B` |
| Data bank $06 | $BA36 | 3 | Relative byte offsets $03, $0E and $1E lead to $BA39, $BA44 and $BA54. The mask also admits three, which reads the first duration as an offset. No normal producer of that value is identified. | `01:ABAC`, `01:ABAF`, `01:ABB3` |
| Data bank $06 | $BA36+offset+5*i | 5 | Duration, signed VX, signed VY. Rows run 4+4, 4+6+8 or 2 ticks. A sentinel has zero duration yet its following words are read, overlapping adjacent data. | `01:ABB9`, `01:ABC2`, `01:ABD1` |
| Data bank $06 | $B38B+(selection>>1)+offset | 1 | One ID byte. Selection $10 resolves to $0E with offset zero or $17 with offset $0B. Only the ordinary path is covered here. | `04:A53C`, `04:A53E`, `04:A542`, `04:A547` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7C4` | `3A F8` | `80` | `80:F83A` | `80:DC03` | Selector $0E doubles to $1C, indexing the program-bank word at $F7A8+$1C. |
| `01:A9FB` | `07 AA` | `01` | `01:AA07` | `01:A9F8` | Stage zero initializes the ordinary shot. |
| `01:A9FD` | `B6 AA` | `01` | `01:AAB6` | `01:A9F8` | Stage two selects a movement substate. |
| `01:A9FF` | `4A AC` | `01` | `01:AC4A` | `01:A9F8` | Stage four starts the reflected arc. |
| `01:AA01` | `1D AC` | `01` | `01:AC1D` | `01:A9F8` | Stage six shares this routine with stage eight. |
| `01:AA03` | `1D AC` | `01` | `01:AC1D` | `01:A9F8` | Stage eight shares this routine with stage six. |
| `01:AA05` | `79 AC` | `01` | `01:AC79` | `01:A9F8` | Stage ten decrements the active weapon count and releases the record. |
| `01:AABB` | `D4 AA` | `01` | `01:AAD4` | `01:AAB8` | Offset zero integrates the programmed movement. |
| `01:AABD` | `F1 AA` | `01` | `01:AAF1` | `01:AAB8` | Offset two waits for the acceleration phase. |
| `01:AABF` | `19 AB` | `01` | `01:AB19` | `01:AAB8` | Offset four applies acceleration. |
| `01:AAC1` | `C5 AA` | `01` | `01:AAC5` | `01:AAB8` | Offset six decrements the contact timer before a row update. |
| `01:AAC3` | `CB AA` | `01` | `01:AACB` | `01:AAB8` | Offset eight restarts the contact rows without decrementing that timer. |
| `80:DBAC` | `EF DB` | `80` | `80:DBEF` | `80:DBAB` | Enter the regular update pass. |
| `80:F83B` | `F6 A9 01` | encoded | `01:A9F6` | `80:F83A` | The long operand resolves to $01:A9F6. |
| `01:AA2B` | `99 8B 01` | encoded | `01:8B99` | `01:AA2A` | Project the launch origin. |
| `01:AA2F` | `54 AB` | `01` | `01:AB54` | `01:AA2E` | Recompute the parameter from counts and marker bits. |
| `01:AA3C` | `7F AA` | `01` | `01:AA7F` | `01:AA3B` | The caller ignores returned carry, keeping this shot if the extra allocation fails. |
| `01:AA85` | `C4 D8 02` | encoded | `02:D8C4` | `01:AA84` | Scan for a free player weapon record. |
| `01:ABBD` | `A4 8C 01` | encoded | `01:8CA4` | `01:ABBC` | Negate according to facing bit 6. |
| `01:AAD2` | `9B AB` | `01` | `01:AB9B` | `01:AAD1` | Load the first contact row. Fall through without decrementing +$30 on this path. |
| `01:AAD7` | `8E D7 02` | encoded | `02:D78E` | `01:AAD6` | Integrate once before testing the row. |
| `01:AAE1` | `9B AB` | `01` | `01:AB9B` | `01:AAE0` | Load the next pair and inspect carry. |
| `01:AAEC` | `67 B9 04` | encoded | `04:B967` | `01:AAEB` | Select script zero. |
| `01:AAFC` | `A4 8C 01` | encoded | `01:8CA4` | `01:AAFB` | Apply the facing adjustment to $20. |
| `01:AB0E` | `67 B9 04` | encoded | `04:B967` | `01:AB0D` | Select script one. |
| `01:AB14` | `2B 80 01` | encoded | `01:802B` | `01:AB13` | Issue request $44. |
| `01:AA47` | `9B AB` | `01` | `01:AB9B` | `01:AA46` | Load the first row based on the resulting parameter. |
| `01:AA50` | `67 B9 04` | encoded | `04:B967` | `01:AA4F` | Select script $0D. |
| `01:AA58` | `4F BE 04` | encoded | `04:BE4F` | `01:AA57` | Probe the environment after clearing +$29 and +$2A. |
| `01:AA7C` | `36 D6 02` | encoded | `02:D636` | `01:AA7B` | Submit the initial position with A still wide. |
| `01:AB1C` | `C2 D7 02` | encoded | `02:D7C2` | `01:AB1B` | Apply signed adjustments then integrate. The helper restores word A. |
| `01:AB4D` | `4A B9 04` | encoded | `04:B94A` | `01:AB4C` | Advance the script. |
| `01:AB51` | `36 D6 02` | encoded | `02:D636` | `01:AB50` | Submit the current position. |
| `01:AC26` | `E0 D6 04` | encoded | `04:D6E0` | `01:AC25` | Run the final response service before the later cleanup. |
| `01:AC3C` | `9B AB` | `01` | `01:AB9B` | `01:AC3B` | Load row zero. |
| `01:AC41` | `67 B9 04` | encoded | `04:B967` | `01:AC40` | Select script two. |
| `01:AC45` | `DC AB` | `01` | `01:ABDC` | `01:AC44` | Attempt a small effect. |
| `01:AC48` | `B6 AA` | `01` | `01:AAB6` | `01:AC47` | Re-enter the substate dispatcher immediately. |
| `01:ABE2` | `59 D8 02` | encoded | `02:D859` | `01:ABE1` | Allocate from the separate $1818 pool. |
| `01:AC18` | `2B 80 01` | encoded | `01:802B` | `01:AC17` | Issue request $45 only after allocation. |
| `01:AC57` | `67 B9 04` | encoded | `04:B967` | `01:AC56` | Select script three. |
| `01:AC77` | `B6 AA` | `01` | `01:AAB6` | `01:AC76` | Run offset four immediately, including its ordinary terrain comparison. |
| `01:AC7F` | `33 D9 02` | encoded | `02:D933` | `01:AC7E` | Clear the slot through the shared helper. |
| `04:A451` | `CA A4` | `04` | `04:A4CA` | `04:A450` | The preceding $02:D8C4 scan returned a free address in word X. Resolve the selected weapon. |
| `04:A45A` | `29 B8` | `04` | `04:B829` | `04:A459` | Call the firing setup service. |
| `04:A530` | `5A A5` | `04` | `04:A55A` | `04:A52F` | Call the shared energy and table-offset service unless bypassed. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB9F

Establish the player weapon slot layout.

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20
80:DBA1  16   8   LDA #$10D8        ; First slot is $10D8.
80:DBA4  16   8   TCD               ; D selects the current slot.
80:DBA5  16   8   SEP #$30          ; Force byte A and indexes.
80:DBA7   8   8   LDA $00
80:DBA9   8   8   BEQ $80:DBAE      ; Skip a zero active byte.
80:DBAB   8   8   JSR $DBEF         ; Enter the regular update pass.
80:DBAE   8   8   LDA $1F25
80:DBB1   8   8   BNE $80:DBDC      ; A nonzero loop flag diverts the continuation.
80:DBB3   8   8   REP #$21
80:DBB5  16   8   TDC
80:DBB6  16   8   ADC #$0040        ; Advance by $40.
80:DBB9  16   8   CMP #$1318        ; The $1318 exclusive limit gives nine physical slots.
80:DBBC  16   8   BCC $80:DBA4
80:DBBE  16   8   SEP #$30
80:DBC0   8   8   RTS
```

### 80:DBEF

Resolve the ordinary weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22           ; Save the previous integer X word.
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24           ; Save the previous integer Y word.
80:DBF9  16   8   SEP #$20          ; Narrow A to a byte. The alternate entry also joins here.
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Clear bit 7 of the previous status.
80:DBFF   8   8   LDA $0A           ; Read the weapon selector.
80:DC01   8   8   ASL A
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; Jump through the bank $80 program table using the doubled selector.
```

### 80:F83A

Bridge the indexed short call to the controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F83A   8   8   JSL $01A9F6       ; The long operand resolves to $01:A9F6.
80:F83E   8   8   RTS               ; Return to the slot loop after the controller returns long.
```

### 01:A9F6

Select a stage using an unscaled byte offset.

```asm
; Source    M   X   Instruction       Interpretation
01:A9F6   8   8   LDX $01           ; Read +$01 with byte X.
01:A9F8   8   8   JMP ($A9FB,X)     ; Six words at $01:A9FB..AA06. There is no local bounds check.
```

### 01:AAB6

Select one of five movement substates.

```asm
; Source    M   X   Instruction       Interpretation
01:AAB6   8   8   LDX $02           ; Load the secondary byte.
01:AAB8   8   8   JMP ($AABB,X)     ; Indirect jump through five consecutive program-bank words.
```

### 01:AA07

Initialize and distinguish a copied volley child.

```asm
; Source    M   X   Instruction       Interpretation
01:AA07   8   8   LDA #$02
01:AA09   8   8   STA $01           ; Set stage two. The code clears +$03, assuming +$02 is already zero.
01:AA0B   8   8   STZ $03
01:AA0D   8   8   LDA #$FF
01:AA0F   8   8   STA $10
01:AA11   8   8   LDA #$07
01:AA13   8   8   STA $27           ; Start the contact budget at seven.
01:AA15   8   8   STZ $18
01:AA17   8   8   LDA #$02
01:AA19   8   8   STA $12
01:AA1B   8   8   STZ $30           ; Clear the contact interval.
01:AA1D   8   8   LDA $09E9
01:AA20   8   8   ORA #$06
01:AA22   8   8   STA $11           ; Copy player flags with bits 1 and 2 set.
01:AA24   8   8   LDA $0B
01:AA26   8   8   CMP #$81
01:AA28   8   8   BEQ $01:AA3E      ; Parameter $81 bypasses origin setup, admission and child creation.
01:AA2A   8   8   JSL $018B99       ; Project the launch origin.
01:AA2E   8   8   JSR $AB54         ; Recompute the parameter from counts and marker bits.
01:AA31   8   8   LDA $0B
01:AA33   8   8   BNE $01:AA3B      ; A nonzero result requests the second slot.
01:AA35   8   8   LDA #$40
01:AA37   8   8   TSB $00           ; A first shot marks its own active byte with bit 6.
01:AA39   8   8   BRA $01:AA3E
```

### 01:AA3B

Request an additional actor for a split volley.

```asm
; Source    M   X   Instruction       Interpretation
01:AA3B   8   8   JSR $AA7F         ; The caller ignores returned carry, keeping this shot if the extra allocation fails.
```

### 01:AA7F

Copy the volley peer without recursing.

```asm
; Source    M   X   Instruction       Interpretation
01:AA7F   8   8   PHP
01:AA80   8   8   SEP #$20
01:AA82   8   8   REP #$10
01:AA84   8  16   JSL $02D8C4       ; Scan for a free player weapon record.
01:AA88   8  16   BNE $01:AAB3      ; A failed search skips all writes.
01:AA8A   8  16   INC $0A0D         ; Increment the player weapon count only after success.
01:AA8D   8  16   LDA #$01
01:AA8F   8  16   STA $0000,X       ; Activate with byte one, without setting the marker.
01:AA92   8  16   LDA $0A
01:AA94   8  16   STA $000A,X       ; Copy the current weapon selector.
01:AA97   8  16   LDA #$81
01:AA99   8  16   STA $000B,X       ; Set parameter $81 to suppress further creation and invert vertical rows.
01:AA9C   8  16   LDA $11
01:AA9E   8  16   STA $0011,X
01:AAA1   8  16   STZ $0001,X       ; Clear the main stage.
01:AAA4   8  16   REP #$20
01:AAA6  16  16   LDA $05
01:AAA8  16  16   STA $0005,X       ; Copy integer X.
01:AAAB  16  16   LDA $08
01:AAAD  16  16   STA $0008,X       ; Copy integer Y. No fractional bytes are written.
01:AAB0  16  16   PLP               ; Restore the calling widths.
```

### 01:AAB1

Signal successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
01:AAB1   8   8   CLC               ; Return carry clear.
01:AAB2   8   8   RTS
```

### 01:AAB3

Restore flags after allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
01:AAB3   8  16   PLP               ; The scan returned byte A and word indexes.
```

### 01:AAB4

Signal failed allocation.

```asm
; Source    M   X   Instruction       Interpretation
01:AAB4   8   8   SEC               ; Return carry set with the original widths.
01:AAB5   8   8   RTS
```

### 02:D8C4

Compare the allocation range with the smaller admission scan.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8  16   REP #$30
02:D8C6  16  16   LDX #$10D8        ; Scan records beginning at $10D8.
02:D8C9  16  16   LDA $0000,X
02:D8CC  16  16   BEQ $02:D8C1      ; A zero first word selects success.
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040        ; Stride $40.
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318        ; All nine physical slots are eligible.
02:D8D7  16  16   BCC $02:D8C9
02:D8D9  16  16   SEP #$20
02:D8DB   8  16   LDA #$01          ; A failed search returns one and Z clear.
02:D8DD   8  16   RTL
```

### 02:D8C1

Keep the free address in X.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z, retaining word X.
02:D8C3   8  16   RTL
```

### 01:AB54

Select two comparison slots using the current direct page.

```asm
; Source    M   X   Instruction       Interpretation
01:AB54   8   8   PHP
01:AB55   8   8   SEP #$20
01:AB57   8   8   LDA $0A0D         ; Read the existing weapon count.
01:AB5A   8   8   CMP #$03
01:AB5C   8   8   BPL $01:AB91      ; Skip the marker scan if bit 7 of the byte difference count minus three is clear. For ordinary counts 3..9 this forces a first-shot parameter.
01:AB5E   8   8   REP #$30
01:AB60  16  16   TDC
01:AB61  16  16   CMP #$1158
01:AB64  16  16   BEQ $01:AB7B      ; D=$1158 selects slots zero and one.
01:AB66  16  16   CMP #$1118
01:AB69  16  16   BEQ $01:AB73      ; D=$1118 selects slots zero and two.
01:AB6B  16  16   LDX #$0040        ; Any other D selects slots one and two.
01:AB6E  16  16   LDY #$0080
01:AB71  16  16   BRA $01:AB81
```

### 01:AB73

Exclude the second slot.

```asm
; Source    M   X   Instruction       Interpretation
01:AB73  16  16   LDX #$0000
01:AB76  16  16   LDY #$0080        ; Compare the first and third slots.
01:AB79  16  16   BRA $01:AB81
```

### 01:AB7B

Exclude the third slot.

```asm
; Source    M   X   Instruction       Interpretation
01:AB7B  16  16   LDX #$0000
01:AB7E  16  16   LDY #$0040        ; Compare the first and second slots.
```

### 01:AB81

Test only the two selected marker bits.

```asm
; Source    M   X   Instruction       Interpretation
01:AB81  16  16   SEP #$20
01:AB83   8  16   LDA $10D8,X       ; Read the active byte at $10D8 plus X.
01:AB86   8  16   BIT #$40
01:AB88   8  16   BNE $01:AB95      ; Bit 6 alone is sufficient. There is no comparison against ID $0E.
01:AB8A   8  16   LDA $10D8,Y       ; Read the second active byte at $10D8 plus Y.
01:AB8D   8  16   BIT #$40
01:AB8F   8  16   BNE $01:AB95
01:AB91   8  16   STZ $0B           ; Without a marker or when count skips the tests, set parameter zero. The count shortcut enters with byte indexes.
01:AB93   8  16   PLP               ; Restore saved widths.
```

### 01:AB94

Return without a paired shot.

```asm
; Source    M   X   Instruction       Interpretation
01:AB94   8   8   RTS               ; The caller reads +$0B.
```

### 01:AB95

Record a paired request.

```asm
; Source    M   X   Instruction       Interpretation
01:AB95   8  16   LDA #$01
01:AB97   8  16   STA $0B           ; Set parameter one when a marker is present.
01:AB99   8  16   PLP               ; Restore status.
```

### 01:AB9A

Return to the allocation decision.

```asm
; Source    M   X   Instruction       Interpretation
01:AB9A   8   8   RTS               ; The caller tests the nonzero parameter.
```

### 01:AB9B

Index and apply a five-byte motion row.

```asm
; Source    M   X   Instruction       Interpretation
01:AB9B   8   8   SEP #$30
01:AB9D   8   8   LDA $03           ; Read the unscaled row number from the weapon.
01:AB9F   8   8   ASL A
01:ABA0   8   8   ASL A
01:ABA1   8   8   CLC
01:ABA2   8   8   ADC $03           ; Multiply +$03 by five with byte arithmetic.
01:ABA4   8   8   STA $0000         ; Save only the temporary byte displacement in scratch RAM.
01:ABA7   8   8   STZ $0001
01:ABAA   8   8   LDA $0B
01:ABAC   8   8   AND #$03          ; Use the low two parameter bits as a directory index.
01:ABAE   8   8   TAX
01:ABAF   8   8   LDA $BA36,X       ; Read a relative byte offset, not a banked pointer.
01:ABB2   8   8   CLC
01:ABB3   8   8   ADC $0000         ; Add the row displacement modulo 256.
01:ABB6   8   8   TAX
01:ABB7   8   8   REP #$20
01:ABB9  16   8   LDA $BA37,X       ; Read the signed horizontal word after the duration.
01:ABBC  16   8   JSL $018CA4       ; Negate according to facing bit 6.
01:ABC0  16   8   STA $1A           ; Store the adjusted horizontal velocity.
01:ABC2  16   8   LDA $BA39,X       ; Read the vertical component.
01:ABC5  16   8   BIT $0A           ; Word BIT at +$0A tests parameter bit 7 through N.
01:ABC7  16   8   BPL $01:ABCD
01:ABC9  16   8   EOR #$FFFF        ; Negate Y for the mirrored child.
01:ABCC  16   8   INC A
01:ABCD  16   8   STA $1C
01:ABCF  16   8   SEP #$20
01:ABD1   8   8   LDA $BA36,X       ; Load the duration after writing both velocities.
01:ABD4   8   8   BEQ $01:ABDA      ; A zero duration skips timer reload even though both velocities were written.
01:ABD6   8   8   STA $3B
01:ABD8   8   8   CLC               ; A live row returns carry clear.
01:ABD9   8   8   RTS
```

### 01:ABDA

Report a zero-duration sentinel.

```asm
; Source    M   X   Instruction       Interpretation
01:ABDA   8   8   SEC               ; Carry set ends this motion sequence.
01:ABDB   8   8   RTS
```

### 01:AAC5

Check the contact counter before integrating.

```asm
; Source    M   X   Instruction       Interpretation
01:AAC5   8   8   DEC $30
01:AAC7   8   8   BNE $01:AAD4      ; If nonzero after decrement, run the common row step.
01:AAC9   8   8   BRA $01:AAF5      ; At zero, enter acceleration setup directly.
```

### 01:AACB

Restart the contact motion sequence.

```asm
; Source    M   X   Instruction       Interpretation
01:AACB   8   8   DEC $02
01:AACD   8   8   DEC $02           ; Decrement offset eight twice to six.
01:AACF   8   8   STZ $03           ; Reset the row index.
01:AAD1   8   8   JSR $AB9B         ; Load the first contact row. Fall through without decrementing +$30 on this path.
```

### 01:AAD4

Advance the current row and act on expiration.

```asm
; Source    M   X   Instruction       Interpretation
01:AAD4   8   8   DEC $37           ; Decrement the overall timer even on a contact row.
01:AAD6   8   8   JSL $02D78E       ; Integrate once before testing the row.
01:AADA   8   8   DEC $3B
01:AADC   8   8   BNE $01:AAEF      ; A remaining count skips the row switch.
01:AADE   8   8   INC $03           ; Advance the row index.
01:AAE0   8   8   JSR $AB9B         ; Load the next pair and inspect carry.
01:AAE3   8   8   BCC $01:AAEF      ; Carry clear keeps the current offset.
01:AAE5   8   8   INC $02
01:AAE7   8   8   INC $02           ; A sentinel advances zero to two or six to eight.
01:AAE9   8   8   LDA #$00
01:AAEB   8   8   JSL $04B967       ; Select script zero.
01:AAEF   8   8   BRA $01:AB35      ; Jump to the marker and visibility checks.
```

### 01:AAF1

Wait for overall expiry, then prepare acceleration.

```asm
; Source    M   X   Instruction       Interpretation
01:AAF1   8   8   DEC $37
01:AAF3   8   8   BNE $01:AB17      ; Nonzero remaining time skips both movement and acceleration setup.
01:AAF5   8   8   LDA #$04
01:AAF7   8   8   STA $02           ; Select secondary offset four.
01:AAF9   8   8   LDA #$20
01:AAFB   8   8   JSL $018CA4       ; Apply the facing adjustment to $20.
01:AAFF   8   8   STA $1F           ; Keep the low byte for the signed horizontal acceleration operand.
01:AB01   8   8   STZ $1E           ; Zero the vertical adjustment.
01:AB03   8   8   STZ $1A
01:AB05   8   8   STZ $1B
01:AB07   8   8   STZ $1C
01:AB09   8   8   STZ $1D           ; Finish clearing both velocities.
01:AB0B   8   8   LDA #$01
01:AB0D   8   8   JSL $04B967       ; Select script one.
01:AB11   8   8   LDA #$44
01:AB13   8   8   JSL $01802B       ; Issue request $44.
01:AB17   8   8   BRA $01:AB35      ; No integration occurs on this transition.
```

### 01:AA3E

Seed two independent timers and choose a signed terrain word.

```asm
; Source    M   X   Instruction       Interpretation
01:AA3E   8   8   LDA #$3C
01:AA40   8   8   STA $3A           ; Initialize marker lifetime to 60 updates.
01:AA42   8   8   LDA #$3C
01:AA44   8   8   STA $37           ; Initialize the overall motion timer independently to 60.
01:AA46   8   8   JSR $AB9B         ; Load the first row based on the resulting parameter.
01:AA49   8   8   LDA #$13
01:AA4B   8   8   STA $16
01:AA4D   8   8   LDA #$0D
01:AA4F   8   8   JSL $04B967       ; Select script $0D.
01:AA53   8   8   STZ $29
01:AA55   8   8   STZ $2A
01:AA57   8   8   JSL $04BE4F       ; Probe the environment after clearing +$29 and +$2A.
01:AA5B   8   8   CMP #$0D
01:AA5D   8   8   BEQ $01:AA6A      ; Code $0D selects the alternate terrain word.
01:AA5F   8   8   CMP #$0E
01:AA61   8   8   BEQ $01:AA6A      ; Code $0E selects the same alternate.
01:AA63   8   8   REP #$20
01:AA65  16   8   LDA #$FD00        ; All other results load -768.
01:AA68  16   8   BRA $01:AA6F
```

### 01:AA6A

Handle the two alternate results.

```asm
; Source    M   X   Instruction       Interpretation
01:AA6A   8   8   REP #$20
01:AA6C  16   8   LDA #$FC00        ; Use -1024 in 8.8 units.
```

### 01:AA6F

Install the negative comparison word and submit.

```asm
; Source    M   X   Instruction       Interpretation
01:AA6F  16   8   STA $3E           ; Store the same negative value for either facing.
01:AA71  16   8   LDA #$BA32
01:AA74  16   8   STA $20           ; Record low word $BA32.
01:AA76  16   8   LDA #$E5A5
01:AA79  16   8   STA $31           ; Record low word $E5A5.
01:AA7B  16   8   JML $02D636       ; Submit the initial position with A still wide.
```

### 01:AB19

Integrate before applying the clear-facing branch.

```asm
; Source    M   X   Instruction       Interpretation
01:AB19   8   8   REP #$20
01:AB1B  16   8   JSL $02D7C2       ; Apply signed adjustments then integrate. The helper restores word A.
01:AB1F  16   8   BIT $10           ; Word BIT sets V from bit 6 of +$11.
01:AB21  16   8   BVS $01:AB2D
01:AB23  16   8   LDA $3E
01:AB25  16   8   CMP $1A           ; Set N from the wrapped 16-bit subtraction of VX from the terrain word.
01:AB27  16   8   BPL $01:AB35      ; With facing clear, keep VX when N is clear.
01:AB29  16   8   STA $1A           ; When N is set, overwrite the stored VX after the position change.
01:AB2B  16   8   BRA $01:AB35
```

### 01:AB2D

Invert the N test for the set-facing branch.

```asm
; Source    M   X   Instruction       Interpretation
01:AB2D  16   8   LDA $3E
01:AB2F  16   8   CMP $1A
01:AB31  16   8   BMI $01:AB35      ; Keep the integrated VX if N is set.
01:AB33  16   8   STA $1A           ; Otherwise replace VX with the same negative terrain word.
```

### 01:AB35

Age the marker before testing previous submission status.

```asm
; Source    M   X   Instruction       Interpretation
01:AB35  16   8   SEP #$20          ; All paths restore byte A. Waiting paths may already have byte A.
01:AB37   8   8   LDA $3A
01:AB39   8   8   BEQ $01:AB43      ; Do not underflow a zero marker lifetime.
01:AB3B   8   8   DEC $3A
01:AB3D   8   8   BNE $01:AB43
01:AB3F   8   8   LDA #$40
01:AB41   8   8   TRB $00           ; Clear bit 6 only on the nonzero-to-zero transition.
01:AB43   8   8   LDA $0E           ; Test the surviving bits of the previous submission byte.
01:AB45   8   8   BNE $01:AB4C
01:AB47   8   8   LDA #$0A
01:AB49   8   8   STA $01           ; A zero schedules stage ten. Actual clearing waits for the next dispatch.
01:AB4B   8   8   RTL
```

### 01:AB4C

Process a surviving actor after movement.

```asm
; Source    M   X   Instruction       Interpretation
01:AB4C   8   8   JSL $04B94A       ; Advance the script.
01:AB50   8   8   JML $02D636       ; Submit the current position.
```

### 01:AC1D

Consume one contact for either damage response stage.

```asm
; Source    M   X   Instruction       Interpretation
01:AC1D   8   8   DEC $27
01:AC1F   8   8   BNE $01:AC29      ; Six nonterminal contacts are available from an initial count of seven.
01:AC21   8   8   LDA #$0A
01:AC23   8   8   STA $01           ; At zero schedule stage ten.
01:AC25   8   8   JML $04D6E0       ; Run the final response service before the later cleanup.
```

### 01:AC29

Start contact movement in the same update.

```asm
; Source    M   X   Instruction       Interpretation
01:AC29   8   8   LDA #$10
01:AC2B   8   8   STA $30           ; The 16-count interval decrements only at offset six.
01:AC2D   8   8   LDA #$02
01:AC2F   8   8   STA $0B           ; Use parameter two for the contact rows.
01:AC31   8   8   LDA #$02
01:AC33   8   8   STA $01           ; Restore active stage two.
01:AC35   8   8   LDA #$06
01:AC37   8   8   STA $02           ; Select offset six.
01:AC39   8   8   STZ $03
01:AC3B   8   8   JSR $AB9B         ; Load row zero.
01:AC3E   8   8   LDA #$02
01:AC40   8   8   JSL $04B967       ; Select script two.
01:AC44   8   8   JSR $ABDC         ; Attempt a small effect.
01:AC47   8   8   JMP $AAB6         ; Re-enter the substate dispatcher immediately.
```

### 01:ABDC

Emit contact debris only if a small record is available.

```asm
; Source    M   X   Instruction       Interpretation
01:ABDC   8   8   PHP
01:ABDD   8   8   SEP #$20
01:ABDF   8   8   REP #$10
01:ABE1   8  16   JSL $02D859       ; Allocate from the separate $1818 pool.
01:ABE5   8  16   BNE $01:AC1B      ; Failure skips all child writes and the final request. It reaches PLP with byte A.
01:ABE7   8  16   LDA #$88
01:ABE9   8  16   STA $0000,X
01:ABEC   8  16   LDA #$10
01:ABEE   8  16   STA $000A,X       ; Set effect ID $10.
01:ABF1   8  16   LDA #$0B
01:ABF3   8  16   STA $000B,X       ; Use parameter $0B.
01:ABF6   8  16   LDA $11
01:ABF8   8  16   EOR #$40          ; Invert bit 6 of the copied flags.
01:ABFA   8  16   STA $0011,X
01:ABFD   8  16   STZ $0001,X
01:AC00   8  16   STZ $0002,X
01:AC03   8  16   LDA $18
01:AC05   8  16   STA $0018,X
01:AC08   8  16   REP #$20
01:AC0A  16  16   LDA $33
01:AC0C  16  16   STA $0005,X       ; Use contact X from +$33.
01:AC0F  16  16   LDA $35
01:AC11  16  16   STA $0008,X       ; Use contact Y from +$35.
01:AC14  16  16   LDA #$0045
01:AC17  16  16   JSL $01802B       ; Issue request $45 only after allocation.
01:AC1B  16  16   PLP               ; Restore status on both paths.
```

### 01:AC1C

Return from the debris attempt.

```asm
; Source    M   X   Instruction       Interpretation
01:AC1C   8   8   RTS               ; The caller proceeds to movement on either result.
```

### 01:AC4A

Convert a reflected shot to an arc.

```asm
; Source    M   X   Instruction       Interpretation
01:AC4A   8   8   LDA #$02
01:AC4C   8   8   STA $01           ; Return to active stage two.
01:AC4E   8   8   LDA #$04
01:AC50   8   8   STA $02           ; Use the same offset four as the accelerated shot.
01:AC52   8   8   STZ $03
01:AC54   8   8   LDA #$03
01:AC56   8   8   JSL $04B967       ; Select script three.
01:AC5A   8   8   STZ $1F           ; Clear the horizontal adjustment.
01:AC5C   8   8   LDA #$10
01:AC5E   8   8   STA $1E           ; Set the vertical adjustment to 16.
01:AC60   8   8   REP #$20
01:AC62  16   8   LDA $1A
01:AC64  16   8   LSR A
01:AC65  16   8   BIT #$4000        ; Recover the prior sign from bit 14 after shifting.
01:AC68  16   8   BEQ $01:AC6D
01:AC6A  16   8   ORA #$8000
01:AC6D  16   8   STA $1A           ; Store a signed horizontal half rounded down.
01:AC6F  16   8   LDA #$0300
01:AC72  16   8   STA $1C           ; Set VY to +768, positive upward.
01:AC74  16   8   SEP #$20
01:AC76   8   8   JMP $AAB6         ; Run offset four immediately, including its ordinary terrain comparison.
```

### 01:AC79

Release a scheduled shot.

```asm
; Source    M   X   Instruction       Interpretation
01:AC79   8   8   STZ $0B           ; Clear the variant.
01:AC7B   8   8   DEC $0A0D         ; Decrement the byte count.
01:AC7E   8   8   JML $02D933       ; Clear the slot through the shared helper.
```

### 02:D933

Describe the partial slot clear.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear active and stage.
02:D937  16   8   STZ $02           ; Clear substate and row.
02:D939  16   8   STZ $0E           ; Clear submission flags.
02:D93B  16   8   STZ $2C           ; Clear the word at +$2C. Other payload bytes can survive.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 01:8CA4

Resolve the facing sign with word BIT.

```asm
; Source    M   X   Instruction       Interpretation
01:8CA4  16   8   PHP               ; Save status. The acceleration caller arrives in byte mode while the row loader arrives in word mode.
01:8CA5  16   8   REP #$20
01:8CA7  16   8   BIT $10           ; Read bit 6 of +$11 through V.
01:8CA9  16   8   BVC $01:8CB1      ; Clear V leaves the component unchanged.
01:8CAB  16   8   EOR #$FFFF
01:8CAE  16   8   INC A             ; Set V negates the word modulo 65536.
01:8CAF  16   8   PLP               ; Restore caller widths.
```

### 01:8CB0

Return the negated component.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB0  16   8   RTL               ; Only the low byte is consumed for acceleration.
```

### 01:8CB1

Restore status on a clear facing bit.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB1  16   8   PLP               ; No negation takes place.
```

### 01:8CB2

Return the unchanged component.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB2  16   8   RTL               ; The row caller consumes the whole word.
```

### 02:D7C2

Subtract the two signed adjustment bytes before motion.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C2  16   8   PHP
02:D7C3  16   8   REP #$20
02:D7C5  16   8   SEC
02:D7C6  16   8   LDA $1E
02:D7C8  16   8   AND #$00FF        ; Keep only +$1E.
02:D7CB  16   8   BIT #$0080
02:D7CE  16   8   BEQ $02:D7D3
02:D7D0  16   8   ORA #$FF00        ; Sign-extend the low byte.
02:D7D3  16   8   SBC $1C
02:D7D5  16   8   EOR #$FFFF
02:D7D8  16   8   INC A
02:D7D9  16   8   STA $1C           ; Negating adjustment minus VY gives VY minus adjustment.
02:D7DB  16   8   SEC
02:D7DC  16   8   LDA $1F
02:D7DE  16   8   AND #$00FF        ; Mask the second word to +$1F.
02:D7E1  16   8   BIT #$0080
02:D7E4  16   8   BEQ $02:D7E9
02:D7E6  16   8   ORA #$FF00
02:D7E9  16   8   SBC $1A
02:D7EB  16   8   EOR #$FFFF
02:D7EE  16   8   INC A
02:D7EF  16   8   STA $1A           ; Apply the same subtraction to VX.
02:D7F1  16   8   BRA $02:D78F      ; Join the integrator after its status push.
```

### 02:D78E

Integrate 8.8 velocities into 24-bit positions.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP               ; Regular movement enters in byte mode and pushes status.
02:D78F   8   8   REP #$21          ; Acceleration enters here in word mode with status already saved.
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A           ; Add VX starting at the fractional X byte.
02:D795  16   8   STA $04
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06           ; Include sign extension and carry in X high.
02:D7A2   8   8   STA $06
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract VY from Y, so positive means upward.
02:D7AB  16   8   STA $07
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Complete the signed subtraction into Y high.
02:D7BE   8   8   STA $09
02:D7C0   8   8   PLP               ; Restore status, preserving the caller-specific accumulator width.
```

### 02:D7C1

Return after integrating.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1  16   8   RTL               ; The acceleration case returns with word A, the row case with byte A.
```

### 04:A450

Check a player firing caller after the allocator succeeds.

```asm
; Source    M   X   Instruction       Interpretation
04:A450   8  16   JSR $A4CA         ; The preceding $02:D8C4 scan returned a free address in word X. Resolve the selected weapon.
04:A453   8  16   BEQ $04:A4C5      ; Reject a zero result before activation.
04:A455   8  16   INC A
04:A456   8  16   STA $1F1E         ; Store the returned selector plus one for a later lookup.
04:A459   8  16   JSR $B829         ; Call the firing setup service.
```

### 04:A474

Activate the regular slot and initialize its parameter.

```asm
; Source    M   X   Instruction       Interpretation
04:A474   8  16   INC $35           ; Increment the player count at D+$35.
04:A476   8  16   INC $0000,X       ; Activate the allocated slot.
04:A479   8  16   STZ $0018,X
04:A47C   8  16   LDA $59
04:A47E   8  16   BEQ $04:A485
04:A480   8  16   LDA $A9
04:A482   8  16   STA $0018,X
04:A485   8  16   LDY #$0000        ; Begin with word Y zero.
04:A488   8  16   LDA $33
04:A48A   8  16   BNE $04:A48E      ; A nonzero selection skips the default buster subtype.
04:A48C   8  16   LDY $B6
04:A48E   8  16   TYA
04:A48F   8  16   STA $000B,X       ; For selection $10, initialize +$0B to zero.
```

### 04:A4CA

Observe the initial fire-kind gate for selection $10.

```asm
; Source    M   X   Instruction       Interpretation
04:A4CA   8  16   LDA $59
04:A4CC   8  16   BEQ $04:A4F7      ; Kind zero reaches the directory setup.
04:A4CE   8  16   CMP #$01
04:A4D0   8  16   BEQ $04:A4F7      ; Kind one does as well.
04:A4D2   8  16   LDA $33
04:A4D4   8  16   BEQ $04:A4F7
04:A4D6   8  16   CMP #$04
04:A4D8   8  16   BEQ $04:A4F0
04:A4DA   8  16   CMP #$10
04:A4DC   8  16   BEQ $04:A4F0      ; For other kinds, selection $10 returns zero here.
04:A4DE   8  16   CMP #$06
04:A4E0   8  16   BEQ $04:A4F3
04:A4E2   8  16   CMP #$12
04:A4E4   8  16   BEQ $04:A4F3
04:A4E6   8  16   LDA $35
04:A4E8   8  16   BNE $04:A4F0
04:A4EA   8  16   LDA $7D
04:A4EC   8  16   ORA $AA
04:A4EE   8  16   BEQ $04:A4F7
04:A4F0   8  16   LDA #$00
04:A4F2   8  16   RTS
```

### 04:A4F7

Resolve the ordinary firing selection through the shared directory.

```asm
; Source    M   X   Instruction       Interpretation
04:A4F7   8  16   TXY               ; Retain the available slot in Y across lookup.
04:A4F8   8  16   LDA $B6
04:A4FA   8  16   ASL A
04:A4FB   8  16   ASL A
04:A4FC   8  16   STA $0006
04:A4FF   8  16   LDA $59
04:A501   8  16   LSR A
04:A502   8  16   CLC
04:A503   8  16   ADC $0006
04:A506   8  16   TAX
04:A507   8  16   LDA $B336,X
04:A50A   8  16   STA $000A,Y       ; Seed the preliminary ID.
04:A50D   8  16   BNE $04:A51C
04:A50F   8  16   LDA $55
04:A511   8  16   BEQ $04:A51C
04:A513   8  16   LDA $63
04:A515   8  16   BNE $04:A51C
04:A517   8  16   LDA #$06
04:A519   8  16   STA $000A,Y
04:A51C   8  16   LDA #$00
04:A51E   8  16   STA $0012,Y
04:A521   8  16   LDA $33
04:A523   8  16   BEQ $04:A54A      ; A selected weapon continues to the override path.
04:A525   8  16   SEP #$20
04:A527   8  16   LDA $AC
04:A529   8  16   BIT #$08
04:A52B   8  16   BNE $04:A534
04:A52D   8  16   LDA $59
04:A52F   8  16   JSR $A55A         ; Call the shared energy and table-offset service unless bypassed.
04:A532   8  16   BCS $04:A553      ; Carry set skips the selected-weapon write.
04:A534   8  16   LDA $33
04:A536   8  16   CMP #$12
04:A538   8  16   BEQ $04:A54A
04:A53A   8  16   LDA $33
04:A53C   8  16   LSR A             ; Halve the selection byte.
04:A53D   8  16   CLC
04:A53E   8  16   ADC $0004         ; Add the directory offset from absolute scratch.
04:A541   8  16   TAX
04:A542   8  16   LDA $B38B,X       ; For selection $10 and offset zero, $06:B393 contains $0E.
04:A545   8  16   BMI $04:A553      ; Negative directory entries bypass the store.
04:A547   8  16   STA $000A,Y       ; Install $0E in the allocated weapon record.
04:A54A   8  16   LDA #$00
04:A54C   8  16   STA $0012,Y
04:A54F   8  16   LDA $000A,Y
04:A552   8  16   TYX               ; Return the slot address in X.
04:A553   8  16   SEP #$20
04:A555   8  16   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `docs/parity/x3-tornado-fang/README.md`
- `docs/parity/x3-tornado-fang/source.json`
- `XSharp/Engine/Players/X3TornadoFangControl.cs`
- `XSharp/Engine/NativeTornadoFang.cs`
- `XSharp.Tests/X3TornadoFangTests.cs`

## Open questions

- A reflected actor re-enters the ordinary comparison at $01:AB1F. In X3TornadoFangControl.Accelerate the reflected case skips that comparison. If bit 6 is clear, terrain is $FD00 and the halved VX is -256, native code integrates -256 and stores -768, while the host retains -256. The native arithmetic half also rounds odd negative inputs down, whereas C# division truncates toward zero. Which such inputs reach reflection from individual receivers is unverified.
- NativeTornadoFang.cs uses a typed active list. Native marker checks are address-specific and the extra allocation can fail after a split variant is already selected. Mixed-slot occupancy and update ordering require runtime comparison.
- DBR $06 for the motion and ID tables follows the project profile and matching local data. This trace does not establish every receiver transition, the charged controller or runtime parity.
