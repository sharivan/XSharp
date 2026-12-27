# X2 — Cancel selected task headers with a seven-bit mask

Four verified bank-zero JSR sites call $00:81BD with M8/X8. At D = 0 the helper clears the status and delay word at $0030 + $10 times each selected bit index, from zero through six. Menu setup uses $1E for slots one through four, death uses $04 for slot two, room transfer uses $20 for slot five and the terminal intermediate phase uses $08 for slot three. The entry and stack words remain intact. P is restored, X returns as $70 and the full incoming accumulator is shifted right seven places. None of these callers consumes a success flag.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Task at D+$30+$10*i, i = 0..6 | +$00 | 1 | Status. Zero skips, one starts on the initial stack, two is suspended and three records dispatch. The final slot treats any value above one as resumable. | `00:810A`, `00:812E`, `00:813D`, `00:814C`, `00:815B`, `00:81A8`, `00:81C6` |
| Task at D+$30+$10*i, i = 0..6 | +$01 | 1 | Delay. Status two in slots zero through five decrements this byte before testing. Both cancellation variants zero it with the status. | `00:8114`, `00:8177`, `00:8198`, `00:81B9`, `00:81C6` |
| Task at D+$30+$10*i, i = 0..6 | +$02 | 2 | Fresh bank-zero entry address. Mask cancellation leaves this word intact. | `00:81A3`, `00:8145` |
| Task at D+$30+$10*i, i = 0..6 | +$04 | 2 | Suspended S after PHX, PHY and PHP. Mask cancellation leaves the saved stack word intact. | `00:8150`, `00:817A`, `00:819B` |
| Task at D+$30+$10*i, i = 0..6 | +$06 | 2 | Initial S restored on the next status-one dispatch. Independent of the saved S word. | `00:8091`, `00:813F`, `00:8142`, `00:8144` |
| ROM bank $06 | $8067 | 14 | Seven initial stack words. Adjacent ROM words are two bytes apart while the task headers are sixteen bytes apart. | `00:808E`, `00:8091` |
| System direct page | $A0 | 1 | Current task byte displacement. Cancellation ignores this byte. Completion and suspension use it. | `00:8139`, `00:8148`, `00:8159`, `00:8175`, `00:8193` |
| Low WRAM | $09CB | 1 | Pass counter advanced after the scheduler wait succeeds. | `00:8105` |
| Low WRAM | $09CE | 1 | Nonzero starts a pass. Cleared before the special final slot and again on normal scan termination. | `00:8100`, `00:8125`, `00:812B`, `00:8186` |
| System direct page | $0030 | 2 | Bit zero. Startup registers $81D7. None of these four callers selects this record. | `00:81C6`, `00:80A7`, `00:80AA` |
| System direct page | $0040 | 2 | Bit one. The menu clears the first auxiliary header, used for example by $AD38. | `00:81C6`, `00:AD2D`, `00:AD30`, `00:9056` |
| System direct page | $0050 | 2 | Bit two. Menu and death reset this slot. $B101 and $93A8 are different possible task addresses. | `00:81C6`, `00:B0F6`, `00:B0F9`, `2A:C01D`, `00:9056`, `00:99A7` |
| System direct page | $0060 | 2 | Bit three. The opening single clear, menu mask and intermediate terminal mask all reach this header. | `00:81C6`, `00:9038`, `00:9056`, `00:ABB8`, `00:EA28` |
| System direct page | $0070 | 2 | Bit four. Both menu and room transfer have paths that cancel this slot. | `00:81C6`, `00:903D`, `00:9056`, `00:9D12`, `00:864A`, `00:865C` |
| System direct page | $0080 | 2 | Bit five. Room setup clears it. Checkpoint nine can post a fresh $9371 entry later. | `00:81C6`, `00:9C24`, `00:9CE4` |
| System direct page | $0090 | 2 | Bit six. The final header is addressable but unselected by these callers. | `00:81C6`, `00:812E`, `00:B250` |
| System direct page | $39 | 1 | Menu phase in the first task record working area. Remains separate from the header word. | `00:902E`, `00:9043`, `00:9050` |
| System direct page | $B4 | 1 | Transition control. The low nibble gates the single slot-four cleanup. | `00:8621`, `00:8632`, `00:863C`, `00:9CFF` |
| System direct page | $D1 | 1 | Mode offset. Four selects stage processing and $0A selects the no-lives path. | `00:96AE`, `00:99B4`, `00:99E1` |
| System direct page | $D2 | 1 | Phase offset. Six selects death handling and $0E selects room transfer. | `00:9785`, `00:99B6`, `00:9D09` |
| System direct page | $D3 | 1 | Room-transfer nested offset, separate from the scheduler displacement. | `00:9C0B`, `00:9C18`, `00:9D0B` |
| System direct page | $D6 | 1 | Death delay decremented before the life decision. | `00:9986` |
| Low WRAM | $1FB3 | 1 | Spare count tested only after mask $04 has already run. | `00:99AA`, `00:99AF` |
| Low WRAM | $1FAD | 1 | Stage used to qualify a new slot-five task and copied from the intermediate record on the terminal route. | `00:99BD`, `00:9CCF`, `00:ABC1` |
| Low WRAM | $1FB4 | 1 | Checkpoint one on a stage $0C retry. Checkpoint nine qualifies for the extra registration. | `00:99C6`, `00:9CD6` |
| Intermediate record at $0D18 | +$33 | 1 | Completion byte set after D has been switched back from zero. | `00:ABC9` |
| Intermediate record at $0D18 | +$36 | 1 | Stage code read after mask $08. This address is $0D4E, independent of the scheduler initial stack word at $0036. | `00:ABBF` |
| System direct page | $38 | 1 | Outer opening mode. Offset two dispatches the menu. | `00:8815`, `00:881D` |
| Intermediate record at $0D18 | +$01 | 1 | Nested phase. Offset $0E reaches the explicit direct-page switch and terminal cancellation. | `00:A7B3`, `00:A7C4`, `00:A7C6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:81B2` | `A0 81` | `00` | `00:81A0` | `00:81B1` | Near registration inside the long wrapper. |
| `00:80A8` | `D7 81` | `00` | `00:81D7` | `00:80A7` | Immediate initial task entry word for offset zero. |
| `00:80AB` | `A0 81` | `00` | `00:81A0` | `00:80AA` | Reset invokes the registration service with M16/X8. |
| `00:9039` | `B6 81` | `00` | `00:81B6` | `00:9038` | Direct clear of slot three. |
| `00:903E` | `B6 81` | `00` | `00:81B6` | `00:903D` | Direct clear of slot four. |
| `00:9048` | `4E 90` | `00` | `00:904E` | `00:9045` | Menu phase $00. |
| `00:904A` | `54 91` | `00` | `00:9154` | `00:9045` | Menu phase $02. |
| `00:904C` | `BC 91` | `00` | `00:91BC` | `00:9045` | Menu phase $04. |
| `00:9C10` | `16 9C` | `00` | `00:9C16` | `00:9C0D` | Room transfer subphase $00. |
| `00:9C12` | `82 9C` | `00` | `00:9C82` | `00:9C0D` | Room transfer subphase $02. |
| `00:9C14` | `EF 9C` | `00` | `00:9CEF` | `00:9C0D` | Room transfer subphase $04. |
| `00:9D13` | `B6 81` | `00` | `00:81B6` | `00:9D12` | Tail transfer to the single-slot word clear. |
| `00:9057` | `BD 81` | `00` | `00:81BD` | `00:9056` | Bank-zero JSR with mask $1E, clearing status and delay at $0040, $0050, $0060, $0070. |
| `00:99A8` | `BD 81` | `00` | `00:81BD` | `00:99A7` | Bank-zero JSR with mask $04, clearing status and delay at $0050. |
| `00:9C25` | `BD 81` | `00` | `00:81BD` | `00:9C24` | Bank-zero JSR with mask $20, clearing status and delay at $0080. |
| `00:ABB9` | `BD 81` | `00` | `00:81BD` | `00:ABB8` | Bank-zero JSR with mask $08, clearing status and delay at $0060. |
| `00:864B` | `A0 81` | `00` | `00:81A0` | `00:864A` | Registration of $864D in slot four. |
| `00:865D` | `A0 81` | `00` | `00:81A0` | `00:865C` | Registration of $865F in slot four. |
| `00:9CED` | `41 86` | `00` | `00:8641` | `00:9CEC` | Room transfer selects the first slot-four registration. |
| `00:AD29` | `38 AD` | `00` | `00:AD38` | `00:AD28` | Immediate target word for slot 1. |
| `00:AD31` | `A0 81` | `00` | `00:81A0` | `00:AD30` | Register the target in slot 1. |
| `00:B0F2` | `01 B1` | `00` | `00:B101` | `00:B0F1` | Immediate target word for slot 2. |
| `00:B0FA` | `A0 81` | `00` | `00:81A0` | `00:B0F9` | Register the target in slot 2. |
| `00:EA2C` | `B3 E6` | `00` | `00:E6B3` | `00:EA2B` | Immediate target word for slot 3. |
| `00:EA2F` | `A0 81` | `00` | `00:81A0` | `00:EA2E` | Register the target in slot 3. |
| `00:B24C` | `5E B2` | `00` | `00:B25E` | `00:B24B` | Immediate target word for slot 6. |
| `00:B251` | `A0 81` | `00` | `00:81A0` | `00:B250` | Register the target in slot 6. |
| `00:9CE5` | `AC 81 00` | encoded | `00:81AC` | `00:9CE4` | Long registration call including the target bank byte. |
| `2A:C01E` | `AC 81 00` | encoded | `00:81AC` | `2A:C01D` | Long registration call including the target bank byte. |
| `00:96B3` | `BF 96` | `00` | `00:96BF` | `00:96B0` | Stage manager mode $00. |
| `00:96B5` | `F5 96` | `00` | `00:96F5` | `00:96B0` | Stage manager mode $02. |
| `00:96B7` | `85 97` | `00` | `00:9785` | `00:96B0` | Stage manager mode $04. |
| `00:96B9` | `16 9D` | `00` | `00:9D16` | `00:96B0` | Stage manager mode $06. |
| `00:96BB` | `19 9D` | `00` | `00:9D19` | `00:96B0` | Stage manager mode $08. |
| `00:96BD` | `1A 9D` | `00` | `00:9D1A` | `00:96B0` | Stage manager mode $0A. |
| `00:978A` | `9A 97` | `00` | `00:979A` | `00:9787` | Stage phase $00. |
| `00:978C` | `4F 98` | `00` | `00:984F` | `00:9787` | Stage phase $02. |
| `00:978E` | `D6 98` | `00` | `00:98D6` | `00:9787` | Stage phase $04. |
| `00:9790` | `86 99` | `00` | `00:9986` | `00:9787` | Stage phase $06. |
| `00:9792` | `E8 99` | `00` | `00:99E8` | `00:9787` | Stage phase $08. |
| `00:9794` | `0D 9A` | `00` | `00:9A0D` | `00:9787` | Stage phase $0A. |
| `00:9796` | `19 9D` | `00` | `00:9D19` | `00:9787` | Stage phase $0C. |
| `00:9798` | `0B 9C` | `00` | `00:9C0B` | `00:9787` | Stage phase $0E. |
| `00:8827` | `74 88` | `00` | `00:8874` | `00:881F` | Opening mode $00. |
| `00:8829` | `43 90` | `00` | `00:9043` | `00:881F` | Opening mode $02. |
| `00:882B` | `2D 88` | `00` | `00:882D` | `00:881F` | Opening mode $04. |
| `00:914D` | `41 86` | `00` | `00:8641` | `00:914C` | Post a new slot-four task in the menu path. |
| `00:A7F3` | `03 A8` | `00` | `00:A803` | `00:A7C8` | Intermediate phase $00. |
| `00:A7F5` | `E8 A8` | `00` | `00:A8E8` | `00:A7C8` | Intermediate phase $02. |
| `00:A7F7` | `63 A9` | `00` | `00:A963` | `00:A7C8` | Intermediate phase $04. |
| `00:A7F9` | `F8 A9` | `00` | `00:A9F8` | `00:A7C8` | Intermediate phase $06. |
| `00:A7FB` | `16 AA` | `00` | `00:AA16` | `00:A7C8` | Intermediate phase $08. |
| `00:A7FD` | `1D AA` | `00` | `00:AA1D` | `00:A7C8` | Intermediate phase $0A. |
| `00:A7FF` | `8C AA` | `00` | `00:AA8C` | `00:A7C8` | Intermediate phase $0C. |
| `00:A801` | `A6 AB` | `00` | `00:ABA6` | `00:A7C8` | Intermediate phase $0E. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:81BD

Cancel selected task header words

```asm
; Source    M   X   Instruction       Interpretation
00:81BD   8   8   PHP               ; Save P including C and caller widths. All four JSR sites supply the mask in byte A.
00:81BE   8   8   REP #$30          ; Use word A and word indexes. The former B byte cannot affect the first seven outgoing bits.
00:81C0  16  16   LDX #$0000        ; Always begin at slot zero. X is a byte displacement from D+$30.
00:81C3  16  16   LSR A             ; Shift once per record, consuming low bit first.
00:81C4  16  16   BCC $00:81C8      ; A zero bit skips the entire store, leaving both bytes unchanged.
00:81C6  16  16   STZ $30,X         ; A set bit zeros the status and delay word together. Entry, saved S and initial S remain in place.
00:81C8  16  16   PHA               ; Save the remaining 16-bit mask while A computes the next X.
00:81C9  16  16   CLC               ; Discard the shifted bit before adding the record stride.
00:81CA  16  16   TXA
00:81CB  16  16   ADC #$0010        ; Step $10 bytes.
00:81CE  16  16   TAX
00:81CF  16  16   PLA               ; Recover the shifted mask.
00:81D0  16  16   CPX #$0070        ; Stop at $70 after testing offsets $00 through $60.
00:81D3  16  16   BCC $00:81C3      ; Repeat even when the remaining mask has become zero.
00:81D5  16  16   PLP               ; Restore incoming status, including carry. No result flag indicates how many records changed.
```

### 00:81D6

Return to the four byte-width callers

```asm
; Source    M   X   Instruction       Interpretation
00:81D6   8   8   RTS               ; A contains the original full accumulator logically shifted right seven times. X is $70, Y is unchanged and the caller stack is balanced.
```

### 00:81B6

Adjacent single-offset cancellation

```asm
; Source    M   X   Instruction       Interpretation
00:81B6   8   8   PHP
00:81B7   8   8   REP #$20          ; Force only the accumulator wide. X is supplied by the caller.
00:81B9  16   8   STZ $30,X         ; Clear one status and delay word without testing any mask.
00:81BB  16   8   PLP               ; Restore P.
```

### 00:81BC

Single-offset return

```asm
; Source    M   X   Instruction       Interpretation
00:81BC   8   8   RTS               ; Return without walking X or shifting the accumulator.
```

### 00:81A0

Register a bank-zero task

```asm
; Source    M   X   Instruction       Interpretation
00:81A0   8   8   PHP               ; A caller can already have M16 or can assemble a high byte with XBA under M8.
00:81A1   8   8   REP #$20
00:81A3  16   8   STA $32,X         ; Store the full entry word into the selected record before activating it.
00:81A5  16   8   LDA #$0101
00:81A8  16   8   STA $30,X         ; Write status one and delay one. The previous saved stack word is untouched.
00:81AA  16   8   PLP               ; Restore the supplied status and register widths.
```

### 00:81AB

Registration return

```asm
; Source    M   X   Instruction       Interpretation
00:81AB   8   8   RTS               ; Byte-A example for the long wrapper. A direct M16 caller also returns with M16.
```

### 00:81AC

Long registration wrapper

```asm
; Source    M   X   Instruction       Interpretation
00:81AC   8   8   PHD               ; Save the sender direct page. The example caller at $00:9CE4 uses M8/X8.
00:81AD   8   8   PEA $0000
00:81B0   8   8   PLD               ; Install D = 0 so the task word lands in the global scheduler records.
00:81B1   8   8   JSR $81A0         ; Post the full address in A at the X displacement.
00:81B4   8   8   PLD               ; Restore D. PLD refreshes N and Z.
00:81B5   8   8   RTL
```

### 00:8038

Reset selects the stack-table data bank

```asm
; Source    M   X   Instruction       Interpretation
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install DB $06 for absolute data reads.
00:803C   8   8   LDX #$0B
00:803E   8   8   LDA $8075,X
00:8041   8   8   STA $1FEF,X
00:8044   8   8   DEX
00:8045   8   8   BPL $00:803E      ; Finish the short startup loop.
00:8047   8   8   REP #$10          ; Widen the index for the following register stream.
00:8049   8  16   LDX #$8000
00:804C   8  16   LDA $0000,X
```

### 00:807A

Seed seven independent task stacks

```asm
; Source    M   X   Instruction       Interpretation
00:807A   8  16   REP #$30
00:807C  16  16   LDX #$1FDC
00:807F  16  16   STZ $00,X         ; Reset clears low RAM words with D zero.
00:8081  16  16   DEX
00:8082  16  16   DEX
00:8083  16  16   BPL $00:807F      ; Loop through the word at zero.
00:8085  16  16   LDX #$02FF
00:8088  16  16   TXS               ; Set the scheduler stack to $02FF.
00:8089  16  16   SEP #$10          ; Use byte X and Y with word A.
00:808B  16   8   LDX #$00
00:808D  16   8   TXY
00:808E  16   8   LDA $8067,Y       ; Read the next word from DB $06 at $8067 plus Y.
00:8091  16   8   STA $36,X         ; Write each initial stack top at record +$06. Tops are $013F through $02BF in $40 steps.
00:8093  16   8   INY
00:8094  16   8   INY
00:8095  16   8   TXA
00:8096  16   8   CLC
00:8097  16   8   ADC #$0010        ; Advance the destination by $10 for each two input bytes.
00:809A  16   8   TAX
00:809B  16   8   CPX #$70
00:809D  16   8   BNE $00:808E      ; Exactly seven records.
00:809F  16   8   LDA #$0D37
00:80A2  16   8   STA $09D6
00:80A5  16   8   LDX #$00          ; Select slot zero.
00:80A7  16   8   LDA #$81D7
00:80AA  16   8   JSR $81A0         ; Post the initial bank-zero task $81D7.
```

### 00:80F8

Scheduler tests the bytes changed by the mask

```asm
; Source    M   X   Instruction       Interpretation
00:80F8   8   8   REP #$10
00:80FA   8  16   LDX #$02FF
00:80FD   8  16   TXS               ; Reset the scheduler stack before polling.
00:80FE   8  16   SEP #$30          ; Force M8/X8 for the scan.
00:8100   8   8   LDA $09CE
00:8103   8   8   BEQ $00:8100      ; Only a nonzero request permits a pass.
00:8105   8   8   INC $09CB         ; Increment the scheduler count independently of logic updates.
00:8108   8   8   LDX #$00
00:810A   8   8   LDA $30,X
00:810C   8   8   CMP #$01
00:810E   8   8   BEQ $00:8139      ; Status one starts a fresh task.
00:8110   8   8   CMP #$02
00:8112   8   8   BNE $00:8118      ; For slots zero through five, skip any remaining status other than two. A cleared word therefore cannot resume.
00:8114   8   8   DEC $31,X         ; Status two predecrements the delay byte.
00:8116   8   8   BEQ $00:8148      ; A resulting zero resumes. Starting at zero wraps to $FF.
00:8118   8   8   TXA
00:8119   8   8   CLC
00:811A   8   8   ADC #$10
00:811C   8   8   TAX
00:811D   8   8   CPX #$60          ; Slot six uses separate rules.
00:811F   8   8   BEQ $00:812B
00:8121   8   8   CPX #$70
00:8123   8   8   BNE $00:810A      ; Once X reaches $70 leave the pass.
00:8125   8   8   STZ $09CE
00:8128   8   8   JMP $80F8
```

### 00:812B

Scheduler tests the bytes changed by the mask

```asm
; Source    M   X   Instruction       Interpretation
00:812B   8   8   STZ $09CE         ; Clear the request before inspecting the last slot.
00:812E   8   8   LDA $30,X
00:8130   8   8   CMP #$01
00:8132   8   8   BEQ $00:8139      ; Last-slot status one still takes the fresh path.
00:8134   8   8   BCS $00:8148      ; Every higher status resumes immediately, without testing its delay byte.
00:8136   8   8   JMP $80F8         ; Status zero returns to the wait loop.
```

### 00:8139

Fresh task dispatch

```asm
; Source    M   X   Instruction       Interpretation
00:8139   8   8   STX $A0           ; Record the current displacement for yield or completion.
00:813B   8   8   LDA #$03
00:813D   8   8   STA $30,X         ; Write running status three.
00:813F   8   8   LDA $37,X         ; Build the native stack address from the initial stack word.
00:8141   8   8   XBA
00:8142   8   8   LDA $36,X
00:8144   8   8   TCS               ; Load the full stack pointer despite byte A.
00:8145   8   8   JMP ($0032,X)     ; Jump through the WRAM word at $0032 + X with target program bank $00.
```

### 00:8148

Resume a suspended task

```asm
; Source    M   X   Instruction       Interpretation
00:8148   8   8   STX $A0
00:814A   8   8   LDA #$03
00:814C   8   8   STA $30,X         ; Write running status three.
00:814E   8   8   REP #$30
00:8150  16  16   LDA $34,X
00:8152  16  16   TCS               ; Use the saved stack from +$04.
00:8153  16  16   PLP               ; Restore task status before pulling the indexes.
```

### 00:8154

Resume with the saved register widths

```asm
; Source    M   X   Instruction       Interpretation
00:8154   8   8   PLY               ; Illustrated for byte indexes. A task that saved wide indexes pulls full words.
00:8155   8   8   PLX
00:8156   8   8   RTS               ; Consume the return address left by the task yield.
```

### 00:8157

Task completion path

```asm
; Source    M   X   Instruction       Interpretation
00:8157   8   8   SEP #$30
00:8159   8   8   LDX $A0           ; Recover the current displacement.
00:815B   8   8   STZ $30,X         ; Here STZ is a byte operation, so natural completion clears status alone.
00:815D   8   8   BRA $00:8118      ; Continue with the following record.
```

### 00:815F

Yield for one ordinary pass

```asm
; Source    M   X   Instruction       Interpretation
00:815F   8   8   PHX
00:8160   8   8   PHY
00:8161   8   8   PHP               ; Save the original status after the two indexes.
00:8162   8   8   REP #$20
00:8164  16   8   SEP #$10
00:8166  16   8   LDA #$0102        ; Load status two with a one-byte delay of one.
00:8169  16   8   BRA $00:8175      ; Join the common save path.
```

### 00:816B

Yield for an A-supplied delay

```asm
; Source    M   X   Instruction       Interpretation
00:816B   8   8   PHX
00:816C   8   8   PHY
00:816D   8   8   PHP
00:816E   8   8   SEP #$30          ; Save the input status first, then force narrow registers.
00:8170   8   8   XBA               ; Move the input low byte into the delay half of the word.
00:8171   8   8   LDA #$02
00:8173   8   8   REP #$20
00:8175  16   8   LDX $A0
00:8177  16   8   STA $30,X         ; Write status two and delay in one instruction.
00:8179  16   8   TSC
00:817A  16   8   STA $34,X         ; Save S below the pushed registers and P.
00:817C  16   8   SEP #$30
00:817E   8   8   BRA $00:8118      ; Continue scanning without unwinding the suspended task.
```

### 00:8180

Long delay wrapper

```asm
; Source    M   X   Instruction       Interpretation
00:8180   8   8   JSR $816B         ; Call the delay variant. Resumption returns here first.
00:8183   8   8   RTL               ; Return across banks.
```

### 00:8184

Conditional yield that restarts the scheduler

```asm
; Source    M   X   Instruction       Interpretation
00:8184   8   8   SEP #$20
00:8186   8   8   BIT $09CE
00:8189   8   8   BMI $00:818C      ; Only a negative request takes this path.
00:818B   8   8   RTS
```

### 00:818C

Conditional yield that restarts the scheduler

```asm
; Source    M   X   Instruction       Interpretation
00:818C   8   8   PHX
00:818D   8   8   PHY
00:818E   8   8   PHP
00:818F   8   8   REP #$20
00:8191  16   8   SEP #$10
00:8193  16   8   LDX $A0
00:8195  16   8   LDA #$0102
00:8198  16   8   STA $30,X         ; Record status two and delay one.
00:819A  16   8   TSC
00:819B  16   8   STA $34,X         ; Retain S for a later resume.
00:819D  16   8   JMP $80F8         ; Return to scheduler setup instead of continuing the current scan.
```

### 00:9021

Opening exit uses two single-slot clears

```asm
; Source    M   X   Instruction       Interpretation
00:9021   8   8   LDA $7F8400
00:9025   8   8   CMP #$04
00:9027   8   8   BEQ $00:902E      ; Value four proceeds to the exit directly.
00:9029   8   8   LDA $1F1C
00:902C   8   8   BEQ $00:8FDB      ; Otherwise remain in the earlier path until $1F1C is nonzero.
00:902E   8   8   STZ $39           ; Zero menu phase and local selection bytes.
00:9030   8   8   STZ $3A
00:9032   8   8   STZ $3B
00:9034   8   8   STZ $3C
00:9036   8   8   LDX #$30
00:9038   8   8   JSR $81B6         ; X = $30 is a displacement. Clear $0060..$0061.
00:903B   8   8   LDX #$40
00:903D   8   8   JSR $81B6         ; X = $40 clears $0070..$0071.
00:9040   8   8   JMP $8619         ; Tail-call the transition helper.
```

### 00:9043

Menu state dispatch

```asm
; Source    M   X   Instruction       Interpretation
00:9043   8   8   LDX $39
00:9045   8   8   JMP ($9048,X)     ; Offset zero selects the masked cancellation path.
```

### 00:904E

Menu setup mask $1E

```asm
; Source    M   X   Instruction       Interpretation
00:904E   8   8   LDA #$02
00:9050   8   8   STA $39           ; Queue phase two before clearing task headers.
00:9052   8   8   STZ $3C
00:9054   8   8   LDA #$1E
00:9056   8   8   JSR $81BD         ; Clear slots one through four at $0040, $0050, $0060 and $0070. Preserve slots zero, five and six.
00:9059   8   8   JSR $8619         ; Transition setup replaces X and does not inspect the shifted mask.
00:905C   8   8   LDY #$02
00:905E   8   8   JSR $84EF
00:9061   8   8   STZ $09D1
00:9064   8   8   LDX #$00          ; Explicitly load the first indexed reset argument.
00:9066   8   8   JSR $87AF
00:9069   8   8   LDX #$01
00:906B   8   8   JSR $87AF
```

### 00:9986

Death recovery mask $04

```asm
; Source    M   X   Instruction       Interpretation
00:9986   8   8   DEC $D6
00:9988   8   8   BEQ $00:999B      ; Expiry bypasses the remaining delay update.
00:998A   8   8   INC $09CC
00:998D   8   8   JSR $CE73
00:9990   8   8   JSR $DC50
00:9993   8   8   JSR $D25A
00:9996   8   8   LDA $1F1C
00:9999   8   8   BEQ $00:99E7      ; An early signal can take the same transition before the delay reaches zero.
00:999B   8   8   LDY #$04
00:999D   8   8   JSR $84EF         ; The transition service forces byte widths.
00:99A0   8   8   LDA #$F1
00:99A2   8   8   JSR $8507         ; The second service also returns byte widths.
00:99A5   8   8   LDA #$04
00:99A7   8   8   JSR $81BD         ; Clear $0050 and $0051 before either lives branch. This does not clear the task entry at $0052.
00:99AA   8   8   LDA $1FB3         ; Reload the spare count, replacing the mask result and Z.
00:99AD   8   8   BEQ $00:99DF      ; A zero count takes the alternate mode before decrement.
00:99AF   8   8   DEC $1FB3         ; Spend one life and select retry mode four.
00:99B2   8   8   LDA #$04
00:99B4   8   8   STA $D1
00:99B6   8   8   STZ $D2
00:99B8   8   8   STZ $D3
00:99BA   8   8   JSR $8619
00:99BD   8   8   LDA $1FAD
00:99C0   8   8   CMP #$0C
00:99C2   8   8   BNE $00:99C9      ; Only stage $0C forces checkpoint one.
00:99C4   8   8   LDA #$01
00:99C6   8   8   STA $1FB4
00:99C9   8   8   LDX #$00          ; Reload X explicitly for the two indexed resets.
00:99CB   8   8   JSR $87AF
00:99CE   8   8   LDX #$01
00:99D0   8   8   JSR $87AF
00:99D3   8   8   JSR $859D
00:99D6   8   8   JSR $DA55
00:99D9   8   8   JSR $87FC
00:99DC   8   8   JMP $86CD         ; Tail-call the remaining setup.
```

### 00:99DF

Zero spare lives after task cancellation

```asm
; Source    M   X   Instruction       Interpretation
00:99DF   8   8   LDA #$0A
00:99E1   8   8   STA $D1           ; Switch to mode $0A.
00:99E3   8   8   STZ $D2           ; Clear both nested selectors.
00:99E5   8   8   STZ $D3
00:99E7   8   8   RTS
```

### 00:9C0B

Room transfer nested dispatch

```asm
; Source    M   X   Instruction       Interpretation
00:9C0B   8   8   LDX $D3
00:9C0D   8   8   JMP ($9C10,X)     ; Only offset zero enters the mask $20 setup.
```

### 00:9C16

Room transfer mask $20

```asm
; Source    M   X   Instruction       Interpretation
00:9C16   8   8   LDA #$02
00:9C18   8   8   STA $D3           ; Queue camera travel.
00:9C1A   8   8   JSR $8619         ; The fade can suspend the current task before cancellation.
00:9C1D   8   8   LDA #$F1
00:9C1F   8   8   JSR $8507         ; The local request resets M and X to byte widths.
00:9C22   8   8   LDA #$20
00:9C24   8   8   JSR $81BD         ; Clear slot five at $0080..$0081. The previous address and S words are retained.
00:9C27   8   8   LDX #$00          ; Replace returned X with zero for indexed initialization.
00:9C29   8   8   JSR $87AF
00:9C2C   8   8   LDX #$01
00:9C2E   8   8   JSR $87AF
00:9C31   8   8   LDA $09FF
00:9C34   8   8   STA $7FBE00       ; Save player health separately.
00:9C38   8   8   JSR $859D
00:9C3B   8   8   JSR $DA55
00:9C3E   8   8   JSR $87FC
00:9C41   8   8   LDY #$20
00:9C43   8   8   JSR $AFB6
00:9C46   8   8   JSR $86CD
00:9C49   8   8   JSR $815F         ; Suspend for one ordinary pass.
```

### 00:9CCF

Later checkpoint-specific registration

```asm
; Source    M   X   Instruction       Interpretation
00:9CCF   8   8   LDA $1FAD
00:9CD2   8   8   CMP #$0C
00:9CD4   8   8   BNE $00:9CEC      ; Require stage $0C.
00:9CD6   8   8   LDA $1FB4
00:9CD9   8   8   CMP #$09
00:9CDB   8   8   BNE $00:9CEC      ; Only checkpoint nine takes the extra registration path.
00:9CDD   8   8   LDA #$93
00:9CDF   8   8   XBA               ; Place $93 in the hidden accumulator byte. The next byte forms $9371.
00:9CE0   8   8   LDA #$71
00:9CE2   8   8   LDX #$50
00:9CE4   8   8   JSL $0081AC       ; Repost slot five with entry $9371 after its earlier cancellation.
00:9CE8   8   8   JSL $01E31D
00:9CEC   8   8   JMP $8641         ; Both paths schedule the slot-four transition.
```

### 00:9CEF

Room transfer ends with a single-slot clear

```asm
; Source    M   X   Instruction       Interpretation
00:9CEF   8   8   PHP               ; Save P and D across other object passes.
00:9CF0   8   8   PHD
00:9CF1   8   8   JSR $D008
00:9CF4   8   8   JSR $DDDC
00:9CF7   8   8   JSR $DEDC
00:9CFA   8   8   PLD
00:9CFB   8   8   PLP               ; Restore byte widths for this caller.
```

### 00:9CFC

Room transfer ends with a single-slot clear

```asm
; Source    M   X   Instruction       Interpretation
00:9CFC   8   8   JSR $D25A
00:9CFF   8   8   LDA $B4
00:9D01   8   8   AND #$0F
00:9D03   8   8   CMP #$0F
00:9D05   8   8   BNE $00:9D15      ; Wait until the low brightness nibble equals $0F.
00:9D07   8   8   LDA #$04
00:9D09   8   8   STA $D2           ; Resume phase four with nested offset zero.
00:9D0B   8   8   STZ $D3
00:9D0D   8   8   INC $1F39
00:9D10   8   8   LDX #$40
00:9D12   8   8   JMP $81B6         ; X = $40 selects slot four by direct displacement. This JMP reuses the enclosing return.
```

### 00:9D15

Room transfer ends with a single-slot clear

```asm
; Source    M   X   Instruction       Interpretation
00:9D15   8   8   RTS               ; Return while waiting.
```

### 00:ABA6

Terminal intermediate sequence mask $08

```asm
; Source    M   X   Instruction       Interpretation
00:ABA6   8   8   LDY #$02
00:ABA8   8   8   JSR $84EF         ; Return with M8/X8 from the local request helper.
00:ABAB   8   8   PEA $0000
00:ABAE   8   8   PLD               ; Select direct page zero for the transition.
00:ABAF   8   8   JSR $8619
00:ABB2   8   8   PEA $0000
00:ABB5   8   8   PLD               ; Reassert page zero immediately before cancellation.
00:ABB6   8   8   LDA #$08
00:ABB8   8   8   JSR $81BD         ; Clear slot three at $0060..$0061. This slot can hold the task registered at $00:EA2E.
00:ABBB   8   8   PEA $0D18
00:ABBE   8   8   PLD               ; Switch D back to $0D18. The service itself has no direct-page save or switch.
00:ABBF   8   8   LDA $36           ; Reload +$36 of the intermediate record, discarding the shifted mask.
00:ABC1   8   8   STA $1FAD         ; Install the stage byte.
00:ABC4   8   8   STZ $0A54
00:ABC7   8   8   LDA #$01
00:ABC9   8   8   STA $33           ; Set record +$33 to one.
00:ABCB   8   8   RTS
```

### 00:84EF

First transition request width convention

```asm
; Source    M   X   Instruction       Interpretation
00:84EF   8   8   SEP #$30          ; Force M8 and X8 even before the shared local continuation.
00:84F1   8   8   LDA #$F6
00:84F3   8   8   BRA $00:850B      ; Join the service at $850B.
```

### 00:8507

Second transition request width convention

```asm
; Source    M   X   Instruction       Interpretation
00:8507   8   8   SEP #$30          ; Both the death and transfer paths pass $F1 through this byte-mode entry.
00:8509   8   8   LDY #$00
00:850B   8   8   LDX $09D3         ; The other request joins here with the same widths.
00:850E   8   8   STA $09A2,X
00:8511   8   8   TYA
00:8512   8   8   STA $09A3,X
00:8515   8   8   INX
00:8516   8   8   INX
00:8517   8   8   TXA
00:8518   8   8   AND #$1E
00:851A   8   8   STA $09D3
00:851D   8   8   RTS               ; Return without widening the registers. Both mask immediates following these calls are one byte.
```

### 00:8619

Transition surrounding the mask calls

```asm
; Source    M   X   Instruction       Interpretation
00:8619   8   8   SEP #$10
00:861B   8   8   LDX #$02          ; Set a two-pass delay and one-unit decrement.
00:861D   8   8   LDY #$01
00:861F   8   8   SEP #$30          ; Reassert byte widths after every resume.
00:8621   8   8   LDA $B4
00:8623   8   8   AND #$0F
00:8625   8   8   BEQ $00:863A      ; Low nibble zero reaches the final one-pass yield.
00:8627   8   8   STY $00
00:8629   8   8   LDA $B4
00:862B   8   8   SEC
00:862C   8   8   SBC $00
00:862E   8   8   BPL $00:8632
00:8630   8   8   LDA #$00
00:8632   8   8   STA $B4           ; Commit the adjusted value.
00:8634   8   8   TXA
00:8635   8   8   JSR $816B         ; Yield using the delay from X.
00:8638   8   8   BRA $00:861F
```

### 00:863A

Transition surrounding the mask calls

```asm
; Source    M   X   Instruction       Interpretation
00:863A   8   8   LDA #$80
00:863C   8   8   STA $B4
00:863E   8   8   JMP $815F         ; Use the final yield as a tail call. The return resumes the mask caller.
```

### 00:8641

Two registration variants for slot four

```asm
; Source    M   X   Instruction       Interpretation
00:8641   8   8   SEP #$30
00:8643   8   8   LDX #$40          ; This displacement places the header at $0070.
00:8645   8   8   LDA #$86
00:8647   8   8   XBA               ; Assemble bank-zero address $864D using the hidden high byte.
00:8648   8   8   LDA #$4D
00:864A   8   8   JMP $81A0         ; Tail-call registration with X = $40.
```

### 00:864D

Two registration variants for slot four

```asm
; Source    M   X   Instruction       Interpretation
00:864D   8   8   JSR $85F7
00:8650   8   8   JMP $8157         ; Finish the current task via the byte-only clear.
```

### 00:8653

Two registration variants for slot four

```asm
; Source    M   X   Instruction       Interpretation
00:8653   8   8   SEP #$30
00:8655   8   8   LDX #$40
00:8657   8   8   LDA #$86
00:8659   8   8   XBA               ; The other direction assembles address $865F.
00:865A   8   8   LDA #$5F
00:865C   8   8   JMP $81A0         ; Replace the same slot with its alternate entry.
```

### 00:865F

Two registration variants for slot four

```asm
; Source    M   X   Instruction       Interpretation
00:865F   8   8   JSR $8619
00:8662   8   8   JMP $8157         ; Clear the running status on completion.
```

### 00:9371

Slot-five task installed by checkpoint nine

```asm
; Source    M   X   Instruction       Interpretation
00:9371   8   8   LDA #$17
00:9373   8   8   STA $00C1
00:9376   8   8   LDA #$09
00:9378   8   8   STA $00CE
00:937B   8   8   LDA #$FF
00:937D   8   8   STA $00BF
00:9380   8   8   STA $00C0
00:9383   8   8   REP #$20
00:9385  16   8   LDA $00B5
00:9388  16   8   STA $00BD         ; Refresh the two-byte transition shadow.
00:938B  16   8   SEP #$20
00:938D   8   8   JSR $815F         ; Suspend before testing the pair.
00:9390   8   8   LDA $00BD
00:9393   8   8   BNE $00:9383      ; Keep waiting while the low byte is nonzero.
00:9395   8   8   LDA #$0F
00:9397   8   8   LDX $1FAD
00:939A   8   8   CPX #$08
00:939C   8   8   BEQ $00:93A0      ; Stage eight uses target $0F. Other stages require $03.
00:939E   8   8   LDA #$03
00:93A0   8   8   CMP $00BE
00:93A3   8   8   BNE $00:9383      ; Retry until the high byte matches.
00:93A5   8   8   JMP $8157         ; Finish by clearing running status. This path is independent of mask cancellation.
```

### 00:AD20

Slot one registration example

```asm
; Source    M   X   Instruction       Interpretation
00:AD20   8   8   REP #$20
00:AD22  16   8   SEP #$10
00:AD24  16   8   LDA #$0000
00:AD27  16   8   TCD               ; Select page zero with M16/X8.
00:AD28  16   8   LDA #$AD38
00:AD2B  16   8   LDX #$10
00:AD2D  16   8   STX $0040         ; Write a provisional status at $0040.
00:AD30  16   8   JSR $81A0         ; Install $AD38 and replace the provisional status with $0101.
00:AD33  16   8   PLD
```

### 00:B0E9

Slot two registration example

```asm
; Source    M   X   Instruction       Interpretation
00:B0E9   8   8   REP #$20
00:B0EB  16   8   SEP #$10
00:B0ED  16   8   LDA #$0000
00:B0F0  16   8   TCD               ; Use direct page zero.
00:B0F1  16   8   LDA #$B101
00:B0F4  16   8   LDX #$20
00:B0F6  16   8   STX $0050         ; Write a provisional byte at $0050.
00:B0F9  16   8   JSR $81A0         ; Post $B101. The death mask clears this header regardless of its current entry.
00:B0FC  16   8   PLD
```

### 2A:C016

Another possible owner of slot two

```asm
; Source    M   X   Instruction       Interpretation
2A:C016   8   8   LDA #$93
2A:C018   8   8   XBA               ; Build $93A8 from two separate immediates.
2A:C019   8   8   LDA #$A8
2A:C01B   8   8   LDX #$20
2A:C01D   8   8   JSL $0081AC       ; Post the same slot via the long wrapper. The mask targets the slot without checking the owner.
2A:C021   8   8   LDA #$02
2A:C023   8   8   STA $03           ; Continue the sender state after the wrapper restores D.
2A:C025   8   8   LDA #$01
2A:C027   8   8   STA $35
2A:C029   8   8   JMP $C158
```

### 00:EA0B

Slot three registration example

```asm
; Source    M   X   Instruction       Interpretation
00:EA0B   8   8   SEP #$30          ; Establish byte widths before recording state.
00:EA0D   8   8   STA $1F46
00:EA10   8   8   STZ $1F49
00:EA13   8   8   STZ $1F4B
00:EA16   8   8   LDA #$01
00:EA18   8   8   STA $1F47
00:EA1B   8   8   LDA #$02
00:EA1D   8   8   STA $1F48
00:EA20   8   8   REP #$20
00:EA22  16   8   LDA #$0000
00:EA25  16   8   TCD               ; Switch to the scheduler direct page with word A.
00:EA26  16   8   LDX #$30
00:EA28  16   8   STX $0060         ; Provisional status at $0060.
00:EA2B  16   8   LDA #$E6B3
00:EA2E  16   8   JSR $81A0         ; Post the $E6B3 task in the slot addressed by mask $08.
00:EA31  16   8   PLD
```

### 00:B243

Slot six registration example

```asm
; Source    M   X   Instruction       Interpretation
00:B243   8   8   REP #$20
00:B245  16   8   SEP #$10
00:B247  16   8   LDA #$0000
00:B24A  16   8   TCD               ; Use direct page zero.
00:B24B  16   8   LDA #$B25E
00:B24E  16   8   LDX #$60
00:B250  16   8   JSR $81A0         ; Post $B25E at offset $60. None of the four masks sets bit six.
00:B253  16   8   SEP #$20
00:B255   8   8   LDA #$01
00:B257   8   8   STA $F5           ; Set the separate request byte before restoring D and P.
00:B259   8   8   PLD
00:B25A   8   8   PLP
```

### 00:96AE

Stage manager mode lookup

```asm
; Source    M   X   Instruction       Interpretation
00:96AE   8   8   LDX $D1
00:96B0   8   8   JMP ($96B3,X)     ; Mode four enters the stage-phase table.
```

### 00:9785

Two phases lead to separate cancellation masks

```asm
; Source    M   X   Instruction       Interpretation
00:9785   8   8   LDX $D2
00:9787   8   8   JMP ($978A,X)     ; Phase six selects the death path. Phase $0E reaches the room-transfer table.
```

### 00:8815

Opening loop selects menu mode

```asm
; Source    M   X   Instruction       Interpretation
00:8815   8   8   STZ $38           ; Initialize the opening control bytes.
00:8817   8   8   STZ $39
00:8819   8   8   STZ $3A
00:881B   8   8   STZ $3C
00:881D   8   8   LDX $38
00:881F   8   8   JSR ($8827,X)     ; Offset two enters the menu subdispatch.
00:8822   8   8   JSR $815F         ; Yield before dispatching again.
00:8825   8   8   BRA $00:881D
```

### 00:9137

Later menu transition task

```asm
; Source    M   X   Instruction       Interpretation
00:9137   8   8   LDX #$04
00:9139   8   8   PHX               ; Save the loop count.
00:913A   8   8   PHD
00:913B   8   8   JSR $D1C1
00:913E   8   8   JSR $D25A
00:9141   8   8   JSR $815F         ; Suspend after processing the actor list and service.
00:9144   8   8   PLD
00:9145   8   8   PLX
00:9146   8   8   DEX
00:9147   8   8   BNE $00:9139      ; Repeat for four visits.
00:9149   8   8   STZ $00B4
00:914C   8   8   JSR $8641         ; After the earlier $1E cancellation, a new $864D task can be posted in slot four.
00:914F   8   8   LDA #$FF
00:9151   8   8   STA $3B
00:9153   8   8   RTS
```

### 00:A7AC

Intermediate record invokes and consumes its terminal handler

```asm
; Source    M   X   Instruction       Interpretation
00:A7AC   8   8   INC $09CC
00:A7AF   8   8   PEA $0D18
00:A7B2   8   8   PLD               ; Set D = $0D18 before the phase test.
00:A7B3   8   8   LDX $01
00:A7B5   8   8   BEQ $00:A7C6      ; Phase zero bypasses the forced terminal test.
00:A7B7   8   8   CPX #$0E
00:A7B9   8   8   BEQ $00:A7C6      ; The terminal phase also bypasses the override.
00:A7BB   8   8   LDA $00A9
00:A7BE   8   8   BIT #$D0
00:A7C0   8   8   BEQ $00:A7C6      ; If any masked bit is set, replace the phase with $0E.
00:A7C2   8   8   LDX #$0E
00:A7C4   8   8   STX $01
00:A7C6   8   8   LDX $01
00:A7C8   8   8   JSR ($A7F3,X)     ; Call the selected handler. Offset $0E reaches the mask $08 site.
00:A7CB   8   8   JSL $00D859
00:A7CF   8   8   LDA $33           ; The terminal handler leaves D at $0D18 and sets +$33.
00:A7D1   8   8   BNE $00:A7EE      ; A nonzero completion byte skips object processing and the yield.
00:A7D3   8   8   JSR $D0A0
00:A7D6   8   8   JSR $D008
00:A7D9   8   8   JSR $CF80
00:A7DC   8   8   JSR $D107
00:A7DF   8   8   STZ $1F1E
00:A7E2   8   8   PEA $0000
00:A7E5   8   8   PLD               ; Other passes restore page zero before continuing.
00:A7E6   8   8   JSR $D25A
00:A7E9   8   8   JSR $ABCC         ; Suspend, then repeat the intermediate sequence.
00:A7EC   8   8   BRA $00:A7AC
```

### 00:A7EE

Intermediate record invokes and consumes its terminal handler

```asm
; Source    M   X   Instruction       Interpretation
00:A7EE   8   8   PEA $0000
00:A7F1   8   8   PLD               ; The completion exit restores page zero before RTS.
00:A7F2   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-life-cycle.md`
- `docs/parity/native-code/x2/x2-boss-victory.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `docs/parity/native-code/x2/x2-event-15.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-pause-return.md`
- `docs/parity/native-code/x2/x2-stage-route.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `MegaEDXCore/Research/mmx2-wheel-gator.json`
- `XSharp/Engine/Demos/X2StageOpening.cs`
- `XSharp.Tests/X2StageOpeningTests.cs`
- `XSharp.Tests/X2FlameStagContactTests.cs`
- `tools/parity/test_x2_gator_wave.py`

## Open questions

- The helper operates relative to the incoming direct page. The terminal route explicitly sets D to zero and switches back to $0D18. The other three paths use the system page convention. A different D would move the stores. The saved high accumulator byte affects the returned value but cannot select a record.
- The mask does not inspect the task entry, unwind saved stacks or transfer control out of a running task. Posted entries are examples of possible slot occupants. Actual occupancy and whether a later yield rewrites a cleared header depend on scheduler order. No supplied mask selects slots zero or six.
- X2StageOpening and its tests recognize the first task header with $81D7, saved S $0138 and initial S $013F. X2FlameStagContactTests checks a separate $93A8 post at offset $20. Those checks do not cover the four cancellation calls. The byte-identical Wheel Gator catalogs in XSharp and HunterBaseStudio match the ROM hashes for both post helpers and $9371.
- The cancellation comparisons remain static. test_x2_gator_wave.py measures one posted occupant on the stage 08 CP3 door path. X=$50 selects the header at $80 with task address $9371 in $82. Run the ordinary scheduler after each gameplay pass using an explicit ready boundary and separate task stack. $9371 runs on 149. $9388 copies $B5..B6 to $BD..BE on passes 149 through 266. The task yields with status two. It resumes on 267 with $BD=0 and $BE=15 and jumps to $8157 via $93A5. The header clears before the body requests its own task on 349. This measures one task ordering. It excludes physical timing and a full concurrent scheduler.
