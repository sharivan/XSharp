# X1 — Capsule emergence child, rising debris and the final material test

X1 USA v1.0, $87:CF38 at headerless file offset $03CF38. Unowned stage $02 and $05 capsules start below their idle position. Each attempts one $10/$1D small child and rises even when the pool is full. The child uses the broader presentation rectangle and releases on its fiftieth scheduled visit. Only stage $02 attempts debris while rising. A full-byte material comparison precedes the final two-pixel move.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$02 | 2 | Secondary state and setup latch. | `87:CAE2`, `87:CB10`, `87:CB53`, `87:CB6A`, `87:CB6E`, `87:CBAE`, `87:CBB0` |
| Actor direct page | +$05 | 2 | Current integer X. | `87:CAF2`, `87:CF50`, `87:CFD1` |
| Actor direct page | +$08 | 2 | Current integer Y. | `87:CAF7`, `87:CF55`, `87:CBB2` |
| Actor direct page | +$1C | 2 | Upward 8.8 speed. | `87:CB75`, `87:CBB2` |
| Actor direct page | +$29 | 2 | Signed material probe offsets. | `87:CB7A`, `87:CBA4` |
| Small slot X or D | +$0A | 2 | ID and subtype. | `87:CF43`, `87:CF48`, `87:CF74`, `87:CF7D`, `87:CFA2`, `87:CFA5`, `82:EDEB` |
| Small slot X or D | +$0F | 1 | Prior pose marker. | `82:EDDF` |
| Small slot X or D | +$11 | 1 | Zero on emergence, $30 on debris. | `87:CF4B`, `87:CF82`, `87:CFAA` |
| Low WRAM | $1F7A | 1 | Stage. | `87:CA86`, `87:CAE6`, `87:CB05`, `87:CB97`, `87:CFB5` |
| Low WRAM | $1F99 | 1 | Ownership bits. | `87:CABF` |
| Low WRAM | $0B9C | 1 | Global clock. | `87:CF5D`, `87:CF90` |
| Group $26 at $AF:B6DB | +$0008 | 2 | Selector $04. Add the word to the group base for $AF:B71D. Initial duration 48, marker $00 and image $0D. | `82:EDCE` |
| Group $26 at $AF:B6DB | +$0000 | 2 | Selector $00. Add the word to the group base for $AF:B6E5. Initial duration 10, marker $00 and image $01. | `87:CB93` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:CA80` | `86 CA` | `87` | `87:CA86` | `87:CA7D` | Offset $00. Setup. |
| `87:CA82` | `16 CB` | `87` | `87:CB16` | `87:CA7D` | Offset $02. Active. |
| `87:CB60` | `6A CB` | `87` | `87:CB6A` | `87:CB55` | Rising. |
| `87:CAFA` | `16 D3` | `86` | `86:D316` | `87:CAF9` | Body descriptor. |
| `82:EDD7` | `DF ED` | `82` | `82:EDDF` | `82:EDD4` | Marker-controlled expiry. |
| `87:CAC5` | `98 83 82` | encoded | `82:8398` | `87:CAC4` | Release on ownership. |
| `87:CAC9` | `7D 82 82` | encoded | `82:827D` | `87:CAC8` | Initialize actor. Group $26 for $4D. |
| `87:CB13` | `38 CF` | `87` | `87:CF38` | `87:CB12` | Single attempt. Return flags ignored. |
| `87:CF39` | `D3 82 82` | encoded | `82:82D3` | `87:CF38` | First free word in 31 slots. |
| `80:F4A8` | `9E ED 82` | encoded | `82:ED9E` | `80:F4A7` | Separate lifetime. |
| `82:EDCF` | `07 8F 84` | encoded | `84:8F07` | `82:EDCE` | Selector four, duration 48. Return before presentation. |
| `82:EDE4` | `98 83 82` | encoded | `82:8398` | `82:EDE3` | Release on the visit after the sign became negative. |
| `82:EDE8` | `EA 8E 84` | encoded | `84:8EEA` | `82:EDE7` | Advance one tick. |
| `82:EDF2` | `B4 80 82` | encoded | `82:80B4` | `82:EDF1` | Narrower bounds for other subtypes. |
| `82:EDF6` | `8F 80 82` | encoded | `82:808F` | `82:EDF5` | Present for relative integer X in [-96,352) and Y in [-80,304), subject to queue capacity. |
| `87:CB17` | `6E 80 82` | encoded | `82:806E` | `87:CB16` | Range gate. |
| `87:CB1D` | `87 83 82` | encoded | `82:8387` | `87:CB1C` | Release when outside. |
| `87:CB31` | `D0 D7 82` | encoded | `82:D7D0` | `87:CB30` | First platform pass. |
| `87:CB35` | `E1 CF` | `87` | `87:CFE1` | `87:CB34` | Advance descriptor. |
| `87:CB38` | `02 9A 84` | encoded | `84:9A02` | `87:CB37` | First contact. |
| `87:CB47` | `D0 D7 82` | encoded | `82:D7D0` | `87:CB46` | Second platform pass. |
| `87:CB4B` | `E1 CF` | `87` | `87:CFE1` | `87:CB4A` | Advance descriptor again. |
| `87:CB4E` | `02 9A 84` | encoded | `84:9A02` | `87:CB4D` | Second contact. |
| `87:CB59` | `CA 8F 84` | encoded | `84:8FCA` | `87:CB58` | After rising, X may instead be 16 bits on spark attempts. Continue presentation setup. |
| `87:CB5D` | `8F 80 82` | encoded | `82:808F` | `87:CB5C` | Broad bounds. |
| `87:CB88` | `A2 88 80` | encoded | `80:88A2` | `87:CB87` | CPU request $20 only for stage two. |
| `87:CB8E` | `11 A3 84` | encoded | `84:A311` | `87:CB8D` | Horizontal shake for 64 visits. |
| `87:CB94` | `07 8F 84` | encoded | `84:8F07` | `87:CB93` | Start selector zero. |
| `87:CB9F` | `5D CF` | `87` | `87:CF5D` | `87:CB9E` | Large pieces on multiples of 16. |
| `87:CBA2` | `90 CF` | `87` | `87:CF90` | `87:CBA1` | Spark on multiples of four even after failure. |
| `87:CBA5` | `A0 90 84` | encoded | `84:90A0` | `87:CBA4` | Sample foreground before movement. X16 after a spark attempt, X8 otherwise. The following instructions decode identically. |
| `87:CBB3` | `5D 82 82` | encoded | `82:825D` | `87:CBB2` | Move up even on the idle transition. |
| `87:CBB7` | `EA 8E 84` | encoded | `84:8EEA` | `87:CBB6` | Advance. |
| `87:CF6A` | `D3 82 82` | encoded | `82:82D3` | `87:CF69` | Up to four attempts in descending order. |
| `87:CF87` | `B3 CF` | `87` | `87:CFB3` | `87:CF86` | One positioning draw per successful piece. |
| `87:CF98` | `D3 82 82` | encoded | `82:82D3` | `87:CF97` | One independent claim. |
| `87:CFAE` | `B3 CF` | `87` | `87:CFB3` | `87:CFAD` | Use the same positioning routine. |
| `87:CFC8` | `86 90 84` | encoded | `84:9086` | `87:CFC7` | Horizontal draw. |
| `AF:A072` | `DB B6 AF` | encoded | `AF:B6DB` | `82:EDCE` | Group $26. Each selector addresses a relative word from this base. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:DD95` | `035D95` | `82:EDA9`, `82:EDC6`, `82:EDCB`, `82:EDC1` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `86:DD21`, first byte index 116. DBR $86. Subtype $1D resource, group, selector and queue offset. |
| `86:D346` | `035346` | `87:CAEF`, `87:CAF4` | 4 | 4 | 2 + 2 | 16 | Operand `86:D33E`, first byte index 8. DBR $86. Integer X and Y for stages two through five, including two rising capsules and two idle entries. |
| `86:D35E` | `03535E` | `87:CAEF`, `87:CAF4` | 1 | 4 | 2 + 2 | 4 | Operand `86:D33E`, first byte index 32. DBR $86. Stage eight idle capsule. |
| `86:D348` | `035348` | `87:CFBE` | 1 | 2 | 2 | 2 | Operand `86:D340`, first byte index 8. DBR $86. Stage two debris Y source. The stage five path skips this call. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:CA7B

Actor $4D direct page, DBR $86, M8/X8, binary mode.

```asm
; Source    M   X   Instruction       Interpretation
87:CA7B   8   8   LDX $01
87:CA7D   8   8   JMP ($CA80,X)     ; Primary offsets zero and two.
```

### 87:CA86

Ordinary stages skip the special stage three gate.

```asm
; Source    M   X   Instruction       Interpretation
87:CA86   8   8   LDX $1F7A
87:CA89   8   8   CPX #$03
87:CA8B   8   8   BNE $87:CAB9      ; Other stages use the ordinary ownership table.
87:CA8D   8   8   LDA $1F7E
87:CA90   8   8   BMI $87:CAC4      ; Negative counter rejects.
87:CA92   8   8   INC A
87:CA93   8   8   STA $1F7E
87:CA96   8   8   CMP #$05
87:CA98   8   8   BCC $87:CAC4      ; Require incremented count at least five.
87:CA9A   8   8   LDA #$05
87:CA9C   8   8   STA $1F7E         ; Clamp to five.
87:CA9F   8   8   LDA $1F99
87:CAA2   8   8   AND $1F9C
87:CAA5   8   8   CMP #$FF
87:CAA7   8   8   BNE $87:CAC4      ; Require both $1F99 and $1F9C equal $FF.
87:CAA9   8   8   BIT $1F7C
87:CAAC   8   8   BVC $87:CAC4      ; Require bit six at $1F7C.
87:CAAE   8   8   LDA $0BCF
87:CAB1   8   8   AND #$7F
87:CAB3   8   8   CMP #$20
87:CAB5   8   8   BNE $87:CAC4      ; Require low seven HP bits equal 32.
87:CAB7   8   8   BRA $87:CAC8      ; Go straight to setup.
```

### 87:CAB9

Ordinary ownership test from x1-event-1d.

```asm
; Source    M   X   Instruction       Interpretation
87:CAB9   8   8   LDY $D362,X       ; Stage two gives index two, stage five gives zero.
87:CABC   8   8   LDA $D3D5,Y       ; Masks four and one respectively.
87:CABF   8   8   AND $1F99
87:CAC2   8   8   BEQ $87:CAC8
87:CAC4   8   8   JML $828398       ; Release on ownership.
```

### 87:CAC8

Setup shared by both rising stages and idle-only stages.

```asm
; Source    M   X   Instruction       Interpretation
87:CAC8   8   8   JSL $82827D       ; Initialize actor. Group $26 for $4D.
87:CACC   8   8   STZ $18
87:CACE   8   8   STZ $26
87:CAD0   8   8   LDA #$02
87:CAD2   8   8   STA $12
87:CAD4   8   8   STA $30
87:CAD6   8   8   LDA #$01
87:CAD8   8   8   STA $27
87:CADA   8   8   STZ $0F
87:CADC   8   8   LDA #$25
87:CADE   8   8   STA $10
87:CAE0   8   8   LDA #$02
87:CAE2   8   8   STA $02           ; Assume idle.
87:CAE4   8   8   REP #$20
87:CAE6  16   8   LDA $1F7A
87:CAE9  16   8   AND #$00FF
87:CAEC  16   8   ASL A
87:CAED  16   8   ASL A
87:CAEE  16   8   TAX               ; Four times stage.
87:CAEF  16   8   LDA $D33E,X
87:CAF2  16   8   STA $05           ; Integer X from the directory.
87:CAF4  16   8   LDA $D340,X
87:CAF7  16   8   STA $08           ; Integer Y.
87:CAF9  16   8   LDA #$D316
87:CAFC  16   8   STA $20           ; First descriptor.
87:CAFE  16   8   LDA #$B2E0
87:CB01  16   8   STA $31
87:CB03  16   8   SEP #$20
87:CB05   8   8   LDA $1F7A
87:CB08   8   8   CMP #$02
87:CB0A   8   8   BEQ $87:CB10      ; Stage two rises.
87:CB0C   8   8   CMP #$05
87:CB0E   8   8   BNE $87:CB15      ; Stage five also rises.
87:CB10   8   8   STZ $02           ; Enter secondary zero before allocation.
87:CB12   8   8   JSR $CF38         ; Single attempt. Return flags ignored.
87:CB15   8   8   RTL
```

### 87:CF38

One small-slot request.

```asm
; Source    M   X   Instruction       Interpretation
87:CF38   8   8   JSL $8282D3       ; First free word in 31 slots.
```

### 87:CF3C

Allocator returns M8/X16.

```asm
; Source    M   X   Instruction       Interpretation
87:CF3C   8  16   BNE $87:CF5A      ; Z clear skips every child store.
87:CF3E   8  16   INC $0000,X
87:CF41   8  16   LDA #$10
87:CF43   8  16   STA $000A,X       ; Small $10.
87:CF46   8  16   LDA #$1D
87:CF48   8  16   STA $000B,X       ; Subtype $1D.
87:CF4B   8  16   STZ $0011,X       ; Clear attributes. Secondary byte is not initialized here.
87:CF4E   8  16   REP #$20
87:CF50  16  16   LDA $05
87:CF52  16  16   STA $0005,X       ; Copy integer X.
87:CF55  16  16   LDA $08
87:CF57  16  16   STA $0008,X       ; Copy integer Y. Leave both fractions untouched.
```

### 87:CF5A

Both outcomes.

```asm
; Source    M   X   Instruction       Interpretation
87:CF5A  16  16   SEP #$30          ; Normalize M and X. Failed allocation already has M8.
87:CF5C   8   8   RTS               ; M8/X8. Success N and Z reflect the actor Y word. Failure low A one, C set, N and Z clear. D and DBR unchanged.
```

### 80:F4A7

Small $10 relay, child D, M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
80:F4A7   8   8   JSL $82ED9E       ; Separate lifetime.
80:F4AB   8   8   RTS
```

### 82:ED9E

Child setup as in x1-actor-64.

```asm
; Source    M   X   Instruction       Interpretation
82:ED9E   8   8   LDA $01
82:EDA0   8   8   BNE $82:EDD2
82:EDA2   8   8   INC $01
82:EDA4   8   8   LDA $0B
82:EDA6   8   8   ASL A
82:EDA7   8   8   ASL A
82:EDA8   8   8   TAY               ; Subtype $1D gives byte offset $74.
82:EDA9   8   8   LDA $DD21,Y       ; Resource $25.
82:EDAC   8   8   TAX
82:EDAD   8   8   LDA $7F8200,X
82:EDB1   8   8   STA $18
82:EDB3   8   8   LDA $11
82:EDB5   8   8   AND #$70
82:EDB7   8   8   STA $11
82:EDB9   8   8   LDA $7F8300,X
82:EDBD   8   8   AND #$0F
82:EDBF   8   8   TSB $11           ; Only resource low bits on this child.
82:EDC1   8   8   LDA $DD24,Y
82:EDC4   8   8   STA $12           ; Queue offset zero.
82:EDC6   8   8   LDA $DD22,Y
82:EDC9   8   8   STA $16           ; Group $26.
82:EDCB   8   8   LDA $DD23,Y
82:EDCE   8   8   JML $848F07       ; Selector four, duration 48. Return before presentation.
```

### 82:EDD2

Clean secondary byte assumed.

```asm
; Source    M   X   Instruction       Interpretation
82:EDD2   8   8   LDX $02
82:EDD4   8   8   JMP ($EDD7,X)     ; Offset zero.
```

### 82:EDDF

Check prior marker.

```asm
; Source    M   X   Instruction       Interpretation
82:EDDF   8   8   LDA $0F
82:EDE1   8   8   BPL $82:EDE7
82:EDE3   8   8   JML $828398       ; Release on the visit after the sign became negative.
```

### 82:EDE7

Nonnegative marker.

```asm
; Source    M   X   Instruction       Interpretation
82:EDE7   8   8   JSL $848EEA       ; Advance one tick.
82:EDEB   8   8   LDA $0B
82:EDED   8   8   CMP #$1D
82:EDEF   8   8   BEQ $82:EDF5      ; Subtype $1D takes the special branch.
82:EDF1   8   8   JML $8280B4       ; Narrower bounds for other subtypes.
```

### 82:EDF5

Emergence only.

```asm
; Source    M   X   Instruction       Interpretation
82:EDF5   8   8   JML $82808F       ; Present for relative integer X in [-96,352) and Y in [-80,304), subject to queue capacity.
```

### 87:CB16

Active capsule.

```asm
; Source    M   X   Instruction       Interpretation
87:CB16   8   8   JSL $82806E       ; Range gate.
87:CB1A   8   8   BCC $87:CB20
87:CB1C   8   8   JML $828387       ; Release when outside.
```

### 87:CB20

Before rising, use two body and contact pairs as in x1-shared-87cef3.

```asm
; Source    M   X   Instruction       Interpretation
87:CB20   8   8   LDA #$80
87:CB22   8   8   TSB $2C
87:CB24   8   8   REP #$21
87:CB26  16   8   LDA $0F
87:CB28  16   8   AND #$000F
87:CB2B  16   8   ADC #$D316
87:CB2E  16   8   STA $20           ; First descriptor plus marker low nibble.
87:CB30  16   8   JSL $82D7D0       ; First platform pass.
87:CB34  16   8   JSR $CFE1         ; Advance descriptor.
87:CB37  16   8   JSL $849A02       ; First contact.
87:CB3B  16   8   LDA $0F
87:CB3D  16   8   AND #$000F
87:CB40  16   8   CLC
87:CB41  16   8   ADC #$D31A
87:CB44  16   8   STA $20
87:CB46  16   8   JSL $82D7D0       ; Second platform pass.
87:CB4A  16   8   JSR $CFE1         ; Advance descriptor again.
87:CB4D  16   8   JSL $849A02       ; Second contact.
87:CB51  16   8   SEP #$20
87:CB53   8   8   LDX $02
87:CB55   8   8   JSR ($CB60,X)     ; Call secondary handler.
87:CB58   8   8   JSL $848FCA       ; After rising, X may instead be 16 bits on spark attempts. Continue presentation setup.
87:CB5C   8   8   JML $82808F       ; Broad bounds.
```

### 87:CB6A

Rising. Secondary zero.

```asm
; Source    M   X   Instruction       Interpretation
87:CB6A   8   8   LDX $03
87:CB6C   8   8   BNE $87:CB97      ; Setup only once.
87:CB6E   8   8   INC $03
87:CB70   8   8   REP #$20
87:CB72  16   8   LDA #$0200
87:CB75  16   8   STA $1C           ; Upward two pixels.
87:CB77  16   8   LDA #$2C00
87:CB7A  16   8   STA $29           ; Probe at X, Y + 44.
87:CB7C  16   8   SEP #$20
87:CB7E   8   8   LDA $1F7A
87:CB81   8   8   CMP #$02
87:CB83   8   8   BNE $87:CB8B
87:CB85   8   8   LDA #$20
87:CB87   8   8   JSL $8088A2       ; CPU request $20 only for stage two.
87:CB8B   8   8   LDA #$40
87:CB8D   8   8   JSL $84A311       ; Horizontal shake for 64 visits.
87:CB91   8   8   LDA #$00
87:CB93   8   8   JSL $848F07       ; Start selector zero.
87:CB97   8   8   LDA $1F7A
87:CB9A   8   8   CMP #$05
87:CB9C   8   8   BEQ $87:CBA4      ; Stage five skips both debris calls.
87:CB9E   8   8   JSR $CF5D         ; Large pieces on multiples of 16.
87:CBA1   8   8   JSR $CF90         ; Spark on multiples of four even after failure.
87:CBA4   8   8   JSL $8490A0       ; Sample foreground before movement. X16 after a spark attempt, X8 otherwise. The following instructions decode identically.
87:CBA8   8   8   CMP #$34          ; Unsigned raw byte comparison. No six-bit mask.
87:CBAA   8   8   BCS $87:CBB2
87:CBAC   8   8   LDA #$02
87:CBAE   8   8   STA $02           ; Below $34 enter idle.
87:CBB0   8   8   STZ $03
87:CBB2   8   8   JSL $82825D       ; Move up even on the idle transition.
87:CBB6   8   8   JSL $848EEA       ; Advance.
87:CBBA   8   8   RTS               ; Return M8. X width depends on spark attempt.
```

### 87:CF5D

First packet.

```asm
; Source    M   X   Instruction       Interpretation
87:CF5D   8   8   LDA $0B9C
87:CF60   8   8   AND #$0F          ; Use the global clock.
87:CF62   8   8   BNE $87:CF8F
87:CF64   8   8   REP #$10
87:CF66   8  16   LDY #$0003
87:CF69   8  16   JSL $8282D3       ; Up to four attempts in descending order.
87:CF6D   8  16   BNE $87:CF8D      ; Stop on first failure.
87:CF6F   8  16   INC $0000,X
87:CF72   8  16   LDA #$2B
87:CF74   8  16   STA $000A,X
87:CF77   8  16   TYA
87:CF78   8  16   CLC
87:CF79   8  16   ADC #$2A
87:CF7B   8  16   ORA #$80
87:CF7D   8  16   STA $000B,X       ; Small $2B subtype $AD down through $AA.
87:CF80   8  16   LDA #$30
87:CF82   8  16   STA $0011,X
87:CF85   8  16   PHY
87:CF86   8  16   JSR $CFB3         ; One positioning draw per successful piece.
87:CF89   8  16   PLY
87:CF8A   8  16   DEY
87:CF8B   8  16   BPL $87:CF69
87:CF8D   8  16   SEP #$10          ; Return to byte indexes.
87:CF8F   8   8   RTS
```

### 87:CF90

Second packet.

```asm
; Source    M   X   Instruction       Interpretation
87:CF90   8   8   LDA $0B9C
87:CF93   8   8   BIT #$03          ; Test low two clock bits.
87:CF95   8   8   BNE $87:CFB0
87:CF97   8   8   JSL $8282D3       ; One independent claim.
```

### 87:CF9B

After the allocator.

```asm
; Source    M   X   Instruction       Interpretation
87:CF9B   8  16   BNE $87:CFB0
87:CF9D   8  16   INC $0000,X
87:CFA0   8  16   LDA #$31
87:CFA2   8  16   STA $000A,X       ; Small $31.
87:CFA5   8  16   STZ $000B,X       ; Subtype zero.
87:CFA8   8  16   LDA #$30
87:CFAA   8  16   STA $0011,X
87:CFAD   8  16   JSR $CFB3         ; Use the same positioning routine.
```

### 87:CFB0

Spark return.

```asm
; Source    M   X   Instruction       Interpretation
87:CFB0   8   8   SEP #$20          ; Restore A width only. Indexes stay wide if allocation was attempted.
87:CFB2   8   8   RTS
```

### 87:CFB3

X16 points at the accepted small slot.

```asm
; Source    M   X   Instruction       Interpretation
87:CFB3   8  16   REP #$21
87:CFB5  16  16   LDA $1F7A
87:CFB8  16  16   AND #$00FF
87:CFBB  16  16   ASL A
87:CFBC  16  16   ASL A
87:CFBD  16  16   TAY               ; Four times stage.
87:CFBE  16  16   LDA $D340,Y       ; Use original table Y. ASL left C clear for these stage values.
87:CFC1  16  16   ADC #$FFD0
87:CFC4  16  16   STA $0008,X       ; Subtract 48 independently of the capsule's current Y.
87:CFC7  16  16   JSL $849086       ; Horizontal draw.
87:CFCB  16  16   AND #$001F
87:CFCE  16  16   STA $0000
87:CFD1  16  16   LDA $05
87:CFD3  16  16   CLC
87:CFD4  16  16   ADC #$FFF0
87:CFD7  16  16   CLC
87:CFD8  16  16   ADC $0000
87:CFDB  16  16   STA $0005,X       ; Current capsule X minus 16 plus 0..31.
87:CFDE  16  16   SEP #$20
87:CFE0   8  16   RTS               ; M8/X16.
```

## Sources

- `docs/parity/native-code/x1/x1-event-1d.md`
- `docs/parity/native-code/x1/x1-shared-87cef3.md`
- `docs/parity/native-code/x1/x1-actor-64.md`
- `docs/parity/native-code/x1/x1-shared-819e0e.md`
- `docs/parity/native-code/x1/x1-service-8490a0.md`
- `docs/parity/native-code/x1/x1-service-84a333.md`
- `XSharp/Engine/Players/X1ArmorCapsuleWorldControl.cs`
- `XSharp/Engine/Players/X1CapsuleWorldData.g.cs`
- `XSharp/Engine/Entities/Objects/ArmorCapsule.X1.cs`
- `XSharp.Tests/X1CapsuleWorldTests.cs`
- `tools/parity/test_x1_banks07_08.py`

## Open questions

- Regression case. Stage two starts at (1752, 496), stage five at (4040, 721). Deny the first child, then test rising at material $33, $34 and $40. Verify the last step still subtracts two. After a prior movement, stage two debris at clock zero still uses Y 448. Vary vacancies from zero to five. A clean emergence child presents on visits 2..49 if in bounds.
- X1ArmorCapsuleWorldControl matches the declining piece order, independent spark request, fixed debris base and final motion. ArmorCapsule.X1.cs always rejects rising debris and handles InitializeBody without a corresponding CreateEmergence consumer. This loses the admitted effects and their RNG draws. It also masks CollisionData to six bits. If that input can carry $40, the adapter passes zero where the native raw comparison would continue rising. Confirm the actual material domain before treating this conditional difference as a live defect.
- The test seeds a controlled layout and collision pointer and calls the rising action separately from player collision. Verify activation timing, stale child +$02, global clock and shared pool pressure in gameplay. The actor's later acquisition and hologram use separate paths. These offsets and stages apply to X1 only.
