# X1 — Long command requests, synchronous transfer control and the queued alternative

X1 USA revision zero. The 24 indexed sites pass a selector in A8, 22 by JSL and two by JML with an existing long return. $80:87A2 saves P and D, sets D to zero and calls $87B0. PLD and PLP restore D and all flags including carry and width bits before RTL. A, X and Y are scratch. On transfer completion A low is one, X is zero and Y holds the low cursor byte. This A value is an acknowledgement reset, with no success flag returned to the caller. All twelve selectors in this sample resolve to nonzero route headers under DB $86. Each issues its auxiliary transfers before the primary and replaces $7E:FFFD even on a repeated request. Each nonzero transfer key clears the pending two-byte queue and waits for port acknowledgements. Flame Mammoth therefore submits the separate $F5 argument three only after the fortress request returns. XSharp raises NativeMusicRequested before checking host playback availability. X1FortressMusicReturn starts its managed fade only when playback succeeds and an entity is available. These paths expose the same request order under successful playback but different failure and scheduling behavior. The follow-up at $88:D60A gets a literal argument of three from LDY at $88:D606. At $88:D7F0 and $88:D7F2 the consecutive loads both target A, so the call at $88:D7F4 receives the Y low byte left by the preceding transfer.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM with D zero where required | $0000 | 2 | Main or auxiliary key zero-extended from A during transfer setup. Added to twice itself for the three-byte directory index. | `80:86CA`, `80:86CD`, `80:86D0` |
| Low WRAM with D zero where required | $0002 | 1 | Current transfer command. The normal and auxiliary paths pass $FA and $F9 respectively. | `80:87C5`, `80:87DE`, `80:86C6`, `80:8706` |
| Low WRAM with D zero where required | $0004 | 1 | Neighboring entry saves Y here and later consumes only the low byte. If called with X16 the initial STY also covers $0005. | `80:87F0`, `80:880D`, `80:881B` |
| Low WRAM with D zero where required | $0010 | 3 | Long transfer pointer with low word $8000 and bank formed by adding $89 to the directory bank field. Y is the fifteen-bit cursor. | `80:86DE`, `80:86E7`, `80:86E9`, `80:871B`, `80:8723`, `80:8750`, `80:8759` |
| Bank $7E WRAM | $7EFFFD | 1 | Last primary key, initialized to $FF. Nonzero route headers always replace it. Only zero headers compare X low against it. | `80:85BB`, `80:87C1`, `80:87CB`, `80:8809`, `80:8815` |
| Bank $7E WRAM | $7EFFFE | 1 | Expected acknowledgement byte, reset to one at the end of a transfer and incremented after a queue poll is accepted. | `80:86FD`, `80:8701`, `80:879D`, `80:882F`, `80:8835`, `80:8836` |
| Low WRAM with D zero where required | $0B72 | 32 | Sixteen two-byte entries at even offsets. Byte zero is a command and byte one an argument. A nonzero transfer key clears all 32 bytes. | `80:86F1`, `80:8892`, `80:8896`, `80:883A`, `80:8840` |
| Low WRAM with D zero where required | $0BA3 | 1 | Producer byte cursor, incremented by two modulo 32. No full-queue guard in the writer. | `80:86F7`, `80:888F`, `80:889C`, `80:889E`, `80:8827` |
| Low WRAM with D zero where required | $0BA4 | 1 | Consumer byte cursor. Equal cursors skip work. Busy acknowledgements leave it unchanged. | `80:86FA`, `80:8824`, `80:882A`, `80:8833`, `80:8861`, `80:8863` |
| Low WRAM with D zero where required | $0B9D | 1 | First NMI queue guard, ORed with the second and later set to $FF. | `80:8188`, `80:818B`, `80:818E`, `80:8195` |
| Low WRAM with D zero where required | $0BA0 | 1 | Second NMI queue guard. Both bytes must be zero to run one poll. | `80:818B`, `80:818E`, `80:8198` |
| Low WRAM with D zero where required | $1F26 | 1 | Nonzero allows requests in the shown entrances and player transition. Several other callers have different local conditions. | `83:B2DC`, `81:C44E`, `87:91F7`, `87:92F7`, `81:8C8F`, `88:9D5F`, `80:E2F0`, `80:E3D9`, `88:95E4`, `81:B608`, `87:8C0E` |
| Low WRAM with D zero where required | $1F7A | 1 | Stage number. Compared with nine for fortress exit and optional player transition. | `87:963F`, `87:9642`, `81:8C95`, `81:8C9A` |
| Low WRAM with D zero where required | $1FA0 | 1 | For stages one through eight, a nonzero byte suppresses the player transition request. | `81:8C9E`, `81:8CA1` |
| CPU-side APU I/O | $2140 | 1 | Transfer command, token or queued command. Echo polling reads this port. | `80:8708`, `80:8736`, `80:878F`, `80:8792`, `80:885B` |
| CPU-side APU I/O | $2141 | 1 | Upper byte in transfer word writes, continuation flag on a header and argument on a queued command. | `80:873E`, `80:8789`, `80:883D` |
| CPU-side APU I/O | $2142 | 1 | Acknowledgement input for readiness checks. Output carries low destination byte during header transfer. | `80:8701`, `80:8780`, `80:882C`, `80:884B`, `80:8855` |
| CPU-side APU I/O | $2143 | 1 | High destination byte for block setup. Upper queued-command parameter for commands starting at $F0. | `80:8774`, `80:8850`, `80:8858` |
| Entrance actor direct page | +$34 | 1 | Actor countdown resumes immediately through the original direct page when the long request returns. | `81:C446`, `81:C459`, `87:9202` |
| Actor at $88:C02D | +$03 | 1 | Latched on matching coordinate words before the selector $23 request. | `88:C02D`, `88:C03D` |
| Actor at $88:C02D | +$33 | 1 | Reloaded to forty on both outcomes of that coordinate check. | `88:C047`, `88:C049` |
| Type 3 actor $5D direct page | +$01 | 1 | Primary byte offset into the three phase words. Set to two before request $24. | `88:A985`, `88:A987`, `88:AA48` |
| Type 3 actor $5D direct page | +$02 | 1 | Even offset into the six entrance words. Offset zero requests $23 and offset ten can request $24. | `88:A990`, `88:A992`, `88:A9A3`, `88:AA4A` |
| Type 3 actor $5D direct page | +$27 | 1 | Low seven bits count health to 32. Bit seven is set on each increment. | `88:A9A7`, `88:AA33`, `88:AA35`, `88:AA37`, `88:AA3C`, `88:AA3E` |
| Type 3 actor $5D direct page | +$3B | 1 | Predecremented fill timer reloaded to two before the terminal count comparison. | `88:AA2B`, `88:AA31` |
| Actor at $88:C58E | +$33 | 1 | Actor timer for the $23 request and the later $2A transition. The second wait starts at thirty on reaching 32 low health points. | `88:C59F`, `88:C5B0`, `88:C684`, `88:C68E` |
| Actor at $88:CAD3 | +$33 | 1 | Thirty visits before $2B, reloaded to sixteen after the service. | `88:CB81`, `88:CB88`, `88:CBA5` |
| Low WRAM with D zero where required | $1F3F | 1 | Set to one after $2F, cleared after $2B in this controller. | `88:CAF9`, `88:CBA7` |
| Low WRAM with D zero where required | $0BAD | 2 | Integer player X. One request compares against decimal 3000, another controller reads it again after $23. | `88:D6A6`, `88:D6A9`, `88:95FA`, `88:9604` |
| Actor at $88:D5E8 | +$34 | 1 | The zero countdown selects both $23 and the following command with an explicit Y parameter. | `88:D5E8`, `88:D5EA`, `88:D5EC` |
| Low WRAM with D zero where required | $1F7D | 1 | Receives three after the command pair, independent of the argument actually submitted at $88:D7F4. | `88:D7F8`, `88:D7FA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:87AB` | `B0 87` | `80` | `80:87B0` | `80:87AA` | Local byte-oriented request worker. |
| `80:87BE` | `D6 87` | `80` | `80:87D6` | `80:87BD` | Process auxiliary keys first. |
| `80:87C8` | `C6 86` | `80` | `80:86C6` | `80:87C7` | Tail for the primary transfer. |
| `80:87D4` | `8B 88` | `80` | `80:888B` | `80:87D3` | Equal-key control path with a zero argument. |
| `80:87E1` | `C6 86` | `80` | `80:86C6` | `80:87E0` | Run one auxiliary transfer. |
| `80:87F3` | `F8 87` | `80` | `80:87F8` | `80:87F2` | Neighboring parameterized worker. |
| `80:8806` | `D6 87` | `80` | `80:87D6` | `80:8805` | Shared auxiliary loop. |
| `80:8812` | `8F 88` | `80` | `80:888F` | `80:8811` | Queue the saved parameter. |
| `80:8820` | `8F 88` | `80` | `80:888F` | `80:881F` | Equal-key queue path. |
| `80:87B4` | `6B 80` | `86` | `86:806B` | `80:87B3` | Selector to byte displacement. Absolute indexed operand with DB=$86. |
| `80:87B8` | `7B 80` | `86` | `86:807B` | `80:87B7` | Primary control key by displacement. Absolute indexed operand with DB=$86. |
| `80:87D7` | `7C 80` | `86` | `86:807C` | `80:87D6` | Auxiliary control list, starting one byte beyond the primary. Absolute indexed operand with DB=$86. |
| `80:87FC` | `6B 80` | `86` | `86:806B` | `80:87FB` | Parameterized variant selector lookup. Absolute indexed operand with DB=$86. |
| `80:8800` | `7B 80` | `86` | `86:807B` | `80:87FF` | Parameterized variant primary lookup. Absolute indexed operand with DB=$86. |
| `83:B2E4` | `A2 87 80` | encoded | `80:87A2` | `83:B2E3` | JSL request $1E. Offset $64 selects a nonzero primary and 2 auxiliary transfers. |
| `81:C456` | `A2 87 80` | encoded | `80:87A2` | `81:C455` | JSL request $2E. Offset $AA selects a nonzero primary and 1 auxiliary transfer. |
| `87:91FF` | `A2 87 80` | encoded | `80:87A2` | `87:91FE` | JSL request $2E. Offset $AA selects a nonzero primary and 1 auxiliary transfer. |
| `87:92FF` | `A2 87 80` | encoded | `80:87A2` | `87:92FE` | JSL request $1E. Offset $64 selects a nonzero primary and 2 auxiliary transfers. |
| `87:9649` | `A2 87 80` | encoded | `80:87A2` | `87:9648` | JSL request $1C. Offset $5A selects a nonzero primary and 3 auxiliary transfers. |
| `81:8CA6` | `A2 87 80` | encoded | `80:87A2` | `81:8CA5` | JSL request $21. Offset $72 selects a nonzero primary and 4 auxiliary transfers. |
| `88:9D67` | `A2 87 80` | encoded | `80:87A2` | `88:9D66` | JSL request $1E. Offset $64 selects a nonzero primary and 2 auxiliary transfers. |
| `88:A9C2` | `A2 87 80` | encoded | `80:87A2` | `88:A9C1` | JML request $23. Offset $7B selects a nonzero primary and 3 auxiliary transfers. |
| `88:AA53` | `A2 87 80` | encoded | `80:87A2` | `88:AA52` | JML request $24. Offset $80 selects a nonzero primary and 2 auxiliary transfers. |
| `88:C042` | `A2 87 80` | encoded | `80:87A2` | `88:C041` | JSL request $23. Offset $7B selects a nonzero primary and 3 auxiliary transfers. |
| `87:9651` | `7F 88 80` | encoded | `80:887F` | `87:9650` | Additional queue command with Y=$03 after the $1C request. |
| `80:8191` | `22 88` | `80` | `80:8822` | `80:8190` | Service a pending two-byte command. |
| `80:8614` | `B0 87` | `80` | `80:87B0` | `80:8613` | Bank $80 local call bypasses the long entry. |
| `80:8619` | `6D 88` | `80` | `80:886D` | `80:8618` | Fixed command queue after the direct request. |
| `80:F9AD` | `98 FB` | `80` | `80:FB98` | `80:D55A` | Type 3 table $F8F3 plus twice $5D. |
| `80:FB99` | `85 A9 88` | encoded | `88:A985` | `80:FB98` | Caller chain for the two JML entries. |
| `88:A98A` | `90 A9` | `88` | `88:A990` | `88:A987` | Introduction. Offset $00 in a program-bank word table. |
| `88:A98C` | `57 AA` | `88` | `88:AA57` | `88:A987` | Following phase. Offset $02 in a program-bank word table. |
| `88:A98E` | `E0 AB` | `88` | `88:ABE0` | `88:A987` | Later actor phase. Offset $04 in a program-bank word table. |
| `88:A995` | `A1 A9` | `88` | `88:A9A1` | `88:A992` | Start and request $23. Offset $00 in a program-bank word table. |
| `88:A997` | `C5 A9` | `88` | `88:A9C5` | `88:A992` | Next entrance step. Offset $02 in a program-bank word table. |
| `88:A999` | `E0 A9` | `88` | `88:A9E0` | `88:A992` | Secondary step four. Offset $04 in a program-bank word table. |
| `88:A99B` | `FB A9` | `88` | `88:A9FB` | `88:A992` | Timed step six. Offset $06 in a program-bank word table. |
| `88:A99D` | `1C AA` | `88` | `88:AA1C` | `88:A992` | Start fill. Offset $08 in a program-bank word table. |
| `88:A99F` | `2B AA` | `88` | `88:AA2B` | `88:A992` | Fill and request $24 at 32. Offset $0A in a program-bank word table. |
| `88:AA43` | `CD 88 80` | encoded | `80:88CD` | `88:AA42` | Separate service while the gauge fills. |
| `80:86D4` | `00 80 89` | encoded | `89:8000` | `80:86D3` | Long indexed control-directory base with stride three. No pointed content is included. |
| `80:86E3` | `02 80 89` | encoded | `89:8002` | `80:86E2` | Long indexed bank field at offset two in each directory entry. |
| `80:8885` | `8F 88` | `80` | `80:888F` | `80:8884` | Local queue write preserving the Y argument. |
| `88:D60B` | `7F 88 80` | encoded | `80:887F` | `88:D60A` | Long queue wrapper with Y explicitly loaded to three. |
| `88:D7F5` | `7F 88 80` | encoded | `80:887F` | `88:D7F4` | Long queue wrapper with Y carried from the just-completed request. |
| `88:C591` | `9F C5` | `88` | `88:C59F` | `88:C58E` | Offset zero enters the request $23 countdown. |
| `88:C59B` | `67 C6` | `88` | `88:C667` | `88:C58E` | Offset ten reaches the health threshold check. |
| `88:C59D` | `8E C6` | `88` | `88:C68E` | `88:C58E` | Offset twelve reaches the request $2A countdown. |
| `88:CADA` | `E6 CA` | `88` | `88:CAE6` | `88:CAD3` | Offset zero enters the $2F request. |
| `88:CAE4` | `88 CB` | `88` | `88:CB88` | `88:CAD3` | Offset ten enters the $2B countdown. |
| `88:C10D` | `A2 87 80` | encoded | `80:87A2` | `88:C10C` | JSL request $24. Offset $80 selects a nonzero primary and 2 auxiliary transfers. |
| `88:C484` | `A2 87 80` | encoded | `80:87A2` | `88:C483` | JSL request $2E. Offset $AA selects a nonzero primary and 1 auxiliary transfer. |
| `88:C5B5` | `A2 87 80` | encoded | `80:87A2` | `88:C5B4` | JSL request $23. Offset $7B selects a nonzero primary and 3 auxiliary transfers. |
| `88:C695` | `A2 87 80` | encoded | `80:87A2` | `88:C694` | JSL request $2A. Offset $98 selects a nonzero primary and 4 auxiliary transfers. |
| `88:CAF4` | `A2 87 80` | encoded | `80:87A2` | `88:CAF3` | JSL request $2F. Offset $AD selects a nonzero primary and 1 auxiliary transfer. |
| `88:CB97` | `A2 87 80` | encoded | `80:87A2` | `88:CB96` | JSL request $2B. Offset $9E selects a nonzero primary and 1 auxiliary transfer. |
| `88:D446` | `A2 87 80` | encoded | `80:87A2` | `88:D445` | JSL request $25. Offset $84 selects a nonzero primary and 3 auxiliary transfers. |
| `88:D603` | `A2 87 80` | encoded | `80:87A2` | `88:D602` | JSL request $23. Offset $7B selects a nonzero primary and 3 auxiliary transfers. |
| `88:D6B3` | `A2 87 80` | encoded | `80:87A2` | `88:D6B2` | JSL request $26. Offset $89 selects a nonzero primary and 1 auxiliary transfer. |
| `88:D7ED` | `A2 87 80` | encoded | `80:87A2` | `88:D7EC` | JSL request $1A. Offset $50 selects a nonzero primary and 3 auxiliary transfers. |
| `88:95ED` | `A2 87 80` | encoded | `80:87A2` | `88:95EC` | JSL request $23. Offset $7B selects a nonzero primary and 3 auxiliary transfers. |
| `82:C900` | `A2 87 80` | encoded | `80:87A2` | `82:C8FF` | JSL request $1E. Offset $64 selects a nonzero primary and 2 auxiliary transfers. |
| `81:B610` | `A2 87 80` | encoded | `80:87A2` | `81:B60F` | JSL request $1E. Offset $64 selects a nonzero primary and 2 auxiliary transfers. |
| `87:8C16` | `A2 87 80` | encoded | `80:87A2` | `87:8C15` | JSL request $1E. Offset $64 selects a nonzero primary and 2 auxiliary transfers. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Data-bank evidence

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Install $86 as the normal data bank. Absolute indexed command lookups use DB. Local jumps remain in program bank $80.
```

### 80:87A2

Long request entry

```asm
; Source    M   X   Instruction       Interpretation
80:87A2   8   8   PHP               ; Save the caller status, including carry and width bits.
80:87A3   8   8   REP #$20          ; Widen A without changing the index width.
80:87A5  16   8   PHD               ; Save caller direct page.
80:87A6  16   8   PEA $0000
80:87A9  16   8   PLD               ; Install D=0 for the driver scratch words.
80:87AA  16   8   JSR $87B0         ; Use the local byte-oriented worker.
80:87AD  16   8   PLD               ; Restore caller D after the worker returns through any of its tail jumps.
80:87AE  16   8   PLP               ; Restore original flags and widths. A, X and Y were not saved.
```

### 80:87AF

Long return

```asm
; Source    M   X   Instruction       Interpretation
80:87AF   8   8   RTL               ; RTL consumes the long return. The shown boss callers originally used A8 and X8. Carry is the incoming value on return.
```

### 80:87B0

Local worker, nonzero route

```asm
; Source    M   X   Instruction       Interpretation
80:87B0  16   8   SEP #$30          ; Force A and both indices to eight bits. Wider callers lose the high halves of X and Y.
80:87B2   8   8   TAY               ; Use the low A byte as a selector.
80:87B3   8   8   LDA $806B,Y       ; Read a byte displacement in DB $86.
80:87B6   8   8   TAY               ; Use this value as an unscaled offset.
80:87B7   8   8   LDA $807B,Y       ; Fetch the primary transfer key.
80:87BA   8   8   BEQ $80:87CA      ; Zero takes a comparison path using the inherited X low byte.
80:87BC   8   8   PHA               ; Save the primary while processing auxiliary requests.
80:87BD   8   8   JSR $87D6         ; Dispatch auxiliaries first.
80:87C0   8   8   PLA               ; Restore the primary key.
80:87C1   8   8   STA $7EFFFD       ; Save the chosen key before starting the final transfer.
80:87C5   8   8   LDY #$FA          ; Select command $FA.
80:87C7   8   8   JMP $86C6         ; Tail jump into the transfer controller. Its RTS reaches the direct caller of $87B0.
```

### 80:87CA

Zero route header

```asm
; Source    M   X   Instruction       Interpretation
80:87CA   8   8   TXA               ; Use current X low. Nothing earlier in this worker assigned X on this path.
80:87CB   8   8   CMP $7EFFFD       ; Compare against the primary key shadow.
80:87CF   8   8   BNE $80:87C1      ; Mismatch writes the new key and enters the $FA path without the auxiliary loop.
80:87D1   8   8   LDA #$FB          ; Match selects $FB.
80:87D3   8   8   JMP $888B         ; Queue with argument zero instead of running a transfer.
```

### 80:87D6

Auxiliary control loop

```asm
; Source    M   X   Instruction       Interpretation
80:87D6   8   8   LDA $807C,Y       ; Start one byte after the primary at the current offset.
80:87D9   8   8   CMP #$FF
80:87DB   8   8   BEQ $80:87E7      ; Marker $FF terminates the list.
80:87DD   8   8   PHY               ; Save the byte offset while the transfer clobbers indices.
80:87DE   8   8   LDY #$F9          ; Select command $F9.
80:87E0   8   8   JSR $86C6         ; Run the blocking transfer.
80:87E3   8   8   PLY               ; Recover offset.
80:87E4   8   8   INY               ; Advance one byte with eight-bit wrap.
80:87E5   8   8   BRA $80:87D6      ; Continue to the marker.
```

### 80:87E7

Auxiliary loop done

```asm
; Source    M   X   Instruction       Interpretation
80:87E7   8   8   RTS               ; Return with the primary key still on the outer caller stack.
```

### 80:87E8

Neighboring parameterized entry

```asm
; Source    M   X   Instruction       Interpretation
80:87E8   8   8   PHP               ; Save the original status.
80:87E9   8   8   REP #$20
80:87EB  16   8   PHD
80:87EC  16   8   PEA $0000
80:87EF  16   8   PLD               ; Install D=0.
80:87F0  16   8   STY $04           ; Save the incoming Y parameter. This store uses the original index width, shown byte-wide.
80:87F2  16   8   JSR $87F8         ; Call a different worker.
80:87F5  16   8   PLD               ; Restore D.
80:87F6  16   8   PLP               ; Restore P.
```

### 80:87F7

Neighboring long return

```asm
; Source    M   X   Instruction       Interpretation
80:87F7   8   8   RTL               ; Restore control by RTL.
```

### 80:87F8

Neighboring parameterized worker

```asm
; Source    M   X   Instruction       Interpretation
80:87F8  16   8   SEP #$30          ; Force byte widths.
80:87FA   8   8   TAY
80:87FB   8   8   LDA $806B,Y       ; Same request displacement lookup.
80:87FE   8   8   TAY
80:87FF   8   8   LDA $807B,Y       ; Read the same route header.
80:8802   8   8   BEQ $80:8814      ; Zero selects the comparison path.
80:8804   8   8   PHA
80:8805   8   8   JSR $87D6         ; Process the same auxiliary loop for nonzero headers.
80:8808   8   8   PLA
80:8809   8   8   STA $7EFFFD       ; Update the key shadow.
80:880D   8   8   LDY $04           ; Use only the low byte of the saved Y.
80:880F   8   8   LDA #$F5          ; This worker selects $F5.
80:8811   8   8   JMP $888F         ; Tail to the two-byte queue writer, bypassing the $FA transfer.
```

### 80:8814

Neighboring zero route

```asm
; Source    M   X   Instruction       Interpretation
80:8814   8   8   TXA               ; Copy X low to A.
80:8815   8   8   CMP $7EFFFD
80:8819   8   8   BNE $80:8809      ; A change updates the shadow then queues $F5.
80:881B   8   8   LDY $04           ; An unchanged key skips the write but still queues $F5 with the saved argument.
80:881D   8   8   LDA #$F5
80:881F   8   8   JMP $888F         ; Retain Y by entering at $888F.
```

### 83:B2DC

Armadillo request

```asm
; Source    M   X   Instruction       Interpretation
83:B2DC   8   8   LDA $1F26
83:B2DF   8   8   BEQ $83:B2E7      ; Skip the long call if the gate byte is zero.
83:B2E1   8   8   LDA #$1E
83:B2E3   8   8   JSL $8087A2       ; Submit $1E then return locally.
83:B2E7   8   8   RTS
```

### 81:C444

Event $06 actor entrance

```asm
; Source    M   X   Instruction       Interpretation
81:C444   8   8   LDA #$3C
81:C446   8   8   STA $34           ; Arm a 60-update timer.
81:C448   8   8   INC $02
81:C44A   8   8   JSL $849FE6
81:C44E   8   8   LDA $1F26
81:C451   8   8   BEQ $81:C459      ; Zero skips only the request.
81:C453   8   8   LDA #$2E
81:C455   8   8   JSL $8087A2       ; Submit $2E.
81:C459   8   8   DEC $34           ; Decrement on the same visit. The next branch tests this decrement, independent of the command result.
81:C45B   8   8   BEQ $81:C45E
81:C45D   8   8   RTL
```

### 87:91EF

Flame Mammoth entrance

```asm
; Source    M   X   Instruction       Interpretation
87:91EF   8   8   SEP #$30          ; Restore byte widths.
87:91F1   8   8   INC $02
87:91F3   8   8   JSL $849FE6
87:91F7   8   8   LDA $1F26
87:91FA   8   8   BEQ $87:9202      ; Skip request on a zero gate.
87:91FC   8   8   LDA #$2E
87:91FE   8   8   JSL $8087A2       ; Submit $2E.
87:9202   8   8   DEC $34           ; Reuse the actor direct page immediately for its countdown.
87:9204   8   8   BEQ $87:9207
87:9206   8   8   RTL
```

### 87:92ED

Flame Mammoth transition

```asm
; Source    M   X   Instruction       Interpretation
87:92ED   8   8   REP #$20
87:92EF  16   8   LDA #$0008
87:92F2  16   8   STA $1E54
87:92F5  16   8   SEP #$20          ; Restore A8 before reading the gate.
87:92F7   8   8   LDA $1F26
87:92FA   8   8   BEQ $87:9302      ; Bypass when zero.
87:92FC   8   8   LDA #$1E
87:92FE   8   8   JSL $8087A2       ; Submit $1E, then return locally.
87:9302   8   8   RTS
```

### 87:9639

Flame Mammoth fortress exit

```asm
; Source    M   X   Instruction       Interpretation
87:9639   8   8   JSL $84A66D
87:963D   8   8   BPL $87:9658      ; A nonnegative result skips this exit.
87:963F   8   8   LDA $1F7A
87:9642   8   8   CMP #$09
87:9644   8   8   BCC $87:9654      ; Below stage nine skip both commands.
87:9646   8   8   LDA #$1C
87:9648   8   8   JSL $8087A2       ; Submit $1C first.
87:964C   8   8   LDA #$F5
87:964E   8   8   LDY #$03
87:9650   8   8   JSL $80887F       ; Independently post the pair $F5 and $03 after control returns.
87:9654   8   8   JML $828398       ; Retire the actor without testing a return value from either request.
```

### 81:8C8F

Player transition gate

```asm
; Source    M   X   Instruction       Interpretation
81:8C8F   8   8   LDA $001F26
81:8C93   8   8   BEQ $81:8CA9      ; Skip when the bank-zero gate is clear.
81:8C95   8   8   LDA $1F7A
81:8C98   8   8   BEQ $81:8CA9      ; Stage zero also skips.
81:8C9A   8   8   CMP #$09
81:8C9C   8   8   BCS $81:8CA3      ; Stage nine or higher bypasses the extra condition.
81:8C9E   8   8   LDA $1FA0
81:8CA1   8   8   BNE $81:8CA9      ; Stages one through eight require $1FA0 zero.
81:8CA3   8   8   LDA #$21
81:8CA5   8   8   JSL $8087A2       ; Submit $21 then return locally.
81:8CA9   8   8   RTS
```

### 88:9D59

Spark Mandrill transition

```asm
; Source    M   X   Instruction       Interpretation
88:9D59   8   8   STZ $35
88:9D5B   8   8   STZ $30
88:9D5D   8   8   STZ $36
88:9D5F   8   8   LDA $1F26
88:9D62   8   8   BEQ $88:9D6A      ; Skip the control request on zero.
88:9D64   8   8   LDA #$1E
88:9D66   8   8   JSL $8087A2       ; Request $1E.
88:9D6A   8   8   JML $8280B4       ; Both paths continue into presentation.
```

### 88:A9AB

First tail-call transition

```asm
; Source    M   X   Instruction       Interpretation
88:A9AB   8   8   REP #$10          ; Widen indices for the preceding service.
88:A9AD   8  16   LDY #$0112
88:A9B0   8  16   JSL $828011
88:A9B4   8  16   SEP #$10          ; Restore byte indices.
88:A9B6   8   8   LDA #$08
88:A9B8   8   8   STA $1F08         ; Store eight in shared state.
88:A9BB   8   8   JSL $849FE6
88:A9BF   8   8   LDA #$23
88:A9C1   8   8   JML $8087A2       ; JML supplies no fresh return. The request RTL returns on the existing long frame.
```

### 88:AA46

Second tail-call transition

```asm
; Source    M   X   Instruction       Interpretation
88:AA46   8   8   LDA #$02
88:AA48   8   8   STA $01           ; Set phase two.
88:AA4A   8   8   STZ $02           ; Clear the subphase before the service.
88:AA4C   8   8   JSL $849FFE
88:AA50   8   8   LDA #$24
88:AA52   8   8   JML $8087A2       ; Tail call with $24. The instruction following this jump is not its return site.
```

### 88:C02D

Coordinate gate

```asm
; Source    M   X   Instruction       Interpretation
88:C02D   8   8   LDX $03
88:C02F   8   8   BNE $88:C04C      ; Nonzero +$03 skips the first comparison.
88:C031   8   8   REP #$20
88:C033  16   8   LDA $1E5E
88:C036  16   8   CMP $1E56         ; Compare the two global words.
88:C039  16   8   BNE $88:C045      ; Mismatch skips the request.
88:C03B  16   8   SEP #$20          ; Switch back to byte A on equality.
88:C03D   8   8   INC $03           ; Latch before submitting.
88:C03F   8   8   LDA #$23
88:C041   8   8   JSL $8087A2       ; Submit $23.
88:C045   8   8   SEP #$20          ; Both A16 and A8 paths normalize to byte A.
88:C047   8   8   LDA #$28
88:C049   8   8   STA $33           ; Arm the actor timer to forty on either comparison outcome.
88:C04B   8   8   RTS
```

### 80:8188

NMI queue consumer gate

```asm
; Source    M   X   Instruction       Interpretation
80:8188   8   8   LDA $0B9D         ; Load first guard byte.
80:818B   8   8   ORA $0BA0
80:818E   8   8   BNE $80:8193      ; If either guard is nonzero, skip the single queue poll.
80:8190   8   8   JSR $8822         ; Try to submit one pair.
80:8193   8   8   LDA #$FF
80:8195   8   8   STA $0B9D         ; Set both guards to $FF afterward.
80:8198   8   8   STA $0BA0
```

### 80:85B5

Initial key sentinel

```asm
; Source    M   X   Instruction       Interpretation
80:85B5   8   8   LDA #$FF
80:85B7   8   8   STA $7EFFFC
80:85BB   8   8   STA $7EFFFD       ; Store $FF at the primary shadow after the startup transfers.
```

### 80:8168

NMI entry context

```asm
; Source    M   X   Instruction       Interpretation
80:8168   8   8   REP #$38          ; Widen both registers and clear decimal arithmetic.
80:816A  16  16   PHA
80:816B  16  16   PHX
80:816C  16  16   PHY
80:816D  16  16   PHD
80:816E  16  16   PHB
80:816F  16  16   LDA #$0000
80:8172  16  16   TCD               ; Install D=0 for the interrupt.
80:8173  16  16   PHK
80:8174  16  16   PLB               ; Use program bank $80 for NMI low memory and ports.
80:8175  16  16   SEP #$30          ; Narrow both widths before the queue gate and its local call.
80:8177   8   8   STZ $1E08
80:817A   8   8   INC $0B9E
80:817D   8   8   LDA $4210
80:8180   8   8   LDA #$80
80:8182   8   8   STA $2100
80:8185   8   8   JSR $83D9
```

### 80:8611

Local caller bypasses the outer wrapper

```asm
; Source    M   X   Instruction       Interpretation
80:8611   8   8   LDA #$10
80:8613   8   8   JSR $87B0         ; Direct JSR to $87B0 with selector $10 omits P and D save and restore.
80:8616   8   8   LDY #$FF          ; Replace the clobbered Y with $FF.
80:8618   8   8   JSR $886D         ; Queue the fixed $FE command.
```

### 80:E2E8

One writer enabling the request gate

```asm
; Source    M   X   Instruction       Interpretation
80:E2E8   8   8   LDA #$02
80:E2EA   8   8   STA $7F8400
80:E2EE   8   8   LDA #$01
80:E2F0   8   8   STA $001F26       ; Set $00:1F26 to one after writing the state byte at $7F:8400.
```

### 80:E3D7

One writer disabling the request gate

```asm
; Source    M   X   Instruction       Interpretation
80:E3D7   8   8   LDA #$00
80:E3D9   8   8   STA $001F26       ; Clear $00:1F26 using long addressing.
80:E3DD   8   8   LDA #$02
```

### 80:D556

Regular actor dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Type 3 ID $5D identifies one caller of the long service.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Select a bank $80 bridge by doubled actor ID.
```

### 80:FB98

Actor return frame for the tail calls

```asm
; Source    M   X   Instruction       Interpretation
80:FB98   8   8   JSL $88A985       ; This JSL creates the return address used by the actor and its tail calls.
80:FB9C   8   8   RTS               ; RTS rejoins the object scanner.
```

### 88:A985

Caller phase

```asm
; Source    M   X   Instruction       Interpretation
88:A985   8   8   LDX $01
88:A987   8   8   JMP ($A98A,X)     ; Jump by even primary phase without adding a return frame.
```

### 88:A990

Caller subphase

```asm
; Source    M   X   Instruction       Interpretation
88:A990   8   8   LDX $02
88:A992   8   8   JMP ($A995,X)     ; Indexed jump again preserves the original long return.
```

### 88:A9A1

Before request $23

```asm
; Source    M   X   Instruction       Interpretation
88:A9A1   8   8   LDA #$02
88:A9A3   8   8   STA $02           ; Advance the subphase before the eventual tail return.
88:A9A5   8   8   STA $30
88:A9A7   8   8   STZ $27           ; Clear receiver health.
88:A9A9   8   8   STZ $3E
```

### 88:AA2B

Before request $24

```asm
; Source    M   X   Instruction       Interpretation
88:AA2B   8   8   DEC $3B
88:AA2D   8   8   BNE $88:AA56      ; Nonzero remaining timer returns without either command.
88:AA2F   8   8   LDA #$02
88:AA31   8   8   STA $3B           ; Reload two visits.
88:AA33   8   8   LDA $27
88:AA35   8   8   AND #$7F          ; Ignore health flag bit seven.
88:AA37   8   8   CMP #$20
88:AA39   8   8   BEQ $88:AA46      ; Exactly 32 selects the $24 route.
88:AA3B   8   8   INC A
88:AA3C   8   8   ORA #$80
88:AA3E   8   8   STA $27           ; Otherwise increment and restore the flag.
88:AA40   8   8   LDA #$0C
88:AA42   8   8   JML $8088CD       ; Tail to the independent queue service with $0C.
```

### 88:AA56

No request this visit

```asm
; Source    M   X   Instruction       Interpretation
88:AA56   8   8   RTL               ; Return directly to the same actor bridge.
```

### 80:86C6

Transfer setup and synchronization

```asm
; Source    M   X   Instruction       Interpretation
80:86C6   8   8   STY $02           ; Save the command in direct scratch before widening indices.
80:86C8   8   8   REP #$30
80:86CA  16  16   AND #$00FF        ; Mask the low input key.
80:86CD  16  16   STA $00           ; Save it as a word.
80:86CF  16  16   ASL A
80:86D0  16  16   ADC $00           ; Add to its doubled value for a three-byte directory stride.
80:86D2  16  16   TAX
80:86D3  16  16   LDA $898000,X     ; Fetch the pointer word by long indexed addressing.
80:86D7  16  16   AND #$7FFF        ; Use the low fifteen bits as Y.
80:86DA  16  16   TAY
80:86DB  16  16   LDA #$8000
80:86DE  16  16   STA $10           ; Set the low address word to $8000.
80:86E0  16  16   SEP #$20
80:86E2   8  16   LDA $898002,X
80:86E6   8  16   CLC
80:86E7   8  16   ADC #$89          ; Add $89 to the relative bank.
80:86E9   8  16   STA $12
80:86EB   8  16   TXA               ; TXA tests the low byte of three times the key in A8.
80:86EC   8  16   BEQ $80:870B      ; Zero skips queue clearing and the first command write.
80:86EE   8  16   LDX #$001F
80:86F1   8  16   STZ $0B72,X       ; Clear the 32-byte command ring backwards.
80:86F4   8  16   DEX
80:86F5   8  16   BPL $80:86F1
80:86F7   8  16   STZ $0BA3         ; Reset the write cursor.
80:86FA   8  16   STZ $0BA4         ; Reset the read cursor.
80:86FD   8  16   LDA $7EFFFE
80:8701   8  16   CMP $2142
80:8704   8  16   BNE $80:8701      ; Wait until port two equals the expected acknowledgement.
80:8706   8  16   LDA $02
80:8708   8  16   STA $2140         ; Write the transfer command to port zero.
80:870B   8  16   REP #$20
80:870D  16  16   LDA #$BBAA
80:8710  16  16   CMP $2140         ; Compare the two low ports against the ready word.
80:8713  16  16   SEP #$20
80:8715   8  16   BNE $80:8706      ; Retry command until acknowledged.
80:8717   8  16   LDA #$CC
80:8719   8  16   BRA $80:874F      ; Branch into the block header loop.
```

### 80:871B

First byte of a nonempty transfer

```asm
; Source    M   X   Instruction       Interpretation
80:871B   8  16   LDA [$10],Y       ; Read through the long source pointer with Y16.
80:871D   8  16   INY
80:871E   8  16   BPL $80:8725      ; On crossing $8000, reset Y and advance the source bank.
80:8720   8  16   LDY #$0000
80:8723   8  16   INC $12
80:8725   8  16   XBA
80:8726   8  16   LDA #$00          ; Start the port sequence number at zero.
80:8728   8  16   BRA $80:873C      ; Join the word write.
```

### 80:872A

Transfer loop control

```asm
; Source    M   X   Instruction       Interpretation
80:872A   8  16   XBA
80:872B   8  16   LDA [$10],Y       ; Fetch another byte and advance the source cursor.
80:872D   8  16   INY
80:872E   8  16   BPL $80:8735
80:8730   8  16   LDY #$0000
80:8733   8  16   INC $12
80:8735   8  16   XBA
80:8736   8  16   CMP $2140
80:8739   8  16   BNE $80:8736      ; Wait for the previous sequence number.
80:873B   8  16   INC A             ; Advance the byte token.
80:873C   8  16   REP #$20
80:873E  16  16   STA $2140         ; Write token and byte as a single word to the low ports.
80:8741  16  16   SEP #$20
80:8743   8  16   DEX               ; Count down in X16.
80:8744   8  16   BNE $80:872A      ; Continue until X reaches zero.
80:8746   8  16   CMP $2140
80:8749   8  16   BNE $80:8746      ; Wait for the last acknowledgement.
80:874B   8  16   ADC #$03          ; CMP equality supplies carry for the next token calculation.
80:874D   8  16   BEQ $80:874B      ; Avoid passing zero to the header exchange.
```

### 80:874F

Block handshake and control return

```asm
; Source    M   X   Instruction       Interpretation
80:874F   8  16   PHA               ; Preserve the current token.
80:8750   8  16   LDA [$10],Y
80:8752   8  16   XBA
80:8753   8  16   INY
80:8754   8  16   BPL $80:875B
80:8756   8  16   LDY #$0000
80:8759   8  16   INC $12
80:875B   8  16   LDA [$10],Y
80:875D   8  16   XBA
80:875E   8  16   TAX               ; X16 receives the two-byte count assembled with XBA.
80:875F   8  16   INY
80:8760   8  16   BPL $80:8767
80:8762   8  16   LDY #$0000
80:8765   8  16   INC $12
80:8767   8  16   LDA [$10],Y
80:8769   8  16   XBA
80:876A   8  16   INY
80:876B   8  16   BPL $80:8772
80:876D   8  16   LDY #$0000
80:8770   8  16   INC $12
80:8772   8  16   LDA [$10],Y
80:8774   8  16   STA $2143         ; Send the high destination byte.
80:8777   8  16   INY
80:8778   8  16   BPL $80:877F
80:877A   8  16   LDY #$0000
80:877D   8  16   INC $12
80:877F   8  16   XBA
80:8780   8  16   STA $2142         ; Send its low byte.
80:8783   8  16   CPX #$0001        ; Compare count against one.
80:8786   8  16   LDA #$00
80:8788   8  16   ROL A             ; Rotate carry into zero to form a one-byte continuation flag.
80:8789   8  16   STA $2141
80:878C   8  16   ADC #$7F          ; Adding $7F sets overflow only for flag one.
80:878E   8  16   PLA               ; Restore the token without changing overflow.
80:878F   8  16   STA $2140
80:8792   8  16   CMP $2140
80:8795   8  16   BNE $80:8792      ; Wait for the echoed token.
80:8797   8  16   BVS $80:871B      ; Branch on overflow to transfer a nonempty block.
80:8799   8  16   SEP #$30          ; On zero count X is zero. Narrowing indices also discards the high byte of Y.
80:879B   8   8   LDA #$01
80:879D   8   8   STA $7EFFFE       ; Reset expected acknowledgement to one.
80:87A1   8   8   RTS               ; RTS returns to the auxiliary loop or the caller of the primary worker.
```

### 80:8822

One queued command if acknowledged

```asm
; Source    M   X   Instruction       Interpretation
80:8822   8   8   SEP #$30          ; Always operate in byte widths.
80:8824   8   8   LDX $0BA4         ; Read consumer cursor.
80:8827   8   8   CPX $0BA3
80:882A   8   8   BEQ $80:8866      ; Equality with producer cursor means empty.
80:882C   8   8   LDA $2142
80:882F   8   8   CMP $7EFFFE
80:8833   8   8   BNE $80:8866      ; Mismatched acknowledgement leaves queue and cursors unchanged.
80:8835   8   8   INC A
80:8836   8   8   STA $7EFFFE       ; Advance the expected acknowledgement before publishing.
80:883A   8   8   LDY $0B73,X
80:883D   8   8   STY $2141         ; Copy the queued argument to port one.
80:8840   8   8   LDA $0B72,X
80:8843   8   8   CMP #$F0
80:8845   8   8   BCC $80:885B      ; Below $F0 skip the upper port setup.
80:8847   8   8   CMP #$FE
80:8849   8   8   BCC $80:8855      ; Below $FE use the supplied argument on port three.
80:884B   8   8   STZ $2142
80:884E   8   8   LDY #$02
80:8850   8   8   STY $2143         ; Commands $FE and $FF force port three to two.
80:8853   8   8   BRA $80:885B      ; Join the publish step.
```

### 80:8855

Publish queued command

```asm
; Source    M   X   Instruction       Interpretation
80:8855   8   8   STZ $2142         ; Clear port two for commands $F0 through $FD.
80:8858   8   8   STY $2143         ; Duplicate the argument on port three.
80:885B   8   8   STA $2140         ; Publish command to port zero after parameters.
80:885E   8   8   INX
80:885F   8   8   INX
80:8860   8   8   TXA
80:8861   8   8   AND #$1E          ; Add two modulo 32, keeping even offsets.
80:8863   8   8   STA $0BA4         ; Advance the consumer cursor.
80:8866   8   8   RTS               ; Empty and busy paths return directly here.
```

### 80:8867

Fixed command $FF

```asm
; Source    M   X   Instruction       Interpretation
80:8867   8   8   SEP #$30          ; Force byte widths and branch to the queue writer retaining the caller argument in Y.
80:8869   8   8   LDA #$FF
80:886B   8   8   BRA $80:888F
```

### 80:886D

Fixed command $FE

```asm
; Source    M   X   Instruction       Interpretation
80:886D   8   8   SEP #$30          ; Force byte widths and branch to the queue writer retaining the caller argument in Y.
80:886F   8   8   LDA #$FE
80:8871   8   8   BRA $80:888F
```

### 80:8873

Fixed command $F6

```asm
; Source    M   X   Instruction       Interpretation
80:8873   8   8   SEP #$30          ; Force byte widths and branch to the queue writer retaining the caller argument in Y.
80:8875   8   8   LDA #$F6
80:8877   8   8   BRA $80:888F
```

### 80:8879

Fixed command $F0

```asm
; Source    M   X   Instruction       Interpretation
80:8879   8   8   SEP #$30          ; Force byte widths and branch to the queue writer retaining the caller argument in Y.
80:887B   8   8   LDA #$F0
80:887D   8   8   BRA $80:888F
```

### 80:887F

Long two-argument queue wrapper

```asm
; Source    M   X   Instruction       Interpretation
80:887F   8   8   PHX               ; Save X and Y in their incoming widths.
80:8880   8   8   PHY
80:8881   8   8   PHP               ; Save P after the register pushes.
80:8882   8   8   SEP #$30
80:8884   8   8   JSR $888F         ; Preserve the low Y argument by skipping $888B.
80:8887   8   8   PLP               ; Restore the original register widths.
```

### 80:8888

Register restore after queue write

```asm
; Source    M   X   Instruction       Interpretation
80:8888   8   8   PLY               ; Restore Y then X. Pulling them changes N and Z even after PLP.
80:8889   8   8   PLX
80:888A   8   8   RTL               ; Long return to the caller, shown with byte indices.
```

### 80:888B

Zero-argument and parameterized queue entry points

```asm
; Source    M   X   Instruction       Interpretation
80:888B   8   8   SEP #$30          ; Normalize widths for the zero-argument entry.
80:888D   8   8   LDY #$00          ; Force argument zero.
80:888F   8   8   LDX $0BA3         ; Direct entry here keeps Y. X receives the even producer offset.
80:8892   8   8   STA $0B72,X       ; Write command first.
80:8895   8   8   TYA
80:8896   8   8   STA $0B73,X       ; Write argument second.
80:8899   8   8   INX
80:889A   8   8   INX
80:889B   8   8   TXA
80:889C   8   8   AND #$1E          ; Mask the new offset to five bits with bit zero cleared.
80:889E   8   8   STA $0BA3         ; Publish the producer cursor. There is no comparison with the consumer here.
80:88A1   8   8   RTS               ; Return the next cursor in A. X holds the unmasked old offset plus two and Y still holds the argument.
```

### 88:C0F8

Full health gate before $24

```asm
; Source    M   X   Instruction       Interpretation
88:C0F8   8   8   LDA $27
88:C0FA   8   8   AND #$7F          ; Test low seven health bits.
88:C0FC   8   8   CMP #$20
88:C0FE   8   8   BCC $88:C115      ; Below 32 increments health and returns without issuing the command.
88:C100   8   8   LDA #$06
88:C102   8   8   STA $02           ; Set subphase six before the call.
88:C104   8   8   STZ $03
88:C106   8   8   LDA #$80
88:C108   8   8   TRB $34           ; Clear bit seven in +$34.
88:C10A   8   8   LDA #$24
88:C10C   8   8   JSL $8087A2       ; Submit $24.
88:C110   8   8   JSL $849FFE       ; Run the following service unconditionally after return.
88:C114   8   8   RTS
```

### 88:C115

Still filling

```asm
; Source    M   X   Instruction       Interpretation
88:C115   8   8   INC A             ; Increment the low health value.
88:C116   8   8   ORA #$80
88:C118   8   8   STA $27           ; Store it with the high flag restored.
88:C11A   8   8   RTS
```

### 88:C46D

Entrance request $2E

```asm
; Source    M   X   Instruction       Interpretation
88:C46D   8   8   JSL $82827D       ; Initialize after SEP #$30.
88:C471   8   8   LDA #$04
88:C473   8   8   STA $12
88:C475   8   8   LDA #$00
88:C477   8   8   JSL $848F07
88:C47B   8   8   LDA #$04
88:C47D   8   8   STA $01           ; Set primary phase four.
88:C47F   8   8   STZ $02           ; Reset subphase before submission.
88:C481   8   8   LDA #$2E
88:C483   8   8   JSL $8087A2       ; Submit $2E and return long.
88:C487   8   8   RTL
```

### 88:C59F

Countdown transition to $23

```asm
; Source    M   X   Instruction       Interpretation
88:C59F   8   8   DEC $33           ; Count down the actor timer.
88:C5A1   8   8   BNE $88:C5B8      ; A nonzero value returns directly.
88:C5A3   8   8   LDA #$02
88:C5A5   8   8   STA $02           ; On expiry move to subphase two.
88:C5A7   8   8   INC $1F08
88:C5AA   8   8   JSL $80B087
88:C5AE   8   8   LDA #$14
88:C5B0   8   8   STA $33           ; Reload twenty before submitting.
88:C5B2   8   8   LDA #$23
88:C5B4   8   8   JSL $8087A2       ; Issue $23 then return long.
88:C5B8   8   8   RTL
```

### 88:C68E

Countdown transition to $2A

```asm
; Source    M   X   Instruction       Interpretation
88:C68E   8   8   DEC $33
88:C690   8   8   BNE $88:C6BC      ; While the timer remains nonzero jump directly to presentation.
88:C692   8   8   LDA #$2A
88:C694   8   8   JSL $8087A2       ; On expiry submit $2A.
88:C698   8   8   LDA #$03          ; Reload A explicitly for sequence three.
88:C69A   8   8   JSL $848F07
88:C69E   8   8   LDA #$0A
88:C6A0   8   8   STA $01           ; Change primary phase to $0A.
88:C6A2   8   8   STZ $02
88:C6A4   8   8   STZ $03
88:C6A6   8   8   STZ $2F
88:C6A8   8   8   STZ $35
88:C6AA   8   8   STZ $36
88:C6AC   8   8   STZ $30
88:C6AE   8   8   LDA $11
88:C6B0   8   8   AND #$0E
88:C6B2   8   8   STA $34
88:C6B4   8   8   LDA #$0A
88:C6B6   8   8   STA $26
88:C6B8   8   8   JSL $849FFE
88:C6BC   8   8   JML $8280B4       ; Continue by long tail call.
```

### 88:CAE6

Request $2F before publishing a shared flag

```asm
; Source    M   X   Instruction       Interpretation
88:CAE6   8   8   INC $1F3B         ; Increment shared state.
88:CAE9   8   8   LDA #$02
88:CAEB   8   8   STA $02           ; Set secondary phase two.
88:CAED   8   8   LDA #$08
88:CAEF   8   8   STA $12
88:CAF1   8   8   LDA #$2F
88:CAF3   8   8   JSL $8087A2       ; Call with $2F.
88:CAF7   8   8   LDA #$01
88:CAF9   8   8   STA $1F3F         ; Set $1F3F to one only after returning.
88:CAFC   8   8   RTS
```

### 88:CB88

Timed request $2B

```asm
; Source    M   X   Instruction       Interpretation
88:CB88   8   8   DEC $33
88:CB8A   8   8   BNE $88:CBC5      ; Return while the timer is nonzero.
88:CB8C   8   8   LDA #$10
88:CB8E   8   8   STA $01           ; Select primary phase $10 before the call.
88:CB90   8   8   STZ $02
88:CB92   8   8   STZ $03
88:CB94   8   8   LDA #$2B
88:CB96   8   8   JSL $8087A2       ; Submit $2B.
88:CB9A   8   8   REP #$20          ; Explicitly widen A after the service restores the byte mode.
88:CB9C  16   8   LDA #$0040
88:CB9F  16   8   STA $1A           ; Store a word at +$1A.
88:CBA1  16   8   SEP #$20
88:CBA3   8   8   LDA #$10
88:CBA5   8   8   STA $33           ; Reload the timer with sixteen.
88:CBA7   8   8   STZ $1F3F         ; Clear $1F3F after returning.
88:CBAA   8   8   STZ $35
88:CBAC   8   8   STZ $30
88:CBAE   8   8   INC $1F43
88:CBB1   8   8   LDA $11
88:CBB3   8   8   AND #$0E
88:CBB5   8   8   STA $34
88:CBB7   8   8   LDA #$0A
88:CBB9   8   8   STA $26
88:CBBB   8   8   JSL $849FFE
88:CBBF   8   8   DEC $1F3B
88:CBC2   8   8   INC $1F08
88:CBC5   8   8   RTS
```

### 88:D437

Request $25 before sequence selection

```asm
; Source    M   X   Instruction       Interpretation
88:D437   8   8   LDA #$02
88:D439   8   8   STA $03           ; Advance tertiary phase to two.
88:D43B   8   8   LDA #$88
88:D43D   8   8   STA $08
88:D43F   8   8   LDA #$05
88:D441   8   8   STA $09           ; Complete the integer Y value $0588 with two byte stores.
88:D443   8   8   LDA #$25
88:D445   8   8   JSL $8087A2       ; Issue $25.
88:D449   8   8   LDA #$06          ; Reload A with six for the next service.
88:D44B   8   8   JSL $848F07
88:D44F   8   8   RTS
```

### 88:D5E8

Request $23 and explicit argument three

```asm
; Source    M   X   Instruction       Interpretation
88:D5E8   8   8   DEC $34           ; Decrement +$34.
88:D5EA   8   8   LDA $34
88:D5EC   8   8   BNE $88:D618      ; Nonzero takes the handler at $88:D618, bypassing this pair of requests.
88:D5EE   8   8   LDA #$0C
88:D5F0   8   8   STA $03
88:D5F2   8   8   LDA #$1F
88:D5F4   8   8   STA $00CB
88:D5F7   8   8   STA $00CC
88:D5FA   8   8   STA $00CD
88:D5FD   8   8   STZ $0AA1
88:D600   8   8   LDA #$23
88:D602   8   8   JSL $8087A2       ; Run $23 to completion.
88:D606   8   8   LDY #$03          ; Explicitly put three in Y after returning.
88:D608   8   8   LDA #$F5          ; Set A to $F5 without changing Y.
88:D60A   8   8   JSL $80887F       ; Enqueue the pair $F5 and three.
88:D60E   8   8   LDA #$0A
88:D610   8   8   STA $1F08         ; Set shared state to ten before calling the next service.
88:D613   8   8   JSL $80B087
88:D617   8   8   RTS
```

### 88:D6A4

Position threshold before $26

```asm
; Source    M   X   Instruction       Interpretation
88:D6A4   8   8   REP #$20
88:D6A6  16   8   LDA $0BAD         ; Read integer player X as a word.
88:D6A9  16   8   CMP #$0BB8        ; Compare unsigned against $0BB8, decimal 3000.
88:D6AC  16   8   SEP #$20          ; Narrow A without changing carry.
88:D6AE   8   8   BCC $88:D6FC      ; Below threshold take the separate exit.
88:D6B0   8   8   LDA #$26
88:D6B2   8   8   JSL $8087A2       ; Otherwise submit $26.
88:D6B6   8   8   JSL $849FE6       ; Continue to the next long service.
88:D6BA   8   8   LDA #$04
88:D6BC   8   8   STA $03           ; Advance tertiary phase to four.
88:D6BE   8   8   STA $1F31
88:D6C1   8   8   STA $1F3B
88:D6C4   8   8   STA $1F49
88:D6C7   8   8   STZ $0BDB
88:D6CA   8   8   LDA #$04
88:D6CC   8   8   STA $1F12
88:D6CF   8   8   LDA #$03
88:D6D1   8   8   STA $0C0F
88:D6D4   8   8   LDX #$30
88:D6D6   8   8   LDY #$40
88:D6D8   8   8   JSL $828000
88:D6DC   8   8   JSL $84A2A7
88:D6E0   8   8   LDA #$01
88:D6E2   8   8   STA $0BB6
88:D6E5   8   8   REP #$10          ; Widen indices for the next service.
88:D6E7   8  16   LDY #$0100
88:D6EA   8  16   JSL $828011
88:D6EE   8  16   LDX #$0B38
88:D6F1   8  16   STX $1E5E
88:D6F4   8  16   SEP #$10          ; Narrow indices again.
88:D6F6   8   8   LDA #$0B
88:D6F8   8   8   JSL $848F07
88:D6FC   8   8   JSL $848EEA       ; Both paths advance sequence before return.
88:D700   8   8   RTS
```

### 88:D7E6

Request $1A followed by an inherited argument

```asm
; Source    M   X   Instruction       Interpretation
88:D7E6   8   8   LDA #$04
88:D7E8   8   8   STA $01           ; Set actor phase four before submission.
88:D7EA   8   8   LDA #$1A
88:D7EC   8   8   JSL $8087A2       ; Request $1A. Its nonzero route returns Y low from the transfer cursor.
88:D7F0   8   8   LDA #$03          ; This immediate three is loaded into A.
88:D7F2   8   8   LDA #$F5          ; The next LDA overwrites that three with $F5, leaving Y unchanged.
88:D7F4   8   8   JSL $80887F       ; The writer uses inherited Y as the argument.
88:D7F8   8   8   LDA #$03
88:D7FA   8   8   STA $1F7D         ; The later value three belongs to $1F7D.
88:D7FD   8   8   LDA #$02
88:D7FF   8   8   STA $1F81         ; Set $1F81 to two.
88:D802   8   8   RTS
```

### 88:95DC

Countdown and shared gate before $23

```asm
; Source    M   X   Instruction       Interpretation
88:95DC   8   8   DEC $33
88:95DE   8   8   BNE $88:95F0      ; Skip the optional request when the predecrement stays nonzero.
88:95E0   8   8   LDA #$06
88:95E2   8   8   STA $03           ; Expiry selects tertiary phase six.
88:95E4   8   8   LDA $001F26
88:95E8   8   8   BEQ $88:95F0      ; Bank-zero gate must also be nonzero.
88:95EA   8   8   LDA #$23
88:95EC   8   8   JSL $8087A2       ; Submit $23.
88:95F0   8   8   REP #$31          ; All paths then widen A and X and clear carry.
88:95F2  16  16   LDX #$0080
88:95F5  16  16   LDA $05
88:95F7  16  16   ADC #$FF4C
88:95FA  16  16   CMP $0BAD
88:95FD  16  16   BMI $88:9602
88:95FF  16  16   LDX #$FF80
88:9602  16  16   STX $1A           ; Store the signed horizontal speed after the position comparison.
88:9604  16  16   LDA $0BAD
88:9607  16  16   SEC
88:9608  16  16   SBC #$0020
88:960B  16  16   STA $1E5E
88:960E  16  16   STA $1E60
88:9611  16  16   SEP #$30
88:9613   8   8   RTS
```

### 82:C8F0

Transition request $1E

```asm
; Source    M   X   Instruction       Interpretation
82:C8F0   8   8   LDA #$04
82:C8F2   8   8   STA $01           ; Select primary phase four.
82:C8F4   8   8   STZ $02
82:C8F6   8   8   STZ $03
82:C8F8   8   8   STZ $38
82:C8FA   8   8   STZ $1F1D         ; Clear the shared selector byte.
82:C8FD   8   8   LDA #$1E
82:C8FF   8   8   JSL $8087A2       ; Submit $1E.
82:C903   8   8   JSL $849FFE       ; Continue into another service.
82:C907   8   8   JSL $848EEA       ; Advance sequence before returning.
82:C90B   8   8   RTS
```

### 81:B5F8

Request $1E after health fill

```asm
; Source    M   X   Instruction       Interpretation
81:B5F8   8   8   AND #$7F
81:B5FA   8   8   CMP #$20
81:B5FC   8   8   BCC $81:B613      ; Fewer than 32 low health points returns directly.
81:B5FE   8   8   LDA #$00
81:B600   8   8   JSL $848F07
81:B604   8   8   LDA #$08
81:B606   8   8   STA $02           ; Advance the parent subphase to eight.
81:B608   8   8   LDA $1F26
81:B60B   8   8   BEQ $81:B613      ; Zero gate skips only the request.
81:B60D   8   8   LDA #$1E
81:B60F   8   8   JSL $8087A2       ; Submit $1E before the local return.
81:B613   8   8   RTS
```

### 87:8BF8

Request $1E after a countdown

```asm
; Source    M   X   Instruction       Interpretation
87:8BF8   8   8   DEC $34
87:8BFA   8   8   BNE $87:8C19      ; Nonzero timer returns immediately.
87:8BFC   8   8   JSL $849FFE
87:8C00   8   8   LDA #$04
87:8C02   8   8   STA $01           ; Set primary phase four on expiry.
87:8C04   8   8   STZ $02
87:8C06   8   8   STZ $03
87:8C08   8   8   STZ $35
87:8C0A   8   8   STZ $37
87:8C0C   8   8   STZ $36
87:8C0E   8   8   LDA $1F26
87:8C11   8   8   BEQ $87:8C19      ; Test $1F26 before the request.
87:8C13   8   8   LDA #$1E
87:8C15   8   8   JSL $8087A2       ; Submit $1E, then return.
87:8C19   8   8   RTS
```

### 88:C667

Health threshold before $2A

```asm
; Source    M   X   Instruction       Interpretation
88:C667   8   8   LDA $0B9C
88:C66A   8   8   LSR A
88:C66B   8   8   BCC $88:C686      ; Skip filling on even frame counts.
88:C66D   8   8   LDA #$0C
88:C66F   8   8   JSL $8088CD
88:C673   8   8   LDA $27
88:C675   8   8   AND #$7F
88:C677   8   8   INC A
88:C678   8   8   STA $27
88:C67A   8   8   CMP #$20
88:C67C   8   8   BCC $88:C686      ; Below 32 retain the current subphase.
88:C67E   8   8   LDA #$0C
88:C680   8   8   STA $02           ; Select subphase $0C on reaching 32.
88:C682   8   8   LDA #$1E
88:C684   8   8   STA $33           ; Set thirty visits before the command.
88:C686   8   8   LDA #$80
88:C688   8   8   TSB $27
88:C68A   8   8   JML $8280B4       ; All paths continue to presentation.
```

### 88:CB77

Health threshold before $2B

```asm
; Source    M   X   Instruction       Interpretation
88:CB77   8   8   CMP #$20
88:CB79   8   8   BCC $88:CB83      ; Below 32 skip the transition.
88:CB7B   8   8   LDA #$0A
88:CB7D   8   8   STA $02           ; Select subphase ten.
88:CB7F   8   8   LDA #$1E
88:CB81   8   8   STA $33           ; Arm the thirty-visit countdown.
88:CB83   8   8   LDA #$80
88:CB85   8   8   TSB $27
88:CB87   8   8   RTS
```

### 82:C8DE

Gate for $1E

```asm
; Source    M   X   Instruction       Interpretation
82:C8DE   8   8   CMP #$20
82:C8E0   8   8   BEQ $82:C8F0      ; Equality with 32 selects the transition.
82:C8E2   8   8   INC A
82:C8E3   8   8   ORA #$80
82:C8E5   8   8   STA $27           ; Otherwise increase health and restore the flag.
82:C8E7   8   8   LDA #$0C
82:C8E9   8   8   JSL $8088CD
82:C8ED   8   8   JMP $C907         ; Skip the request and advance sequence.
```

### 88:C58C

Actor subphase table for $23 and $2A

```asm
; Source    M   X   Instruction       Interpretation
88:C58C   8   8   LDX $02
88:C58E   8   8   JMP ($C591,X)     ; Jump through the table at $C591 using the subphase byte offset.
```

### 88:CAD1

Actor subphase table for $2F and $2B

```asm
; Source    M   X   Instruction       Interpretation
88:CAD1   8   8   LDX $02
88:CAD3   8   8   JSR ($CADA,X)     ; Call the selected subphase via the word table at $CADA.
88:CAD6   8   8   JML $8280B4       ; Present on return.
```

## Sources

- `docs/parity/native-code/x1/x1-armored-armadillo.md`
- `docs/parity/native-code/x1/x1-event-06.md`
- `docs/parity/native-code/x1/x1-flame-mammoth.md`
- `docs/parity/native-code/x1/x1-service-8196dc.md`
- `docs/parity/native-code/x1/x1-spark-mandrill.md`
- `docs/parity/native-code/x1/x1-interrupts.md`
- `docs/parity/native-code/x1/x1-service-8088cd.md`
- `tools/parity/audit_x1_intro_music.py`
- `XSharp/Engine/NativeMusic.cs`
- `XSharp.Bosses.X1/Mammoth.cs`
- `XSharp.Bosses.X1/Mandrill.cs`
- `XSharp.Bosses.X1/Armadillo.cs`
- `XSharp.Bosses.X1/X1FortressMusicReturn.cs`

## Open questions

- All 24 indexed direct sites were checked. The index is not a census of every possible caller. None of the twelve sampled selectors takes the zero-header fallback that uses inherited X low. No direct bank $80 call to $87E8 was established. Its byte-width entry is illustrative.
- DB $86 is the startup convention. $87A2 itself does not set DB. Direct callers of $87B0 must already supply suitable direct page and data bank. A wider incoming index loses its high byte at SEP #$30, even though PLP later restores the width.
- The command audit tool discusses Rev 1. The selector offsets, callers, queue gates and port control shown here were read from this revision. No payload content, actual acknowledgement timing or playback was inspected. No hardware, emulator or host execution was performed.
- The value of Y passed through $88:D7F4 was not measured. The instruction stream does not force it to three. No content was read to resolve the final transfer cursor.
