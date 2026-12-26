# X2 — Agile Flyer attack launch and companion synchronization

Type 3 $5D has no direct stage tuples. The stage $0B type 3 $59 owner catalogued as Agile Flyer can allocate it in combat step $0C. On its fourth startup dispatch the child raises $1F57. The owner then attempts six companions in a separate pool. The final descriptor marks a publisher which clears $1F57 and supplies X, Y and VX at exact target X. The child flies, speeds up after a three-step cycle change and ends on contact or culling. Release writes $FF for the owner poll.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 $5D, D | +$00 | 1 | Activation byte set via the allocated X pointer, then cleared at release. | `15:F42B`, `00:DB5E` |
| Type 3 $5D, D | +$01 | 1 | Even byte offset for initialization, main processing and release. | `29:B5A3`, `29:B602`, `29:B6C6`, `29:B6D2` |
| Type 3 $5D, D | +$02 | 1 | Startup step zero or two. Reused for active wait zero, flight two and terminal four. | `29:B5F4`, `29:B604`, `29:B63D`, `29:B74F` |
| Type 3 $5D, D | +$03 | 1 | Flight offset zero, two, four or six. Reset on launch and terminal entry. | `29:B63F`, `29:B671`, `29:B694`, `29:B6B2`, `29:B751` |
| Type 3 $5D, D | +$05 | 2 | Integer X copied from shared origin plus eight if VX is nonnegative, minus eight otherwise. | `29:B61F`, `29:B625`, `29:B628` |
| Type 3 $5D, D | +$08 | 2 | Integer Y copied without displacement. | `29:B62E`, `29:B631` |
| Type 3 $5D, D | +$0A | 1 | Selector $5D in the $FB8E directory. | `15:F430`, `80:D221` |
| Type 3 $5D, D | +$11 | 1 | Flags initialized to $29. Set bits $30 at transition. | `29:B5BD`, `29:B684` |
| Type 3 $5D, D | +$12 | 1 | Queue selector two. | `29:B5C3` |
| Type 3 $5D, D | +$16 | 1 | Group $99 before sequence zero. | `29:B5E8`, `29:B5EC` |
| Type 3 $5D, D | +$1A | 2 | Signed VX copied from launch record. High byte used by acceleration sign tests. | `29:B62A`, `29:B754`, `29:B75A` |
| Type 3 $5D, D | +$1C | 2 | VY starts at zero. | `29:B62C` |
| Type 3 $5D, D | +$1E | 1 | Vertical acceleration magnitude starts at zero and later becomes sixteen. | `29:B639`, `29:B68A` |
| Type 3 $5D, D | +$1F | 1 | Horizontal acceleration magnitude sixteen. | `29:B637`, `29:B688` |
| Type 3 $5D, D | +$20 | 2 | Near descriptor $06:DAA0. | `29:B5DD` |
| Type 3 $5D, D | +$26 | 1 | Contact damage six. | `29:B5CF` |
| Type 3 $5D, D | +$27 | 1 | One initial HP. | `29:B5CB` |
| Type 3 $5D, D | +$28 | 1 | Response row $0C. | `29:B5C7` |
| Type 3 $5D, D | +$31 | 2 | Near pointer $A4D1 used by $08:CA5C under temporary DB $05. | `29:B5D8`, `29:B766` |
| Type 3 $5D, D | +$33 | 1 | Modulo-three index used by startup, size changes and transfer selection. | `29:B5F0`, `29:B5F7`, `29:B65A`, `29:B7C2`, `29:B7E5`, `29:B7ED` |
| Type 3 $5D, D | +$35 | 2 | Orientation input. Starts at zero and is complemented then masked to nine bits. | `29:B5D3`, `29:B76C`, `29:B771` |
| Type 3 $5D, D | +$37 | 2 | Scale word. Two descent rates and exact threshold tests. | `29:B5E2`, `29:B666`, `29:B6A7`, `29:B7A8` |
| Type 3 $5D, D | +$3C | 1 | Masked player HP saved across contact. | `29:B734`, `29:B73F` |
| Type 3 $5D, D | +$3D | 1 | 45 attempts until retirement after contact. Each consumes one count regardless of success. | `29:B74B`, `29:B6CC` |
| Type 3 $59, D | +$02 | 1 | Combat selector $0C enters the attack. Reset on allocation failure or negative terminal flag. | `15:F210`, `15:F1A4`, `15:F4A2` |
| Type 3 $59, D | +$03 | 1 | Attack substate zero, two or four. | `15:F417`, `15:F437`, `15:F496`, `15:F4A4` |
| Type 3 $59, D | +$33 | 1 | Polling countdown. One initially, then eight on recheck. | `15:F492`, `15:F499`, `15:F515` |
| Pool $1318 ID $2A subtype six, D | +$37 | 1 | Lower bits select an eight-byte row. Only bit seven set may publish. | `15:F470`, `29:CE52`, `29:CE90` |
| Pool $1318 ID $2A subtype six, D | +$38 | 2 | Target X requires exact equality after movement. | `29:CE78`, `29:CEAE` |
| Shared low WRAM | $1F57 | 1 | Owner resets to zero, child signals one, marked companion signals zero, child finally writes $FF. | `15:F422`, `29:B5FD`, `15:F43E`, `29:CEB4`, `29:B612`, `29:B6D7`, `15:F49D` |
| Shared low WRAM | $1F58 | 2 | Integer origin X. | `29:CEBB`, `29:B625` |
| Shared low WRAM | $1F5A | 2 | Integer origin Y. | `29:CEC0`, `29:B62E` |
| Shared low WRAM | $1F5C | 2 | Signed launch velocity X. | `29:CEC5`, `29:B61C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `15:F005` | `0B F0` | `15` | `15:F00B` | `15:F002` | Owner subtype zero from stage $0B placement index 104. |
| `15:F012` | `72 F1` | `15` | `15:F172` | `15:F00D` | Owner main state two reaches combat. |
| `15:F1AA` | `52 D7 08` | encoded | `08:D752` | `15:F1A9` | Perform shared contact after the action. |
| `15:F1AE` | `8C F5` | `15` | `15:F58C` | `15:F1AD` | Continue through the owner tail. |
| `15:F1B2` | `EC F1` | `15` | `15:F1EC` | `15:F1A6` | Owner combat step two selects the next action. |
| `15:F1BC` | `17 F4` | `15` | `15:F417` | `15:F1A6` | Combat offset $0C selects the three-step launch controller. |
| `15:F1F1` | `42 CB 08` | encoded | `08:CB42` | `15:F1F0` | Random draw. |
| `15:F205` | `42 CB 08` | encoded | `08:CB42` | `15:F204` | Random draw. |
| `15:F41C` | `22 F4` | `15` | `15:F422` | `15:F419` | Owner launch step zero requests $5D. |
| `15:F41E` | `3E F4` | `15` | `15:F43E` | `15:F419` | Owner step two waits for readiness and requests the companion group. |
| `15:F420` | `99 F4` | `15` | `15:F499` | `15:F419` | Owner step four periodically polls the terminal sign. |
| `15:F426` | `E5 DA 00` | encoded | `00:DAE5` | `15:F425` | Return A8 and X16, Z set on success. |
| `15:F444` | `42 CB 08` | encoded | `08:CB42` | `15:F443` | Draw a row selector and keep three bits. |
| `15:F463` | `30 F8` | `15` | `15:F830` | `15:F462` | Attempt an ID $2A subtype six allocation. |
| `15:F4A8` | `13 F5` | `15` | `15:F513` | `15:F4A7` | Refresh motion and poll interval. |
| `15:F4AB` | `AF D9 00` | encoded | `00:D9AF` | `15:F4AA` | Integrate owner motion. |
| `15:F518` | `42 CB 08` | encoded | `08:CB42` | `15:F517` | Sample a direction. |
| `15:F834` | `1C DB 00` | encoded | `00:DB1C` | `15:F833` | Try the separate $1318 pool. |
| `29:B5A8` | `AE B5` | `29` | `29:B5AE` | `29:B5A5` | Main action +$00, program-bank word. |
| `29:B5AA` | `07 B6` | `29` | `29:B607` | `29:B5A5` | Main action +$02, program-bank word. |
| `29:B5AC` | `D5 B6` | `29` | `29:B6D5` | `29:B5A5` | Main action +$04, program-bank word. |
| `29:B5B4` | `66 B7` | `29` | `29:B766` | `29:B5B3` | Also runs on the update that signals readiness. |
| `29:B5B7` | `BB B5` | `29` | `29:B5BB` | `29:B5B0` | Startup +$00, program-bank word. |
| `29:B5B9` | `F7 B5` | `29` | `29:B5F7` | `29:B5B0` | Startup +$02, program-bank word. |
| `29:B5ED` | `90 C6 08` | encoded | `08:C690` | `29:B5EC` | Initialize sequence zero. |
| `29:B60C` | `12 B6` | `29` | `29:B612` | `29:B609` | Active phase +$00, program-bank word. |
| `29:B60E` | `42 B6` | `29` | `29:B642` | `29:B609` | Active phase +$02, program-bank word. |
| `29:B610` | `C9 B6` | `29` | `29:B6C9` | `29:B609` | Active phase +$04, program-bank word. |
| `29:B648` | `66 B7` | `29` | `29:B766` | `29:B647` | Advance the cycle after movement even when it changed +$01 or +$02. |
| `29:B64B` | `59 D8 00` | encoded | `00:D859` | `29:B64A` | Tail transfer to the visibility queue without another phase test. |
| `29:B64E` | `56 B6` | `29` | `29:B656` | `29:B644` | Flight subphase +$00, program-bank word. |
| `29:B650` | `74 B6` | `29` | `29:B674` | `29:B644` | Flight subphase +$02, program-bank word. |
| `29:B652` | `97 B6` | `29` | `29:B697` | `29:B644` | Flight subphase +$04, program-bank word. |
| `29:B654` | `B7 B6` | `29` | `29:B6B7` | `29:B644` | Flight subphase +$06, program-bank word. |
| `29:B657` | `54 B7 29` | encoded | `29:B754` | `29:B656` | Choose acceleration opposing horizontal speed and integrate. |
| `29:B675` | `54 B7 29` | encoded | `29:B754` | `29:B674` | Integrate under the first sign rule. |
| `29:B67F` | `87 DF 08` | encoded | `08:DF87` | `29:B67E` | Pass duration $3C to the shared control helper. |
| `29:B68F` | `1E 85 00` | encoded | `00:851E` | `29:B68E` | Issue a shared command. |
| `29:B698` | `5A B7 29` | encoded | `29:B75A` | `29:B697` | Accelerate along the horizontal sign and integrate with vertical acceleration. |
| `29:B6B5` | `2F B7` | `29` | `29:B72F` | `29:B6B4` | All paths now test contact. |
| `29:B6B8` | `5A B7 29` | encoded | `29:B75A` | `29:B6B7` | Integrate before culling. |
| `29:B6BC` | `13 D8 00` | encoded | `00:D813` | `29:B6BB` | Accept camera-relative X -64..319 and Y -64..287. |
| `29:B6C2` | `2F B7` | `29` | `29:B72F` | `29:B6C1` | Inside the window test contact. |
| `29:B6CA` | `DE B6` | `29` | `29:B6DE` | `29:B6C9` | One effect attempt precedes each decrement. |
| `29:B6DB` | `5C DB 00` | encoded | `00:DB5C` | `29:B6DA` | Local record release without an external placement latch write. |
| `29:B6DF` | `42 CB 08` | encoded | `08:CB42` | `29:B6DE` | One unconditional random draw. |
| `29:B6E9` | `1E 85 00` | encoded | `00:851E` | `29:B6E8` | Submit the command. |
| `29:B6ED` | `97 DA 00` | encoded | `00:DA97` | `29:B6EC` | Search the $1818 pool. Returns with byte A and word indexes. |
| `29:B70C` | `20 B7` | `29` | `29:B720` | `29:B70B` | Get signed random X offset. |
| `29:B715` | `20 B7` | `29` | `29:B720` | `29:B714` | Draw Y independently. |
| `29:B721` | `42 CB 08` | encoded | `08:CB42` | `29:B720` | The draw preserves the word-width caller. |
| `29:B737` | `52 D7 08` | encoded | `08:D752` | `29:B736` | Check player and ride contact. |
| `29:B744` | `9A D7 08` | encoded | `08:D79A` | `29:B743` | Otherwise check weapons. |
| `29:B75F` | `19 D9 00` | encoded | `00:D919` | `29:B75E` | Subtract +$1F from VX and +$1E from VY before integrating. |
| `29:B763` | `3A D9 00` | encoded | `00:D93A` | `29:B762` | Add +$1F to VX and subtract +$1E from VY before integrating. The shared helper returns to the long-call site. |
| `29:B767` | `5C CA 08` | encoded | `08:CA5C` | `29:B766` | The shared lookup uses +$31 and restores byte widths. |
| `29:B7D9` | `80 26 7E` | encoded | `7E:2680` | `29:B7D8` | Call the WRAM service with A=3, X=1 and Y=0. |
| `29:B7E2` | `9B E3 08` | encoded | `08:E39B` | `29:B7E1` | Transfer helper returns through SEP #$30. |
| `29:B7F2` | `03 E3 08` | encoded | `08:E303` | `29:B7F1` | One further update runs on wrap. |
| `29:CCE1` | `33 CE` | `29` | `29:CE33` | `29:CCD8` | Companion subtype six. |
| `29:CD33` | `67 DB 00` | encoded | `00:DB67` | `29:CD32` | Clear extended record header. |
| `29:CE38` | `3E CE` | `29` | `29:CE3E` | `29:CE35` | Companion phase +$00, program-bank word. |
| `29:CE3A` | `8E CE` | `29` | `29:CE8E` | `29:CE35` | Companion phase +$02, program-bank word. |
| `29:CE3C` | `32 CD` | `29` | `29:CD32` | `29:CE35` | Companion phase +$04, program-bank word. |
| `29:CE84` | `90 C6 08` | encoded | `08:C690` | `29:CE83` | Initialize sequence ten. |
| `29:CE93` | `13 D8 00` | encoded | `00:D813` | `29:CE92` | Companions with bit seven clear. |
| `29:CE99` | `73 C6 08` | encoded | `08:C673` | `29:CE98` | Companions with bit seven clear. |
| `29:CE9D` | `AF D9 00` | encoded | `00:D9AF` | `29:CE9C` | Integrate before queue. |
| `29:CEA3` | `73 C6 08` | encoded | `08:C673` | `29:CEA2` | Marked companion publishes the launch words. |
| `29:CEA7` | `AF D9 00` | encoded | `00:D9AF` | `29:CEA6` | Integrate first. |
| `29:CECF` | `59 D8 00` | encoded | `00:D859` | `29:CECE` | Queue on both matching and nonmatching movement updates. |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Active records dispatch here. |
| `80:D1CE` | `11 D2` | `80` | `80:D211` | `80:D1CD` | Dispatch with D at this slot. |
| `80:FA8B` | `6A FB` | `80` | `80:FB6A` | `80:D1BE` | Selector $2A in the separate companion pool. |
| `80:FB6B` | `D6 CC 29` | encoded | `29:CCD6` | `80:FB6A` | Long call for ID $2A. |
| `80:FC40` | `17 FE` | `80` | `80:FE17` | `80:D225` | Type 3 selector $59 is the placed owner. Its doubled index is $B2. |
| `80:FC48` | `2B FE` | `80` | `80:FE2B` | `80:D225` | Type 3 selector $5D, doubled byte index $BA at $80:FB8E. |
| `80:FE18` | `00 F0 15` | encoded | `15:F000` | `80:FE17` | Call selector $59. |
| `80:FE2C` | `A3 B5 29` | encoded | `29:B5A3` | `80:FE2B` | Call the bank $29 controller with byte A and indexes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DA97

Probe the effect pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30
00:DA99  16  16   LDX #$1818        ; Forty $20-byte records start at $1818.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; Zero header returns success.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Repeat to exclusive end $1D18.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; A8 one on failure, X16.
00:DAB0   8  16   RTL
```

### 00:DAE5

Probe the type 3 pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8   8   REP #$30
00:DAE7  16  16   LDX #$0D18        ; Begin at $0D18.
00:DAEA  16  16   LDA $0000,X
00:DAED  16  16   BEQ $00:DAFF      ; Zero header selects the shared success return.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Advance by $40.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8
00:DAF8  16  16   BCC $00:DAEA      ; Exclusive end $10D8.
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; A8 one on failure, X16.
00:DAFE   8  16   RTL
```

### 00:DAFF

Common allocation success.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z, retaining a word index X.
00:DB01   8  16   RTL
```

### 00:DB1C

Search the companion pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8  16   REP #$30
00:DB1E  16  16   LDX #$1318        ; Start at $1318.
00:DB21  16  16   LDA $0000,X       ; Probe record header.
00:DB24  16  16   BEQ $00:DAFF      ; Free returns through the shared success exit.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Repeat at $40 stride below $1518.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Failure returns one in byte A.
00:DB35   8  16   RTL
```

### 00:DB5C

Release the attack.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear active and state bytes.
00:DB60  16   8   STZ $02           ; Clear both substate bytes.
00:DB62  16   8   STZ $0E           ; Clear the flag pair.
00:DB64  16   8   SEP #$20          ; Restore byte A.
00:DB66   8   8   RTL
```

### 00:DB67

Release the companion.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear active and state bytes.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E
00:DB6F  16   8   STZ $2C           ; Also clear +$2C..2D.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 15:F000

Select owner subtype.

```asm
; Source    M   X   Instruction       Interpretation
15:F000   8   8   LDX $0B
15:F002   8   8   JMP ($F005,X)     ; Placed subtype zero uses the first word.
```

### 15:F00B

Choose main owner state.

```asm
; Source    M   X   Instruction       Interpretation
15:F00B   8   8   LDX $01
15:F00D   8   8   JMP ($F010,X)     ; State two selects combat.
```

### 15:F172

Dispatch owner combat action.

```asm
; Source    M   X   Instruction       Interpretation
15:F172   8   8   LDA $09FF
15:F175   8   8   AND #$7F
15:F177   8   8   BNE $15:F17D      ; Check remaining player HP.
15:F179   8   8   LDA #$01
15:F17B   8   8   STA $30
15:F17D   8   8   LDA $37
15:F17F   8   8   BNE $15:F18A
15:F181   8   8   STZ $00CB
15:F184   8   8   STZ $00CC
15:F187   8   8   STZ $00CD
15:F18A   8   8   REP #$20
15:F18C  16   8   LDA $08
15:F18E  16   8   SEC
15:F18F  16   8   SBC $09E0
15:F192  16   8   BMI $15:F1A2
15:F194  16   8   CMP #$0080
15:F197  16   8   BCC $15:F1A2
15:F199  16   8   LDA $08
15:F19B  16   8   SEC
15:F19C  16   8   SBC #$0080
15:F19F  16   8   STA $09E0         ; Clamp the working vertical coordinate.
15:F1A2  16   8   SEP #$20          ; Restore byte A.
15:F1A4   8   8   LDX $02
15:F1A6   8   8   JSR ($F1B0,X)     ; Select by +$02. Step $0C requests this attack.
15:F1A9   8   8   JSL $08D752       ; Perform shared contact after the action.
15:F1AD   8   8   JMP $F58C         ; Continue through the owner tail.
```

### 15:F1EC

Select action with owner condition clear.

```asm
; Source    M   X   Instruction       Interpretation
15:F1EC   8   8   LDA $38
15:F1EE   8   8   BNE $15:F204      ; Set condition selects the other threshold.
15:F1F0   8   8   JSL $08CB42       ; Random draw.
15:F1F4   8   8   LDX #$04
15:F1F6   8   8   CMP #$6C
15:F1F8   8   8   BCC $15:F210      ; Below $6C choose four.
15:F1FA   8   8   LDX #$0A
15:F1FC   8   8   CMP #$AA
15:F1FE   8   8   BCC $15:F210      ; Below $AA choose ten after the lower cutoff.
15:F200   8   8   LDX #$0C
15:F202   8   8   BRA $15:F210      ; At least $AA selects twelve.
```

### 15:F204

Select action with owner condition set and commit either decision.

```asm
; Source    M   X   Instruction       Interpretation
15:F204   8   8   JSL $08CB42       ; Random draw.
15:F208   8   8   LDX #$0A
15:F20A   8   8   CMP #$30
15:F20C   8   8   BCC $15:F210      ; Below $30 choose ten. Otherwise choose twelve.
15:F20E   8   8   LDX #$0C
15:F210   8   8   STX $02           ; Save action byte.
15:F212   8   8   STZ $03           ; Restart action at zero.
15:F214   8   8   RTS
```

### 15:F417

Attack action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
15:F417   8   8   LDX $03
15:F419   8   8   JMP ($F41C,X)     ; Three even byte offsets.
```

### 15:F422

Reset the shared flag and allocate a type 3 record.

```asm
; Source    M   X   Instruction       Interpretation
15:F422   8   8   STZ $1F57         ; Clear $1F57.
15:F425   8   8   JSL $00DAE5       ; Return A8 and X16, Z set on success.
```

### 15:F429

Activate an allocated record.

```asm
; Source    M   X   Instruction       Interpretation
15:F429   8  16   BNE $15:F43A      ; Allocation failure leaves X16.
15:F42B   8  16   INC $0000,X       ; Mark child active.
15:F42E   8  16   LDA #$5D          ; Use selector $5D.
15:F430   8  16   STA $000A,X       ; Write child +$0A. No coordinates or owner pointer are copied.
15:F433   8  16   SEP #$10          ; Restore byte indexes.
15:F435   8   8   LDA #$02
15:F437   8   8   STA $03           ; Advance owner attack to two.
15:F439   8   8   RTS
```

### 15:F43A

Abort on failed type 3 request.

```asm
; Source    M   X   Instruction       Interpretation
15:F43A   8  16   SEP #$10          ; Restore byte indexes.
15:F43C   8   8   BRA $15:F4A2      ; Reset both owner action bytes.
```

### 15:F43E

Wait for ready and request companions.

```asm
; Source    M   X   Instruction       Interpretation
15:F43E   8   8   LDA $1F57
15:F441   8   8   BEQ $15:F498      ; Zero skips all work.
15:F443   8   8   JSL $08CB42       ; Draw a row selector and keep three bits.
15:F447   8   8   AND #$07
15:F449   8   8   ASL A
15:F44A   8   8   STA $0002
15:F44D   8   8   ASL A
15:F44E   8   8   CLC
15:F44F   8   8   ADC $0002
15:F452   8   8   STA $0002         ; Multiply that index by six.
15:F455   8   8   STZ $0003
15:F458   8   8   REP #$10          ; Widen indexes for slot writes.
15:F45A   8  16   LDA #$06
15:F45C   8  16   PHA               ; Save remaining iterations.
15:F45D   8  16   LDX #$0000
15:F460   8  16   LDA #$06
15:F462   8  16   JSR $F830         ; Attempt an ID $2A subtype six allocation.
15:F465   8  16   CPX #$0000
15:F468   8  16   BEQ $15:F473      ; A zero returned index bypasses the row store.
15:F46A   8  16   LDY $0002
15:F46D   8  16   LDA $D9CD,Y       ; Six bytes per row in $06:D9CD. Only the last has bit seven set.
15:F470   8  16   STA $0037,X       ; Store companion descriptor.
15:F473   8  16   INC $0002
15:F476   8  16   PLA
15:F477   8  16   DEC A
15:F478   8  16   BNE $15:F45C      ; Repeat six times.
15:F47A   8  16   REP #$30
15:F47C  16  16   LDX #$0200
15:F47F  16  16   LDA $09DD
15:F482  16  16   CMP #$0C80
15:F485  16  16   BCS $15:F48A      ; Choose signed horizontal direction around player X $0C80.
15:F487  16  16   LDX #$FE00
15:F48A  16  16   STX $1A           ; Store owner speed.
15:F48C  16  16   STZ $1C
15:F48E  16  16   SEP #$30
15:F490   8   8   LDA #$01
15:F492   8   8   STA $33           ; Start polling in one update.
15:F494   8   8   LDA #$04
15:F496   8   8   STA $03           ; Next attack step four.
15:F498   8   8   RTS
```

### 15:F499

Finish on negative signal.

```asm
; Source    M   X   Instruction       Interpretation
15:F499   8   8   DEC $33
15:F49B   8   8   BNE $15:F4AA      ; Skip polling while the timer is nonzero.
15:F49D   8   8   LDA $1F57
15:F4A0   8   8   BPL $15:F4A7      ; A nonnegative value reloads the poll timer.
15:F4A2   8   8   STZ $02           ; On negative signal or allocation abort clear owner action.
15:F4A4   8   8   STZ $03           ; Clear action substate.
15:F4A6   8   8   RTS
```

### 15:F4A7

Continue owner while awaiting release.

```asm
; Source    M   X   Instruction       Interpretation
15:F4A7   8   8   JSR $F513         ; Refresh motion and poll interval.
15:F4AA   8   8   JSL $00D9AF       ; Integrate owner motion.
15:F4AE   8   8   RTS
```

### 15:F513

Refresh owner polling interval and choose horizontal motion.

```asm
; Source    M   X   Instruction       Interpretation
15:F513   8   8   LDA #$08
15:F515   8   8   STA $33           ; Reload the eight-step interval.
15:F517   8   8   JSL $08CB42       ; Sample a direction.
15:F51B   8   8   AND #$0F
15:F51D   8   8   REP #$10          ; Use word indexes for positions.
15:F51F   8  16   LDY $05
15:F521   8  16   LDX #$0200
15:F524   8  16   CPY #$0CA8
15:F527   8  16   BNE $15:F52C      ; At the upper endpoint reverse the first candidate.
15:F529   8  16   LDX #$FE00
15:F52C   8  16   CMP #$06
15:F52E   8  16   BCC $15:F542
15:F530   8  16   LDX #$FE00
15:F533   8  16   CPY #$0C58
15:F536   8  16   BNE $15:F53B      ; At the lower endpoint reverse the second candidate.
15:F538   8  16   LDX #$0200
15:F53B   8  16   CMP #$0C
15:F53D   8  16   BCC $15:F542
15:F53F   8  16   LDX #$0000        ; Last range selects stationary.
15:F542   8  16   STX $1A           ; Apply velocity.
15:F544   8  16   SEP #$10          ; Narrow indexes before return.
15:F546   8   8   RTS
```

### 15:F830

Create one companion.

```asm
; Source    M   X   Instruction       Interpretation
15:F830   8  16   STA $0000
15:F833   8  16   JSL $00DB1C       ; Try the separate $1318 pool.
15:F837   8  16   BNE $15:F866      ; On failure return before initialization.
15:F839   8  16   INC $0000,X       ; Activate record.
15:F83C   8  16   LDA #$2A
15:F83E   8  16   STA $000A,X       ; Store ID $2A.
15:F841   8  16   LDA $0000
15:F844   8  16   STA $000B,X       ; Copy requested subtype six.
15:F847   8  16   LDA $18
15:F849   8  16   STA $0018,X
15:F84C   8  16   LDA $16
15:F84E   8  16   STA $0016,X
15:F851   8  16   LDA $11
15:F853   8  16   DEC A
15:F854   8  16   DEC A
15:F855   8  16   STA $0011,X       ; Adjust source flags.
15:F858   8  16   REP #$20
15:F85A  16  16   LDA $05
15:F85C  16  16   STA $0005,X       ; Copy integer X.
15:F85F  16  16   LDA $08
15:F861  16  16   STA $0008,X       ; Copy integer Y.
15:F864  16  16   SEP #$20          ; Return A8 with X16.
15:F866   8  16   RTS
```

### 29:B5A3

Main control dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:B5A3   8   8   LDX $01           ; Load the even byte offset from the child.
29:B5A5   8   8   JMP ($B5A8,X)     ; Three program-bank words select startup, active processing or retirement.
```

### 29:B5AE

Run one startup step and advance the three-step cycle.

```asm
; Source    M   X   Instruction       Interpretation
29:B5AE   8   8   LDX $02
29:B5B0   8   8   JSR ($B5B7,X)     ; Dispatch on +$02.
29:B5B3   8   8   JSR $B766         ; Also runs on the update that signals readiness.
29:B5B6   8   8   RTL               ; Return before active motion.
```

### 29:B5BB

Initialize without reading spawn coordinates.

```asm
; Source    M   X   Instruction       Interpretation
29:B5BB   8   8   LDA #$29
29:B5BD   8   8   STA $11           ; Set local flags $29.
29:B5BF   8   8   STZ $18           ; Clear +$18.
29:B5C1   8   8   LDA #$02
29:B5C3   8   8   STA $12           ; Queue selector two.
29:B5C5   8   8   LDA #$0C
29:B5C7   8   8   STA $28           ; Set response row $0C.
29:B5C9   8   8   LDA #$01
29:B5CB   8   8   STA $27           ; Start at one HP.
29:B5CD   8   8   LDA #$06
29:B5CF   8   8   STA $26           ; Contact field six.
29:B5D1   8   8   REP #$20
29:B5D3  16   8   STZ $35           ; Clear the orientation word.
29:B5D5  16   8   LDA #$A4D1
29:B5D8  16   8   STA $31           ; Set near pointer $A4D1 for the shared helper.
29:B5DA  16   8   LDA #$DAA0
29:B5DD  16   8   STA $20           ; Use descriptor $DAA0, centered with radii 24.
29:B5DF  16   8   LDA #$5000
29:B5E2  16   8   STA $37           ; Start scale at $5000.
29:B5E4  16   8   SEP #$20
29:B5E6   8   8   LDA #$99
29:B5E8   8   8   STA $16
29:B5EA   8   8   LDA #$00
29:B5EC   8   8   JSL $08C690       ; Initialize sequence zero.
29:B5F0   8   8   STZ $33           ; Set cycle index zero.
29:B5F2   8   8   LDA #$02
29:B5F4   8   8   STA $02           ; Select startup step two.
29:B5F6   8   8   RTS
```

### 29:B5F7

Signal readiness on the first wrap.

```asm
; Source    M   X   Instruction       Interpretation
29:B5F7   8   8   LDA $33
29:B5F9   8   8   BNE $29:B606      ; Nonzero cycle index returns to the common startup tail.
29:B5FB   8   8   LDA #$01
29:B5FD   8   8   STA $1F57         ; Write one to the shared handshake.
29:B600   8   8   LDA #$02
29:B602   8   8   STA $01           ; Enter main state two.
29:B604   8   8   STZ $02           ; Substate zero waits for launch data.
29:B606   8   8   RTS
```

### 29:B607

Choose active phase.

```asm
; Source    M   X   Instruction       Interpretation
29:B607   8   8   LDX $02
29:B609   8   8   JMP ($B60C,X)     ; Three words select waiting, movement and terminal effects.
```

### 29:B612

Wait for release and sample three shared words.

```asm
; Source    M   X   Instruction       Interpretation
29:B612   8   8   LDA $1F57
29:B615   8   8   BNE $29:B641      ; Any nonzero signal returns immediately without cycling.
29:B617   8   8   REP #$30          ; Widen both A and indexes.
29:B619  16  16   LDA #$0008
29:B61C  16  16   LDX $1F5C         ; Read signed horizontal speed.
29:B61F  16  16   BPL $29:B624      ; Nonnegative uses plus eight pixels. Negative uses minus eight.
29:B621  16  16   LDA #$FFF8
29:B624  16  16   CLC
29:B625  16  16   ADC $1F58
29:B628  16  16   STA $05           ; Store launch X plus the signed displacement.
29:B62A  16  16   STX $1A           ; Copy the speed.
29:B62C  16  16   STZ $1C           ; Clear vertical speed.
29:B62E  16  16   LDA $1F5A
29:B631  16  16   STA $08           ; Copy launch Y. Neither local position fraction is written.
29:B633  16  16   SEP #$30          ; Narrow both registers.
29:B635   8   8   LDA #$10
29:B637   8   8   STA $1F           ; Set horizontal acceleration magnitude sixteen.
29:B639   8   8   STZ $1E           ; No initial vertical acceleration.
29:B63B   8   8   LDA #$02
29:B63D   8   8   STA $02           ; Start movement on the next dispatch.
29:B63F   8   8   STZ $03           ; Select motion step zero.
29:B641   8   8   RTL
```

### 29:B642

Order flight, cycle and queue.

```asm
; Source    M   X   Instruction       Interpretation
29:B642   8   8   LDX $03
29:B644   8   8   JSR ($B64E,X)     ; Choose movement via +$03.
29:B647   8   8   JSR $B766         ; Advance the cycle after movement even when it changed +$01 or +$02.
29:B64A   8   8   JML $00D859       ; Tail transfer to the visibility queue without another phase test.
```

### 29:B656

First size ramp.

```asm
; Source    M   X   Instruction       Interpretation
29:B656   8   8   JSL $29B754       ; Choose acceleration opposing horizontal speed and integrate.
29:B65A   8   8   LDA $33
29:B65C   8   8   BNE $29:B673      ; Skip the size change when cycle index is nonzero.
29:B65E   8   8   REP #$20
29:B660  16   8   LDA $37
29:B662  16   8   SEC
29:B663  16   8   SBC #$0800
29:B666  16   8   STA $37           ; Subtract $0800.
29:B668  16   8   CMP #$1000
29:B66B  16   8   SEP #$20
29:B66D   8   8   BNE $29:B673      ; Eight reductions reach exactly $1000.
29:B66F   8   8   LDA #$02
29:B671   8   8   STA $03           ; Select the transition step.
29:B673   8   8   RTS
```

### 29:B674

Switch mode on the next cycle zero.

```asm
; Source    M   X   Instruction       Interpretation
29:B674   8   8   JSL $29B754       ; Integrate under the first sign rule.
29:B678   8   8   LDA $33
29:B67A   8   8   BNE $29:B696      ; Wait for a zero index.
29:B67C   8   8   LDA #$3C
29:B67E   8   8   JSL $08DF87       ; Pass duration $3C to the shared control helper.
29:B682   8   8   LDA #$30
29:B684   8   8   TSB $11           ; Set bits $30.
29:B686   8   8   LDA #$10
29:B688   8   8   STA $1F           ; Set horizontal and vertical acceleration magnitudes to $10.
29:B68A   8   8   STA $1E
29:B68C   8   8   LDA #$73
29:B68E   8   8   JSL $00851E       ; Issue a shared command.
29:B692   8   8   LDA #$04
29:B694   8   8   STA $03           ; Choose the second size ramp.
29:B696   8   8   RTS
```

### 29:B697

Second size ramp and first collisions.

```asm
; Source    M   X   Instruction       Interpretation
29:B697   8   8   JSL $29B75A       ; Accelerate along the horizontal sign and integrate with vertical acceleration.
29:B69B   8   8   LDA $33
29:B69D   8   8   BNE $29:B6B4      ; Nonzero cycle indexes bypass only the size change.
29:B69F   8   8   REP #$20
29:B6A1  16   8   LDA $37
29:B6A3  16   8   SEC
29:B6A4  16   8   SBC #$0200
29:B6A7  16   8   STA $37           ; Subtract $0200 on cycle zero.
29:B6A9  16   8   CMP #$0A00
29:B6AC  16   8   SEP #$20
29:B6AE   8   8   BNE $29:B6B4      ; Three reductions take $1000 to $0A00.
29:B6B0   8   8   LDA #$06
29:B6B2   8   8   STA $03           ; Choose sustained motion.
29:B6B4   8   8   JMP $B72F         ; All paths now test contact.
```

### 29:B6B7

Sustain motion or schedule off-screen retirement.

```asm
; Source    M   X   Instruction       Interpretation
29:B6B7   8   8   JSL $29B75A       ; Integrate before culling.
29:B6BB   8   8   JSL $00D813       ; Accept camera-relative X -64..319 and Y -64..287.
29:B6BF   8   8   BCS $29:B6C4      ; Carry set skips collision and schedules retirement.
29:B6C1   8   8   JMP $B72F         ; Inside the window test contact.
```

### 29:B6C4

Schedule off-screen removal.

```asm
; Source    M   X   Instruction       Interpretation
29:B6C4   8   8   LDA #$04
29:B6C6   8   8   STA $01           ; Main state four releases on the next dispatch. The flight tail still runs this update.
29:B6C8   8   8   RTS
```

### 29:B6C9

Terminal countdown.

```asm
; Source    M   X   Instruction       Interpretation
29:B6C9   8   8   JSR $B6DE         ; One effect attempt precedes each decrement.
29:B6CC   8   8   DEC $3D           ; Decrement even after a failed allocation.
29:B6CE   8   8   BNE $29:B6D4      ; Nonzero keeps this phase active.
29:B6D0   8   8   LDA #$04
29:B6D2   8   8   STA $01           ; Schedule main state four on expiry.
29:B6D4   8   8   RTL
```

### 29:B6D5

Notify owner and retire.

```asm
; Source    M   X   Instruction       Interpretation
29:B6D5   8   8   LDA #$FF
29:B6D7   8   8   STA $1F57         ; Set $1F57 to $FF, negative for the owner poll.
29:B6DA   8   8   JML $00DB5C       ; Local record release without an external placement latch write.
```

### 29:B6DE

Draw a command index before the effect slot search.

```asm
; Source    M   X   Instruction       Interpretation
29:B6DE   8   8   JSL $08CB42       ; One unconditional random draw.
29:B6E2   8   8   AND #$07          ; Mask to eight possible byte entries.
29:B6E4   8   8   TAX
29:B6E5   8   8   LDA $DAA5,X
29:B6E8   8   8   JSL $00851E       ; Submit the command.
29:B6EC   8   8   JSL $00DA97       ; Search the $1818 pool. Returns with byte A and word indexes.
```

### 29:B6F0

Initialize an effect if allocation succeeded.

```asm
; Source    M   X   Instruction       Interpretation
29:B6F0   8  16   BNE $29:B71D      ; Failure skips two offset draws and all record writes.
29:B6F2   8  16   INC $0000,X       ; Activate the slot.
29:B6F5   8  16   LDA #$10
29:B6F7   8  16   STA $000A,X       ; ID $10 in this pool.
29:B6FA   8  16   LDA #$2A
29:B6FC   8  16   STA $000B,X       ; Subtype $2A in this effect record.
29:B6FF   8  16   STZ $0002,X       ; Clear its nested state.
29:B702   8  16   LDA $11
29:B704   8  16   INC A
29:B705   8  16   INC A
29:B706   8  16   STA $0011,X       ; Copy source flags plus two.
29:B709   8  16   REP #$20
29:B70B  16  16   JSR $B720         ; Get signed random X offset.
29:B70E  16  16   CLC
29:B70F  16  16   ADC $05
29:B711  16  16   STA $0005,X       ; Write integer X.
29:B714  16  16   JSR $B720         ; Draw Y independently.
29:B717  16  16   CLC
29:B718  16  16   ADC $08
29:B71A  16  16   STA $0008,X       ; Write integer Y.
29:B71D  16  16   SEP #$30          ; Normalize both widths on either path.
29:B71F   8   8   RTS
```

### 29:B720

Convert a random word to an offset.

```asm
; Source    M   X   Instruction       Interpretation
29:B720  16  16   JSL $08CB42       ; The draw preserves the word-width caller.
29:B724  16  16   LSR A             ; Shift bit zero into carry.
29:B725  16  16   AND #$001F        ; Original bits one to five give magnitude 0..31.
29:B728  16  16   BCC $29:B72E      ; Carry clear retains positive magnitude.
29:B72A  16  16   EOR #$FFFF        ; Negate if bit zero was set.
29:B72D  16  16   INC A
29:B72E  16  16   RTS
```

### 29:B72F

Stop on player HP loss or nonzero weapon result.

```asm
; Source    M   X   Instruction       Interpretation
29:B72F   8   8   LDA $09FF
29:B732   8   8   AND #$7F
29:B734   8   8   STA $3C           ; Save the masked player HP.
29:B736   8   8   JSL $08D752       ; Check player and ride contact.
29:B73A   8   8   LDA $09FF
29:B73D   8   8   AND #$7F
29:B73F   8   8   CMP $3C           ; Compare masked HP after the call with the saved value.
29:B741   8   8   BCC $29:B749      ; A decrease bypasses the weapon scan.
29:B743   8   8   JSL $08D79A       ; Otherwise check weapons.
29:B747   8   8   BEQ $29:B753      ; Zero continues flight. Any nonzero result enters the timed ending.
29:B749   8   8   LDA #$2D
29:B74B   8   8   STA $3D           ; Initialize 45 ticks.
29:B74D   8   8   LDA #$04
29:B74F   8   8   STA $02           ; Choose terminal active phase.
29:B751   8   8   STZ $03           ; Reset movement selector.
29:B753   8   8   RTS
```

### 29:B754

First horizontal sign rule.

```asm
; Source    M   X   Instruction       Interpretation
29:B754   8   8   LDA $1B
29:B756   8   8   BMI $29:B762      ; Negative speed selects addition.
29:B758   8   8   BRA $29:B75E      ; Nonnegative speed selects subtraction including zero.
```

### 29:B75A

Second horizontal sign rule.

```asm
; Source    M   X   Instruction       Interpretation
29:B75A   8   8   LDA $1B
29:B75C   8   8   BPL $29:B762      ; Nonnegative now selects addition.
29:B75E   8   8   JML $00D919       ; Subtract +$1F from VX and +$1E from VY before integrating.
```

### 29:B762

Additive route.

```asm
; Source    M   X   Instruction       Interpretation
29:B762   8   8   JML $00D93A       ; Add +$1F to VX and subtract +$1E from VY before integrating. The shared helper returns to the long-call site.
```

### 29:B766

Prepare one cycle step and advance the index.

```asm
; Source    M   X   Instruction       Interpretation
29:B766   8   8   JSL $08CA5C       ; The shared lookup uses +$31 and restores byte widths.
29:B76A   8   8   REP #$20
29:B76C  16   8   LDA $35
29:B76E  16   8   EOR #$FFFF
29:B771  16   8   AND #$01FF        ; Use nine low bits of the complemented orientation.
29:B774  16   8   STA $7F80         ; Write the word parameter.
29:B777  16   8   SEP #$20
29:B779   8   8   STZ $7F82
29:B77C   8   8   LDA #$2F
29:B77E   8   8   STA $7F83
29:B781   8   8   STZ $7F84
29:B784   8   8   STZ $7F85
29:B787   8   8   LDA #$2F
29:B789   8   8   STA $7F86
29:B78C   8   8   STZ $7F87
29:B78F   8   8   STZ $7F88
29:B792   8   8   LDA #$30
29:B794   8   8   STA $7F89
29:B797   8   8   STZ $7F8A
29:B79A   8   8   STZ $7F8B
29:B79D   8   8   LDA #$30
29:B79F   8   8   STA $7F8C
29:B7A2   8   8   STZ $7F8D
29:B7A5   8   8   STZ $7F8E
29:B7A8   8   8   LDA $37
29:B7AA   8   8   STA $7F8F         ; Copy both scale bytes into the first parameter.
29:B7AD   8   8   LDA $38
29:B7AF   8   8   STA $7F90
29:B7B2   8   8   STZ $7F91
29:B7B5   8   8   LDA $37
29:B7B7   8   8   STA $7F92         ; Repeat them for the second parameter.
29:B7BA   8   8   LDA $38
29:B7BC   8   8   STA $7F93
29:B7BF   8   8   STZ $7F94
29:B7C2   8   8   LDX $33           ; Read the old cycle index.
29:B7C4   8   8   LDA $DAAD,X       ; DB $06:DAAD supplies $00, $10 or $20.
29:B7C7   8   8   STA $7F95
29:B7CA   8   8   LDA #$10
29:B7CC   8   8   STA $7F96
29:B7CF   8   8   STZ $7F97
29:B7D2   8   8   LDA #$03
29:B7D4   8   8   LDX #$01
29:B7D6   8   8   LDY #$00
29:B7D8   8   8   JSL $7E2680       ; Call the WRAM service with A=3, X=1 and Y=0.
29:B7DC   8   8   CLC
29:B7DD   8   8   LDA $33
29:B7DF   8   8   ADC #$1C          ; Translate the index to $1C, $1D or $1E.
29:B7E1   8   8   JSL $08E39B       ; Transfer helper returns through SEP #$30.
29:B7E5   8   8   INC $33           ; Increment the cycle byte.
29:B7E7   8   8   LDA $33
29:B7E9   8   8   CMP #$03
29:B7EB   8   8   BNE $29:B7F5      ; Return unless it now equals three.
29:B7ED   8   8   STZ $33           ; Wrap to zero.
29:B7EF   8   8   LDX #$48
29:B7F1   8   8   JSL $08E303       ; One further update runs on wrap.
29:B7F5   8   8   RTS
```

### 29:CCD6

Companion subtype dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:CCD6   8   8   LDX $0B
29:CCD8   8   8   JMP ($CCDB,X)     ; Subtype six enters $CE33.
```

### 29:CD32

Companion release.

```asm
; Source    M   X   Instruction       Interpretation
29:CD32   8   8   JML $00DB67       ; Clear extended record header.
```

### 29:CE33

Companion main dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:CE33   8   8   LDX $01
29:CE35   8   8   JMP ($CE38,X)     ; Main states zero, two and four.
```

### 29:CE3E

Read one eight-byte companion path descriptor.

```asm
; Source    M   X   Instruction       Interpretation
29:CE3E   8   8   LDA $11
29:CE40   8   8   INC A
29:CE41   8   8   INC A
29:CE42   8   8   STA $11
29:CE44   8   8   LDA #$04
29:CE46   8   8   STA $12
29:CE48   8   8   LDA #$01
29:CE4A   8   8   STA $26
29:CE4C   8   8   STA $27
29:CE4E   8   8   STZ $30
29:CE50   8   8   STZ $28
29:CE52   8   8   LDA $37
29:CE54   8   8   AND #$7F          ; Strip signal bit.
29:CE56   8   8   ASL A
29:CE57   8   8   ASL A
29:CE58   8   8   ASL A
29:CE59   8   8   TAX               ; Index is eight times the lower seven bits.
29:CE5A   8   8   REP #$20
29:CE5C  16   8   LDY #$00
29:CE5E  16   8   LDA $E197,X
29:CE61  16   8   STA $05           ; Set X from $06:E197.
29:CE63  16   8   LDA $1F55
29:CE66  16   8   SEC
29:CE67  16   8   SBC $E199,X
29:CE6A  16   8   STA $08           ; Set Y from shared $1F55 less row displacement.
29:CE6C  16   8   LDA $E19B,X
29:CE6F  16   8   BMI $29:CE73
29:CE71  16   8   LDY #$40
29:CE73  16   8   STA $1A           ; Use row speed.
29:CE75  16   8   LDA $E19D,X
29:CE78  16   8   STA $38           ; Save target X. All eight rows use speeds +4 or -4 pixels per integration. The corresponding distances take 20, 22, 20, 22, 22, 24, 22 or 24 steps.
29:CE7A  16   8   STZ $1C
29:CE7C  16   8   SEP #$20
29:CE7E   8   8   TYA
29:CE7F   8   8   TSB $11
29:CE81   8   8   LDA #$0A
29:CE83   8   8   JSL $08C690       ; Initialize sequence ten.
29:CE87   8   8   LDA #$02
29:CE89   8   8   STA $01           ; Choose movement.
29:CE8B   8   8   STZ $02
29:CE8D   8   8   RTL
```

### 29:CE8E

Companions with bit seven clear.

```asm
; Source    M   X   Instruction       Interpretation
29:CE8E   8   8   LDA $37
29:CE90   8   8   BMI $29:CEA2      ; Bit seven chooses the only launch writer.
29:CE92   8   8   JSL $00D813
29:CE96   8   8   BCS $29:CECA      ; Outside camera window enters state four.
29:CE98   8   8   JSL $08C673
29:CE9C   8   8   JSL $00D9AF       ; Integrate before queue.
29:CEA0   8   8   BRA $29:CECE      ; Skip the shared output block.
```

### 29:CEA2

Marked companion publishes the launch words.

```asm
; Source    M   X   Instruction       Interpretation
29:CEA2   8   8   JSL $08C673
29:CEA6   8   8   JSL $00D9AF       ; Integrate first.
29:CEAA   8   8   REP #$20
29:CEAC  16   8   LDA $05
29:CEAE  16   8   CMP $38           ; Compare current integer X with saved target.
29:CEB0  16   8   SEP #$20
29:CEB2   8   8   BNE $29:CECE      ; Require exact equality.
29:CEB4   8   8   STZ $1F57         ; Clear $1F57 to release the waiting attack.
29:CEB7   8   8   REP #$20
29:CEB9  16   8   LDA $05
29:CEBB  16   8   STA $1F58         ; Publish integer X.
29:CEBE  16   8   LDA $08
29:CEC0  16   8   STA $1F5A         ; Publish integer Y.
29:CEC3  16   8   LDA $1A
29:CEC5  16   8   STA $1F5C         ; Publish signed VX.
29:CEC8  16   8   SEP #$20
29:CECA   8   8   LDA #$04
29:CECC   8   8   STA $01           ; Advance this companion to four.
29:CECE   8   8   JML $00D859       ; Queue on both matching and nonmatching movement updates.
```

### 80:D15A

Companion pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318        ; Scan $1318..$1517.
80:D15F  16   8   TCD
80:D160  16   8   SEP #$30
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169
80:D166   8   8   JSR $D1AA         ; Active records dispatch here.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040        ; Advance by $40.
80:D174  16   8   CMP #$1518
80:D177  16   8   BCC $80:D15F      ; Eight slots in the normal pass.
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D1AA

Dispatch a companion.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24
80:D1B4  16   8   SEP #$20
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E
80:D1BA   8   8   LDA $0A           ; Load the distinct pool selector.
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Index by twice +$0A.
```

### 80:D1C1

Regular type 3 pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18        ; Pool base $0D18.
80:D1C6  16   8   TCD
80:D1C7  16   8   SEP #$30          ; Force byte A and indexes.
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0      ; Skip inactive slots.
80:D1CD   8   8   JSR $D211         ; Dispatch with D at this slot.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE      ; Shared pass gate can change scan handling.
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040        ; Move to the next $40-byte record.
80:D1DB  16   8   CMP #$10D8
80:D1DE  16   8   BCC $80:D1C6      ; Exclusive end $10D8 gives fifteen records.
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 80:D211

Resolve owner and child through one directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Save previous integer X.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24           ; Save previous Y.
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear bit seven of +$0E.
80:D221   8   8   LDA $0A           ; Read +$0A.
80:D223   8   8   ASL A             ; Double the selector.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Index the table at $FB8E. Bank $80 mirrors the $00 listing.
```

### 80:FB6A

Companion bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FB6A   8   8   JSL $29CCD6       ; Long call for ID $2A.
80:FB6E   8   8   RTS
```

### 80:FE17

Owner bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FE17   8   8   JSL $15F000       ; Call selector $59.
80:FE1B   8   8   RTS               ; Return to the type 3 pass.
```

### 80:FE2B

Allocated attack bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FE2B   8   8   JSL $29B5A3       ; Call the bank $29 controller with byte A and indexes.
80:FE2F   8   8   RTS               ; Return after its long return.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/bosses/X2.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `XSharp.LevelSandbox/Assets/Levels/X2/11.xlevel`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp.Enemies.X2/Roster.cs`

## Open questions

- The $59 owner link uses stage $0B tuple index 104, parameter zero, X=Y=3200, also present in 11.xlevel. Neither a placement nor an observed attack trace for $5D follows from that single owner event. Only the relevant owner and companion paths were followed.
- At $15:F837 the companion allocator can fail with X=$1518. The caller at $15:F465 compares X with zero. Six attempts do not guarantee six initialized actors. The waiting $5D path has no local timeout if the marked publisher never clears $1F57. No pool pressure was observed live.
- From launch with cycle index one and uninterrupted execution, flight drops scale on updates 3 through 24 every third update, changes acceleration on 27 and tests contact from 28. The next three drops are on 30, 33 and 36 unless interrupted. Actual frame timing depends on scheduler gates.
- XSharp lists the owner in docs/bosses/X2.md. The X2 boss module, enemy roster and BaseEngine object switch inspected do not establish an executable $59 to $5D implementation. X1 selector reuse cannot identify this X2 record. No gameplay or host parity is claimed. The sibling HunterBaseStudio MMX2 sources also yielded no exact entry or owner-specific match in this review.
