# X1 — Stage nine actor $69, window attempts, re-entry and presentation

X1 USA v1.0, $88:DB7E at headerless file offset $045B7E. The jump in x1-actor-3c rejoins the ordinary presentation call after the first window and portrait requests. The first countdown is a word. Later countdowns are bytes with a separate window-busy sign gate. Each window and portrait gets one independent allocation attempt. An existing encounter state two bypasses both windows and enters the camera gate with a delay of 46.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$01 | 2 | Primary and even substate offsets. | `88:DAD3`, `88:DB15`, `88:DB22`, `88:DB30`, `88:DC70` |
| Actor direct page | +$0C | 2 | Initial word delay, then low byte only. | `88:DB0A`, `88:DB26`, `88:DB46`, `88:DB7A`, `88:DB9B`, `88:DBD2`, `88:DBE7`, `88:DC83` |
| Actor direct page | +$0E | 1 | Visibility independent of queue capacity. | `82:80D6`, `82:80DD` |
| Actor direct page | +$12 | 1 | Queue offset four. | `88:DAEC`, `82:80E1` |
| Actor direct page | +$27 | 1 | Health and high bit. | `88:DAF4`, `88:DC19`, `88:DC2F`, `88:DC3A` |
| Actor direct page | +$30 | 1 | Set at initialization and cleared at combat entry. | `88:DAFE`, `88:DC7A` |
| Low WRAM | $0000 | 9 | Five even scratch bytes. Portrait helper reuses byte zero. | `88:DB56`, `88:DB6A`, `88:DBC1`, `88:D838` |
| Low WRAM | $00EA | 1 | Offset-four queue count. | `82:8135`, `82:8146` |
| Low WRAM | $09E0 | 64 | 32 body addresses. | `82:8141` |
| Low WRAM | $0BD3 | 1 | Player response bit two. | `88:DC45` |
| Low WRAM | $0C16 | 1 | Player lock. | `88:DBFA`, `88:DBFF`, `88:DC7C` |
| Low WRAM | $1E5E | 4 | Requested X limits. | `88:DBF0`, `88:DBF3` |
| Low WRAM | $1F0E | 2 | Active boss D. | `88:DC14` |
| Low WRAM | $1F2C | 1 | Window busy bit seven. | `83:F75D`, `88:DB83`, `88:DBA2`, `88:DBD9` |
| Low WRAM | $1F7D | 1 | Encounter progress. | `88:DB19`, `88:DBE4` |
| Low WRAM | $1F81 | 1 | Checkpoint. | `88:DB10` |
| Group $A8 at $AF:E749 | +$0000 | 2 | Selector $00. Add the word to the group base for $AF:E76B. Initial duration 8, marker $80 and image $00. | `88:DAF8`, `88:DC4E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `88:DAD8` | `E0 DA` | `88` | `88:DAE0` | `88:DAD5` | Offset $00. Setup. |
| `88:DADA` | `30 DB` | `88` | `88:DB30` | `88:DAD5` | Offset $02. Intro. |
| `88:DB36` | `44 DB` | `88` | `88:DB44` | `88:DB32` | Offset $00. First window. |
| `88:DB38` | `83 DB` | `88` | `88:DB83` | `88:DB32` | Offset $02. Player delay. |
| `88:DB3A` | `A2 DB` | `88` | `88:DBA2` | `88:DB32` | Offset $04. Second window. |
| `88:DB3C` | `D9 DB` | `88` | `88:DBD9` | `88:DB32` | Offset $06. Wait. |
| `88:DB3E` | `EE DB` | `88` | `88:DBEE` | `88:DB32` | Offset $08. Camera gate. |
| `88:DB40` | `26 DC` | `88` | `88:DC26` | `88:DB32` | Offset $0A. Fill. |
| `88:DB42` | `6A DC` | `88` | `88:DC6A` | `88:DB32` | Offset $0C. Combat delay. |
| `88:DB03` | `20 D8` | `86` | `86:D820` | `88:DB02` | Body descriptor. |
| `82:80EE` | `35 81` | `82` | `82:8135` | `82:80E7` | Offset four. |
| `88:D809` | `21 83 82` | encoded | `82:8321` | `88:D808` | First available main slot. |
| `80:FBD5` | `D3 DA 88` | encoded | `88:DAD3` | `80:FBD4` | Active slot uses the body dispatcher. |
| `88:DAE1` | `7D 82 82` | encoded | `82:827D` | `88:DAE0` | Actor $69 selects group $A8 and resource $9B from $86:A6B4. |
| `88:DAF9` | `07 8F 84` | encoded | `84:8F07` | `88:DAF8` | Selector zero. |
| `88:DB29` | `2F DB` | `88` | `88:DB2F` | `88:DB28` | Done. |
| `88:DB6E` | `4A F7 83` | encoded | `83:F74A` | `88:DB6D` | Small-pool admission. |
| `88:DB74` | `38 D8 88` | encoded | `88:D838` | `88:DB73` | Separate actor $3C variant nine request even after failed window admission. |
| `88:DB78` | `7E DB` | `88` | `88:DB7E` | `88:DB77` | Join the same presentation tail. |
| `88:DB7F` | `B4 80 82` | encoded | `82:80B4` | `88:DB7E` | Normal bounds and offset-four queue. |
| `88:DB91` | `2F A0 84` | encoded | `84:A02F` | `88:DB90` | Request player action $3E with substep zero. |
| `88:DB99` | `9D DB` | `88` | `88:DB9D` | `88:DB98` | Present. |
| `88:DB9E` | `B4 80 82` | encoded | `82:80B4` | `88:DB9D` | Present even when busy. |
| `88:DBC5` | `4A F7 83` | encoded | `83:F74A` | `88:DBC4` | Attempt small slot. |
| `88:DBCB` | `38 D8 88` | encoded | `88:D838` | `88:DBCA` | Attempt main portrait independently. |
| `88:DBD5` | `B4 80 82` | encoded | `82:80B4` | `88:DBD4` | Present. |
| `88:DBEA` | `B4 80 82` | encoded | `82:80B4` | `88:DBE9` | Present. |
| `88:DC00` | `E6 9F 84` | encoded | `84:9FE6` | `88:DBFF` | Request player action $1E and set $0C16. |
| `88:DC0F` | `21 DC` | `88` | `88:DC21` | `88:DC0E` | Present. |
| `88:DC22` | `B4 80 82` | encoded | `82:80B4` | `88:DC21` | Present. |
| `88:DC3F` | `CD 88 80` | encoded | `80:88CD` | `88:DC3E` | CPU request $0C. |
| `88:DC43` | `65 DC` | `88` | `88:DC65` | `88:DC42` | Present. |
| `88:DC4F` | `07 8F 84` | encoded | `84:8F07` | `88:DC4E` | Restart selector zero. |
| `88:DC62` | `A2 87 80` | encoded | `80:87A2` | `88:DC61` | Conditional CPU command. |
| `88:DC66` | `B4 80 82` | encoded | `82:80B4` | `88:DC65` | Present. |
| `88:DC7D` | `FE 9F 84` | encoded | `84:9FFE` | `88:DC7C` | Release player action and lock. |
| `88:DC81` | `85 DC` | `88` | `88:DC85` | `88:DC80` | Join final tick. |
| `88:DC86` | `EA 8E 84` | encoded | `84:8EEA` | `88:DC85` | Tick even on release. |
| `88:DC8A` | `B4 80 82` | encoded | `82:80B4` | `88:DC89` | Present. |
| `83:F74B` | `D3 82 82` | encoded | `82:82D3` | `83:F74A` | Claim a small slot. |
| `88:D83C` | `21 83 82` | encoded | `82:8321` | `88:D83B` | Claim one main slot. |
| `AF:A1F8` | `49 E7 AF` | encoded | `AF:E749` | `88:DAF8` | Group $A8. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:D808

Actor request from x1-actor-66. M8/X8, DBR $86 and binary mode.

```asm
; Source    M   X   Instruction       Interpretation
88:D808   8   8   JSL $828321       ; First available main slot.
```

### 88:D80C

Allocator returns M8/X16.

```asm
; Source    M   X   Instruction       Interpretation
88:D80C   8  16   BNE $88:D824      ; Failure skips all writes.
88:D80E   8  16   INC $0000,X
88:D811   8  16   LDA #$69
88:D813   8  16   STA $000A,X       ; Actor $69.
88:D816   8  16   REP #$20
88:D818  16  16   LDA #$0B30
88:D81B  16  16   STA $0005,X       ; Integer X = 2864.
88:D81E  16  16   LDA #$059B
88:D821  16  16   STA $0008,X       ; Integer Y = 1435.
88:D824  16  16   SEP #$30
88:D826   8   8   RTL
```

### 80:FBD4

Main actor D.

```asm
; Source    M   X   Instruction       Interpretation
80:FBD4   8   8   JSL $88DAD3       ; Active slot uses the body dispatcher.
80:FBD8   8   8   RTS
```

### 88:DAD3

Primary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:DAD3   8   8   LDX $01
88:DAD5   8   8   JMP ($DAD8,X)     ; Offsets zero for initialization, two for intro.
```

### 88:DAE0

Setup in x1-pool-f793-2e.

```asm
; Source    M   X   Instruction       Interpretation
88:DAE0   8   8   JSL $82827D       ; Actor $69 selects group $A8 and resource $9B from $86:A6B4.
88:DAE4   8   8   LDA $11
88:DAE6   8   8   AND #$0E
88:DAE8   8   8   STA $34
88:DAEA   8   8   LDA #$04
88:DAEC   8   8   STA $12           ; Presentation offset four.
88:DAEE   8   8   LDA #$08
88:DAF0   8   8   STA $26
88:DAF2   8   8   LDA #$20
88:DAF4   8   8   STA $27           ; Initial health byte 32.
88:DAF6   8   8   LDA #$00
88:DAF8   8   8   JSL $848F07       ; Selector zero.
88:DAFC   8   8   LDA #$01
88:DAFE   8   8   STA $30           ; Set +$30.
88:DB00   8   8   REP #$20
88:DB02  16   8   LDA #$D820
88:DB05  16   8   STA $20           ; Body descriptor.
88:DB07  16   8   LDA #$0064
88:DB0A  16   8   STA $0C           ; Word countdown 100.
88:DB0C  16   8   SEP #$20
88:DB0E   8   8   LDA #$01
88:DB10   8   8   STA $1F81         ; Checkpoint one.
88:DB13   8   8   LDA #$02
88:DB15   8   8   STA $01           ; Primary two.
88:DB17   8   8   STZ $38
88:DB19   8   8   LDA $1F7D
88:DB1C   8   8   CMP #$02
88:DB1E   8   8   BNE $88:DB2B      ; Only exact encounter value two skips the windows.
88:DB20   8   8   LDA #$08
88:DB22   8   8   STA $02           ; Re-entry at substate eight.
88:DB24   8   8   LDA #$2E
88:DB26   8   8   STA $0C           ; Replace low countdown with 46.
88:DB28   8   8   JMP $DB2F         ; Done.
```

### 88:DB2B

Normal entry.

```asm
; Source    M   X   Instruction       Interpretation
88:DB2B   8   8   LDA #$00
88:DB2D   8   8   STA $02           ; Substate zero.
88:DB2F   8   8   RTL
```

### 88:DB30

Primary two.

```asm
; Source    M   X   Instruction       Interpretation
88:DB30   8   8   LDX $02
88:DB32   8   8   JSR ($DB36,X)     ; One short substate call per scheduled visit.
88:DB35   8   8   RTL
```

### 88:DB44

Substate zero.

```asm
; Source    M   X   Instruction       Interpretation
88:DB44   8   8   REP #$20
88:DB46  16   8   LDA $0C
88:DB48  16   8   BNE $88:DB7A      ; Old nonzero word goes to decrement. A value of one still delays admission.
88:DB4A  16   8   SEP #$20
88:DB4C   8   8   LDA #$02
88:DB4E   8   8   STA $02           ; Commit substate two before requests.
88:DB50   8   8   LDA #$3C
88:DB52   8   8   STA $0C           ; Seed byte delay 60.
88:DB54   8   8   LDA #$80
88:DB56   8   8   STA $0000         ; Center X 128.
88:DB59   8   8   LDA #$50
88:DB5B   8   8   STA $0002         ; Center Y 80.
88:DB5E   8   8   LDA #$58
88:DB60   8   8   STA $0004         ; Width parameter 88.
88:DB63   8   8   LDA #$30
88:DB65   8   8   STA $0006         ; Height parameter 48.
88:DB68   8   8   LDA #$1A
88:DB6A   8   8   STA $0008         ; Window ID $1A.
88:DB6D   8   8   JSL $83F74A       ; Small-pool admission.
88:DB71   8   8   LDA #$09
88:DB73   8   8   JSL $88D838       ; Separate actor $3C variant nine request even after failed window admission.
88:DB77   8   8   JMP $DB7E         ; Join the same presentation tail.
```

### 88:DB7A

Old nonzero word.

```asm
; Source    M   X   Instruction       Interpretation
88:DB7A  16   8   DEC $0C           ; Word decrement. Ignore the window-busy byte in this state.
88:DB7C  16   8   SEP #$20
```

### 88:DB7E

Shared tail in byte mode.

```asm
; Source    M   X   Instruction       Interpretation
88:DB7E   8   8   JSL $8280B4       ; Normal bounds and offset-four queue.
88:DB82   8   8   RTS               ; RTS to $88:DB35 with M8/X8, D and DBR intact. A and X scratch. Carry reports screen rejection or a full queue.
```

### 88:DB83

Substate two.

```asm
; Source    M   X   Instruction       Interpretation
88:DB83   8   8   LDA $1F2C
88:DB86   8   8   BMI $88:DB9D      ; Busy sign freezes countdown.
88:DB88   8   8   LDA $0C
88:DB8A   8   8   BNE $88:DB9B      ; Only decrement a nonzero byte.
88:DB8C   8   8   LDA #$04
88:DB8E   8   8   STA $02
88:DB90   8   8   JSL $84A02F       ; Request player action $3E with substep zero.
88:DB94   8   8   LDA #$50
88:DB96   8   8   STA $0C           ; Seed byte delay 80.
88:DB98   8   8   JMP $DB9D         ; Present.
```

### 88:DB9B

Delay or hold.

```asm
; Source    M   X   Instruction       Interpretation
88:DB9B   8   8   DEC $0C           ; Byte decrement.
88:DB9D   8   8   JSL $8280B4       ; Present even when busy.
88:DBA1   8   8   RTS
```

### 88:DBA2

Substate four.

```asm
; Source    M   X   Instruction       Interpretation
88:DBA2   8   8   LDA $1F2C
88:DBA5   8   8   BMI $88:DBD4      ; Busy sign freezes countdown.
88:DBA7   8   8   LDA $0C
88:DBA9   8   8   BNE $88:DBD2      ; Pretest byte.
88:DBAB   8   8   LDA #$80
88:DBAD   8   8   STA $0000
88:DBB0   8   8   LDA #$50
88:DBB2   8   8   STA $0002
88:DBB5   8   8   LDA #$58
88:DBB7   8   8   STA $0004
88:DBBA   8   8   LDA #$30
88:DBBC   8   8   STA $0006
88:DBBF   8   8   LDA #$1B
88:DBC1   8   8   STA $0008         ; Same geometry, window $1B.
88:DBC4   8   8   JSL $83F74A       ; Attempt small slot.
88:DBC8   8   8   LDA #$09
88:DBCA   8   8   JSL $88D838       ; Attempt main portrait independently.
88:DBCE   8   8   LDA #$06
88:DBD0   8   8   STA $02           ; Set six regardless of success.
88:DBD2   8   8   DEC $0C           ; Fall through and decrement. On the request visit zero wraps to $FF.
88:DBD4   8   8   JSL $8280B4       ; Present.
88:DBD8   8   8   RTS
```

### 88:DBD9

Substate six from x1-event-0c.

```asm
; Source    M   X   Instruction       Interpretation
88:DBD9   8   8   LDA $1F2C
88:DBDC   8   8   BMI $88:DBE9      ; Only the busy sign delays transition. Ignore +$0C.
88:DBDE   8   8   LDA #$08
88:DBE0   8   8   STA $02
88:DBE2   8   8   LDA #$02
88:DBE4   8   8   STA $1F7D         ; Publish encounter state two.
88:DBE7   8   8   STZ $0C           ; Zero the countdown.
88:DBE9   8   8   JSL $8280B4       ; Present.
88:DBED   8   8   RTS
```

### 88:DBEE

Substate eight.

```asm
; Source    M   X   Instruction       Interpretation
88:DBEE   8   8   REP #$20
88:DBF0  16   8   LDA $1E60
88:DBF3  16   8   CMP $1E5E
88:DBF6  16   8   BNE $88:DC1F      ; Unequal requested X limits freeze the entire gate.
88:DBF8  16   8   SEP #$20
88:DBFA   8   8   LDA $0C16
88:DBFD   8   8   BNE $88:DC08      ; Existing lock skips the new request.
88:DBFF   8   8   JSL $849FE6       ; Request player action $1E and set $0C16.
88:DC03   8   8   LDA #$01
88:DC05   8   8   STA $1F49         ; Publish lock request.
88:DC08   8   8   LDA $0C
88:DC0A   8   8   BEQ $88:DC11      ; Old zero proceeds.
88:DC0C   8   8   DEC $0C           ; Count down the re-entry delay.
88:DC0E   8   8   JMP $DC21         ; Present.
```

### 88:DC11

Camera ready.

```asm
; Source    M   X   Instruction       Interpretation
88:DC11   8   8   REP #$20
88:DC13  16   8   TDC
88:DC14  16   8   STA $1F0E         ; Publish this actor as boss.
88:DC17  16   8   SEP #$20
88:DC19   8   8   STZ $27           ; Clear health byte for fill.
88:DC1B   8   8   LDA #$0A
88:DC1D   8   8   STA $02           ; Next substate ten.
88:DC1F   8   8   SEP #$20
88:DC21   8   8   JSL $8280B4       ; Present.
88:DC25   8   8   RTS
```

### 88:DC26

Substate ten.

```asm
; Source    M   X   Instruction       Interpretation
88:DC26   8   8   STZ $1F49         ; Clear $1F49 even on even clock.
88:DC29   8   8   LDA $0B9C
88:DC2C   8   8   LSR A
88:DC2D   8   8   BCC $88:DC65      ; Update health on odd global clock.
88:DC2F   8   8   LDA $27
88:DC31   8   8   AND #$7F
88:DC33   8   8   CMP #$20
88:DC35   8   8   BEQ $88:DC45      ; Check full before increment.
88:DC37   8   8   INC A
88:DC38   8   8   ORA #$80
88:DC3A   8   8   STA $27           ; Set high bit on each increment.
88:DC3C   8   8   LDA #$0C
88:DC3E   8   8   JSL $8088CD       ; CPU request $0C.
88:DC42   8   8   JMP $DC65         ; Present.
```

### 88:DC45

Already full on odd clock.

```asm
; Source    M   X   Instruction       Interpretation
88:DC45   8   8   LDA $0BD3
88:DC48   8   8   AND #$04
88:DC4A   8   8   BEQ $88:DC65      ; Wait for player response bit two.
88:DC4C   8   8   LDA #$00
88:DC4E   8   8   JSL $848F07       ; Restart selector zero.
88:DC52   8   8   LDA #$0C
88:DC54   8   8   STA $02           ; Next substate twelve.
88:DC56   8   8   LDA #$10
88:DC58   8   8   STA $0C           ; Seed 16.
88:DC5A   8   8   LDA $1F26
88:DC5D   8   8   BEQ $88:DC65
88:DC5F   8   8   LDA #$24
88:DC61   8   8   JSL $8087A2       ; Conditional CPU command.
88:DC65   8   8   JSL $8280B4       ; Present.
88:DC69   8   8   RTS
```

### 88:DC6A

Substate twelve.

```asm
; Source    M   X   Instruction       Interpretation
88:DC6A   8   8   LDA $0C
88:DC6C   8   8   BNE $88:DC83      ; Old countdown test.
88:DC6E   8   8   LDA #$04
88:DC70   8   8   STA $01           ; Enter primary four.
88:DC72   8   8   LDA #$00
88:DC74   8   8   STA $02
88:DC76   8   8   STZ $03
88:DC78   8   8   STZ $38
88:DC7A   8   8   STZ $30           ; Clear +$30.
88:DC7C   8   8   JSL $849FFE       ; Release player action and lock.
88:DC80   8   8   JMP $DC85         ; Join final tick.
```

### 88:DC83

Final presentation.

```asm
; Source    M   X   Instruction       Interpretation
88:DC83   8   8   DEC $0C           ; Decrement.
88:DC85   8   8   JSL $848EEA       ; Tick even on release.
88:DC89   8   8   JSL $8280B4       ; Present.
88:DC8D   8   8   RTS
```

### 83:F74A

Window request.

```asm
; Source    M   X   Instruction       Interpretation
83:F74A   8   8   JSL $8282D3       ; Claim a small slot.
```

### 83:F74E

Small-pool result.

```asm
; Source    M   X   Instruction       Interpretation
83:F74E   8  16   BNE $83:F77E      ; Failure skips the global writes too.
83:F750   8  16   INC $0000,X
83:F753   8  16   LDA #$2A
83:F755   8  16   STA $000A,X       ; Small $2A.
83:F758   8  16   STA $1F3B         ; Publish $2A.
83:F75B   8  16   LDA #$80
83:F75D   8  16   TSB $1F2C         ; Set busy bit only on success.
83:F760   8  16   LDA $0000
83:F763   8  16   STA $0004,X
83:F766   8  16   LDA $0002
83:F769   8  16   STA $0005,X
83:F76C   8  16   LDA $0004
83:F76F   8  16   STA $0007,X
83:F772   8  16   LDA $0006
83:F775   8  16   STA $0008,X
83:F778   8  16   LDA $0008
83:F77B   8  16   STA $0006,X       ; Child +$06 receives the window ID.
83:F77E   8  16   SEP #$10
83:F780   8   8   RTL
```

### 88:D838

Portrait request.

```asm
; Source    M   X   Instruction       Interpretation
88:D838   8   8   STA $0000         ; Save variant independently, overwriting the X argument after the window call.
88:D83B   8   8   JSL $828321       ; Claim one main slot.
```

### 88:D83F

Main-pool result.

```asm
; Source    M   X   Instruction       Interpretation
88:D83F   8  16   BNE $88:D84F
88:D841   8  16   INC $0000,X
88:D844   8  16   LDA #$3C
88:D846   8  16   STA $000A,X       ; ID $3C.
88:D849   8  16   LDA $0000
88:D84C   8  16   STA $000B,X       ; Variant nine on these two paths.
88:D84F   8  16   SEP #$10
88:D851   8   8   RTL
```

### 82:80B4

Presentation bounds.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Require relative integer X in [-32,288).
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; And Y in [-16,240).
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Clear visibility on failure.
82:80D8   8   8   RTL
```

### 82:80D9

Within bounds.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9   8   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Set visibility $81 before capacity check.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Actor uses offset four.
```

### 82:8135

Offset four.

```asm
; Source    M   X   Instruction       Interpretation
82:8135   8   8   LDA $00EA
82:8138   8   8   CMP #$20
82:813A   8   8   BCS $82:8149      ; Reject when counter is already 32 or above.
82:813C   8   8   ASL A
82:813D   8   8   TAX
82:813E   8   8   REP #$20
82:8140  16   8   TDC
82:8141  16   8   STA $09E0,X       ; Store the current D word.
82:8144  16   8   SEP #$20
82:8146   8   8   INC $00EA         ; Increment counter. Carry remains clear on successful submission.
82:8149   8   8   RTL
```

## Sources

- `docs/parity/native-code/x1/x1-actor-3c.md`
- `docs/parity/native-code/x1/x1-actor-66.md`
- `docs/parity/native-code/x1/x1-event-0c.md`
- `docs/parity/native-code/x1/x1-pool-f793-2e.md`
- `docs/parity/native-code/x1/x1-capsule.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Vile/Vile.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Vile/RideArmorVile.cs`
- `XSharp/Engine/Players/X1CapsuleDialogueWindowControl.cs`
- `tools/parity/test_x1_banks07_08.py`

## Open questions

- Regression case. Number actor visits from one after setup and clear busy immediately after each request. Expect window $1A on 101, player $3E on 162, window $1B on 243, encounter state two on 244. Deny either or both pools. The same attempts occur. On re-entry, compare unequal limits to 47 equal-limit visits, then 32 odd-clock health increments, another odd visit with player response bit two, and 17 visits before primary four.
- BaseEngine explicitly routes $66 and $67 to Vile and RideArmorVile. The same switch has no $69 entry. The empty subclasses and the separate capsule dialogue control do not establish this dynamic producer, its busy gate, two pools or camera-dependent re-entry. Preserve the actor IDs when comparing host identities.
- The tests explicitly model busy release and leave admitted slots occupied. They exercise both native allocation helpers and presentation. They do not run the dialogue scheduler, determine live portrait lifetime or establish a frame count in the stage. This sequence is X1-specific.
