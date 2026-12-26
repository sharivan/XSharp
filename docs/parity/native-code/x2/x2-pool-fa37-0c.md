# X2 — Crystal Snail shot $0C, active counts and the final buffer byte

X2 USA shot $0C is a dynamic request from Crystal Snail after the 600-tick boss counter has already been written. Allocation failure leaves that counter armed. Fresh positive shot status requires an ordinary visit to set bit 7. The next visit also counts as active update 1. Active updates 16 through 176 inject 11 central pairs at intervals of 16. Updates 32 through 176 first scan both halves on the same interval, ten times in total. The active routine expires on visit 181, queues release on 182 and frees the slot on 183. CrystalSnailShot uses the same turn gates. The backward moves start at source +$1BA and destination +$1BE with 220 bytes. They write byte offsets 446 down through 227. The center reset replaces byte 227. At word 223 only its low byte moves, while its high byte remains from the full copy. The shared managed Array.Copy moves all 110 words, including that high byte. The managed expansion table agrees with all 40 control words at $06:B7ED. In a byte-level calculation at constant camera Y $0100, active update 66 first differs at word 223 with $01F7 from MVP versus $00F7 from a word copy. There are 45 unequal final words over 180 updates at that anchor, with words 0 through 222 equal throughout. At $0109 the same calculation has no differences. On a fixed anchor both scans together use offset indices 2, 3, 4 respectively 20, 18, 16 times and write 492 adjustments over the lifetime. A displaced last high byte cannot be inferred from a whole-word copy.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Shot $0C | +$00 | 1 | Occupation is initially 1. Bit 7 allows the restricted pass after the first visit. | `07:BF5D`, `80:D184`, `80:D188`, `01:CEC3`, `00:DB69` |
| Shot $0C | +$01 | 1 | Even offsets 0, 6, 2, 4, 12 in normal order. Offsets 8, 10 and 12 share cleanup. | `01:CEAE`, `01:CEC9`, `01:CECE`, `01:D048`, `01:D053`, `00:DB69` |
| Shot $0C | +$0A | 1 | Shot pool ID $0C. | `07:BF62`, `80:D1BA` |
| Shot $0C | +$11 | 2 | Indirect word base $D000 or $D200, used with bank $7F during the scan. | `01:CF45`, `01:CF91`, `01:CFA8`, `01:CFC6`, `01:CFDA`, `01:CFF9` |
| Shot $0C | +$14 | 2 | Camera Y retained for the two scans. | `01:CF9F`, `01:CFAB`, `01:CFC4`, `01:CFD7`, `01:CFF7` |
| Shot $0C | +$28 | 1 | Cleared on first visit. | `01:CEC5` |
| Shot $0C | +$37 | 2 | Pair injection countdown. Initial 16 and reload 16. | `01:CEE9`, `01:D00E`, `01:D015` |
| Shot $0C | +$39 | 1 | Destination parity is bit zero. The surrounding word load includes part of the scan countdown, but LSR branches only on bit zero. | `01:CEF8`, `01:CEFB`, `01:D017`, `01:D01A`, `01:D03C`, `01:D040` |
| Shot $0C | +$3A | 2 | Scan countdown. Initial 32 and reload 16. | `01:CEEE`, `01:CF93`, `01:CF9A` |
| Shot $0C | +$3C | 1 | Lifetime measured in active visits, including the fallthrough from mode 6. | `01:CEF4`, `01:D042`, `01:D044` |
| Crystal Snail | +$0C | 2 | Boss slow-time count of 600 remains independent of shot allocation and lifetime. | `07:BB36`, `07:BF28`, `07:BF38` |
| Low WRAM | $1F26 | 1 | Restriction flag read by the shot scheduler. Separate from the two holds written at $07:BF47 and $07:BF4A. | `80:D169`, `80:D197`, `07:BF47`, `07:BF4A` |
| Low WRAM | $1F4F | 1 | Incremented once on setup. Balanced on ordinary expiration. Direct cleanup bypasses that decrement. | `01:CED0`, `01:D04D`, `01:D056` |
| Low WRAM | $08DF | 7 | Control block copied from $06:DEFC. Expiration clears only the first byte locally. | `01:CED9`, `01:CEDF`, `01:D04A` |
| Low WRAM | $0962 | 10 | Alternating ten-byte transfer target from $06:DF03 or $06:DF0D. | `01:CF01`, `01:CF07`, `01:CF4D`, `01:CF53` |
| Low WRAM | $1E60 | 2 | Camera Y. Read afresh at initialization, every center fill, each scan and each pair injection. | `01:D05A`, `01:CF2F`, `01:CF7B`, `01:CF9C`, `01:D01C`, `01:D02C` |
| Bank $7F | $D000 | 448 | First array of 224 words. Even parity builds here, odd parity starts by copying this array. | `01:D064`, `01:CF13`, `01:CF1F`, `01:CF2B`, `01:CF5F` |
| Bank $7F | $D200 | 448 | Second array of 224 words. Odd parity builds here, even parity starts by copying this array. | `01:D067`, `01:CF13`, `01:CF5F`, `01:CF6B`, `01:CF77` |
| Bank $06 | $B7ED | 10 | Five 16-bit relative byte offsets $000A, $000A, $0012, $0020, $0036. Fixed-camera positive differences 1, 2 and 3 index entries 2, 3 and 4. Those runs contain 6, 10 and 12 words before their zero terminators. | `01:CFB8`, `01:CFBD`, `01:CFE7`, `01:CFEC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Save previous coordinates and run the shot. |
| `80:D18B` | `B4 D1` | `80` | `80:D1B4` | `80:D18A` | Negative status runs the shot without the coordinate backup. |
| `80:D194` | `59 D8 00` | encoded | `00:D859` | `80:D193` | Otherwise only run the visibility gate. |
| `80:FA4F` | `D4 FA` | `80` | `80:FAD4` | `80:D1BE` | ID $0C in the $FA37 program-bank table at twice its byte ID. |
| `80:FAD5` | `AE CE 01` | encoded | `01:CEAE` | `80:FAD4` | Enter $01CEAE with byte A and indexes. |
| `07:BB3F` | `49 85 00` | encoded | `00:8549` | `07:BB3E` | Control command. |
| `07:BB43` | `57 BF` | `07` | `07:BF57` | `07:BB42` | Attempt to allocate shot ID $0C once here. |
| `07:BB46` | `9B BE` | `07` | `07:BE9B` | `07:BB45` | Continue whether allocation succeeded or failed. |
| `07:BF58` | `1C DB 00` | encoded | `00:DB1C` | `07:BF57` | Both returns use a byte accumulator and a wide slot address. |
| `07:BF35` | `49 85 00` | encoded | `00:8549` | `07:BF34` | Command while time remains. |
| `07:BB49` | `73 C6 08` | encoded | `08:C673` | `07:BB48` | Advance without starting the timer or requesting the shot. |
| `01:CEB3` | `C1 CE` | `01` | `01:CEC1` | `01:CEB0` | Offset $00. Set status bit 7 and return. |
| `01:CEB5` | `F6 CE` | `01` | `01:CEF6` | `01:CEB0` | Offset $02. One active update. |
| `01:CEB7` | `51 D0` | `01` | `01:D051` | `01:CEB0` | Offset $04. Set delayed cleanup mode. |
| `01:CEB9` | `CC CE` | `01` | `01:CECC` | `01:CEB0` | Offset $06. Initialize both working buffers and start. |
| `01:CEBB` | `56 D0` | `01` | `01:D056` | `01:CEB0` | Offset $08. Shared cleanup. |
| `01:CEBD` | `56 D0` | `01` | `01:D056` | `01:CEB0` | Offset $0A. Shared cleanup. |
| `01:CEBF` | `56 D0` | `01` | `01:D056` | `01:CEB0` | Offset $0C. Shared cleanup. |
| `01:CEE4` | `5A D0` | `01` | `01:D05A` | `01:CEE3` | Fill both 224-word buffers with the current camera Y. |
| `01:D057` | `67 DB 00` | encoded | `00:DB67` | `01:D056` | Jump to generic cleanup without revisiting the normal expiration. |
| `01:CED7` | `FC DE` | `06` | `06:DEFC` | `01:CED6` | Seven-byte transfer source, bank supplied by MVN. |
| `01:CEFF` | `03 DF` | `06` | `06:DF03` | `01:CEFE` | Even-phase control transfer source. |
| `01:CF4B` | `0D DF` | `06` | `06:DF0D` | `01:CF4A` | Odd-phase control transfer source. |
| `01:CFB9` | `ED B7 06` | encoded | `06:B7ED` | `01:CFB8` | First half, read relative offset. |
| `01:CFBE` | `ED B7 06` | encoded | `06:B7ED` | `01:CFBD` | First half, read run word. |
| `01:CFE8` | `ED B7 06` | encoded | `06:B7ED` | `01:CFE7` | Second half, read relative offset. |
| `01:CFED` | `ED B7 06` | encoded | `06:B7ED` | `01:CFEC` | Second half, read run word. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D15A

Ordinary shot pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318        ; Start at the first shot record.
80:D15F  16   8   TCD               ; Set direct page to this slot.
80:D160  16   8   SEP #$30
80:D162   8   8   LDA $00           ; Check occupation as a byte.
80:D164   8   8   BEQ $80:D169
80:D166   8   8   JSR $D1AA         ; Save previous coordinates and run the shot.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; A change in the restriction byte can switch traversal during this pass.
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040        ; Stride 64 bytes.
80:D174  16   8   CMP #$1518        ; Stop before $1518.
80:D177  16   8   BCC $80:D15F
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Restricted shot pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318
80:D181  16   8   TCD
80:D182  16   8   SEP #$30
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197      ; Empty skips.
80:D188   8   8   BPL $80:D18F      ; An occupied positive status cannot run the shot here.
80:D18A   8   8   JSR $D1B4         ; Negative status runs the shot without the coordinate backup.
80:D18D   8   8   BRA $80:D197      ; Recheck the restriction byte.
```

### 80:D18F

Restricted continuation.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; A positive slot with no draw flag skips.
80:D193   8   8   JSL $00D859       ; Otherwise only run the visibility gate.
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; Switch to the ordinary increment if $1F26 has cleared.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040
80:D1A2  16   8   CMP #$1518        ; Use the same eight-slot range.
80:D1A5  16   8   BCC $80:D181
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 80:D1AA

Shared shot dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Ordinary entry backs up X.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24           ; Back up Y.
80:D1B4  16   8   SEP #$20          ; Restricted entry joins here.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear the old draw flag.
80:D1BA   8   8   LDA $0A
80:D1BC   8   8   ASL A             ; Double ID in byte A.
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Jump via the local bank $80 word table.
```

### 80:FAD4

ID $0C local bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FAD4   8   8   JSL $01CEAE       ; Enter $01CEAE with byte A and indexes.
80:FAD8   8   8   RTS               ; Return to the slot sweep.
```

### 07:BB2D

Crystal Snail arms a separate timer.

```asm
; Source    M   X   Instruction       Interpretation
07:BB2D   8   8   LDA $0F
07:BB2F   8   8   BPL $07:BB48      ; Await the sign bit of the script status.
07:BB31   8   8   REP #$20
07:BB33  16   8   LDA #$0258        ; 600 ordinary combat ticks.
07:BB36  16   8   STA $0C           ; Store the full word before attempting allocation.
07:BB38  16   8   STZ $1C           ; Zero vertical velocity.
07:BB3A  16   8   SEP #$20
07:BB3C   8   8   LDA #$44
07:BB3E   8   8   JSL $008549       ; Control command.
07:BB42   8   8   JSR $BF57         ; Attempt to allocate shot ID $0C once here.
07:BB45   8   8   JMP $BE9B         ; Continue whether allocation succeeded or failed.
```

### 07:BF57

Request a shot.

```asm
; Source    M   X   Instruction       Interpretation
07:BF57   8   8   JSL $00DB1C       ; Both returns use a byte accumulator and a wide slot address.
```

### 07:BF5B

Commit or skip.

```asm
; Source    M   X   Instruction       Interpretation
07:BF5B   8  16   BNE $07:BF65      ; No free header skips both writes.
07:BF5D   8  16   INC $0000,X       ; Claim the slot by setting status to 1.
07:BF60   8  16   LDA #$0C
07:BF62   8  16   STA $000A,X       ; Set ID $0C. No parity reset, parent pointer or coordinate copy here.
07:BF65   8  16   SEP #$10          ; Normalize index width before returning.
07:BF67   8   8   RTS
```

### 00:DB1C

Eight shot slots.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318        ; Start at $1318.
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; Return success for a zero status and mode pair.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Advance $40 bytes.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518        ; Exclusive end $1518.
00:DB2F  16  16   BCC $00:DB21
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Return nonzero on exhaustion.
00:DB35   8  16   RTL
```

### 00:DAFF

Allocation success.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and restore byte A. X remains wide.
00:DB01   8  16   RTL
```

### 07:BF19

Independent boss timer.

```asm
; Source    M   X   Instruction       Interpretation
07:BF19   8   8   LDA $09FF
07:BF1C   8   8   AND #$7F          ; Check player HP bits.
07:BF1E   8   8   BNE $07:BF26
07:BF20   8   8   LDA #$01
07:BF22   8   8   STA $0C           ; With no HP reduce the timer to one.
07:BF24   8   8   STZ $0D
07:BF26   8   8   REP #$20
07:BF28  16   8   LDA $0C
07:BF2A  16   8   BEQ $07:BF54      ; Already zero skips hold writes.
07:BF2C  16   8   AND #$003F
07:BF2F  16   8   BNE $07:BF38      ; Send a control command only at multiples of 64.
07:BF31  16   8   LDA #$0045
07:BF34  16   8   JSL $008549       ; Command while time remains.
07:BF38  16   8   DEC $0C           ; Decrement boss time separately from the shot.
07:BF3A  16   8   SEP #$20
07:BF3C   8   8   BEQ $07:BF4E      ; On expiration clear both hold bytes.
07:BF3E   8   8   LDA $09CC
07:BF41   8   8   AND #$01
07:BF43   8   8   BEQ $07:BF4E      ; Also clear on even ticks.
07:BF45   8   8   LDA #$01
07:BF47   8   8   STA $1F24         ; Player hold.
07:BF4A   8   8   STA $1F25         ; Weapon hold. The shot scheduler reads the different byte $1F26.
07:BF4D   8   8   RTS
```

### 07:BF4E

Clear holds.

```asm
; Source    M   X   Instruction       Interpretation
07:BF4E   8   8   STZ $1F24         ; Clear player hold.
07:BF51   8   8   STZ $1F25         ; Clear weapon hold.
07:BF54   8   8   SEP #$20          ; Already-zero time enters here with wide A. Both paths leave byte A.
07:BF56   8   8   RTS
```

### 07:BB48

Pending trigger.

```asm
; Source    M   X   Instruction       Interpretation
07:BB48   8   8   JSL $08C673       ; Advance without starting the timer or requesting the shot.
07:BB4C   8   8   RTS
```

### 01:CEAE

Shot lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
01:CEAE   8   8   LDX $01           ; Use +$01 as a byte offset without scaling.
01:CEB0   8   8   JMP ($CEB3,X)     ; Read a word in program bank $01.
```

### 01:CEC1

First visit.

```asm
; Source    M   X   Instruction       Interpretation
01:CEC1   8   8   LDA #$80
01:CEC3   8   8   TSB $00           ; Set bit 7 while retaining other status bits.
01:CEC5   8   8   STZ $28           ; Clear byte +$28.
01:CEC7   8   8   LDA #$06
01:CEC9   8   8   STA $01           ; Select 6. Neither loop counter is initialized yet.
01:CECB   8   8   RTL               ; Leave the active work for the next eligible dispatch.
```

### 01:CECC

Second visit initializes active work.

```asm
; Source    M   X   Instruction       Interpretation
01:CECC   8   8   LDA #$02
01:CECE   8   8   STA $01           ; The next ordinary visit uses mode 2.
01:CED0   8   8   INC $1F4F         ; Increment the shared byte once.
01:CED3   8   8   REP #$30
01:CED5  16  16   PHB               ; Preserve data bank across the forward copy.
01:CED6  16  16   LDX #$DEFC
01:CED9  16  16   LDY #$08DF
01:CEDC  16  16   LDA #$0006        ; Block move count is A plus one.
01:CEDF  16  16   MVN $06,$00       ; MVN operands 00 06 copy seven bytes from $06:DEFC to $00:08DF.
01:CEE2  16  16   PLB               ; Restore DBR after MVN selected the destination bank.
01:CEE3  16  16   JSR $D05A         ; Fill both 224-word buffers with the current camera Y.
01:CEE6  16  16   LDA #$0010
01:CEE9  16  16   STA $37           ; First pair injection on active update 16.
01:CEEB  16  16   LDA #$0020
01:CEEE  16  16   STA $3A           ; First scan on active update 32.
01:CEF0  16  16   SEP #$30
01:CEF2   8   8   LDA #$B4
01:CEF4   8   8   STA $3C           ; Load 180 and fall through. This visit is active update 1.
```

### 01:CEF6

Even phase targets $7F:D000.

```asm
; Source    M   X   Instruction       Interpretation
01:CEF6   8   8   REP #$30
01:CEF8  16  16   LDA $39           ; A word load also sees the low scan counter byte. Only carry from bit zero matters.
01:CEFA  16  16   LSR A
01:CEFB  16  16   BCS $01:CF49      ; Set bit selects the other buffer.
01:CEFD  16  16   PHB
01:CEFE  16  16   LDX #$DF03
01:CF01  16  16   LDY #$0962
01:CF04  16  16   LDA #$0009
01:CF07  16  16   MVN $06,$00       ; Copy ten control bytes from $06:DF03 to $00:0962.
01:CF0A  16  16   LDX #$D200
01:CF0D  16  16   LDY #$D000
01:CF10  16  16   LDA #$01BF
01:CF13  16  16   MVN $7F,$7F       ; Forward copy 448 bytes from $7F:D200 to $7F:D000.
01:CF16  16  16   LDX #$D004
01:CF19  16  16   LDY #$D000
01:CF1C  16  16   LDA #$00DB
01:CF1F  16  16   MVN $7F,$7F       ; Forward overlapping move. Source words 2 through 111 become words 0 through 109.
01:CF22  16  16   LDX #$D1BA
01:CF25  16  16   LDY #$D1BE
01:CF28  16  16   LDA #$00DB
01:CF2B  16  16   MVP $7F,$7F       ; Backward byte move from +$1BA to +$1BE, spanning destination +$1BE down through +$0E3. Word 223 receives only its low byte.
01:CF2E  16  16   PLB               ; Restore caller DBR.
01:CF2F  16  16   LDA $1E60
01:CF32  16  16   STA $7FD0DC       ; Refresh center words 110 through 113 with camera Y.
01:CF36  16  16   STA $7FD0DE
01:CF3A  16  16   STA $7FD0E0
01:CF3E  16  16   STA $7FD0E2
01:CF42  16  16   LDA #$D000
01:CF45  16  16   STA $11           ; Indirect operations use the destination, in bank $7F during the scan.
01:CF47  16  16   BRA $01:CF93      ; Join the common update.
```

### 01:CF49

Odd phase targets $7F:D200.

```asm
; Source    M   X   Instruction       Interpretation
01:CF49  16  16   PHB
01:CF4A  16  16   LDX #$DF0D
01:CF4D  16  16   LDY #$0962
01:CF50  16  16   LDA #$0009
01:CF53  16  16   MVN $06,$00       ; Copy ten alternate control bytes from $06:DF0D to $00:0962.
01:CF56  16  16   LDX #$D000
01:CF59  16  16   LDY #$D200
01:CF5C  16  16   LDA #$01BF
01:CF5F  16  16   MVN $7F,$7F       ; Forward copy from $7F:D000 to $7F:D200.
01:CF62  16  16   LDX #$D204
01:CF65  16  16   LDY #$D200
01:CF68  16  16   LDA #$00DB
01:CF6B  16  16   MVN $7F,$7F       ; Move the low half toward index zero.
01:CF6E  16  16   LDX #$D3BA
01:CF71  16  16   LDY #$D3BE
01:CF74  16  16   LDA #$00DB
01:CF77  16  16   MVP $7F,$7F       ; As in the even path the 220 bytes stop one byte short of the final high byte.
01:CF7A  16  16   PLB               ; Restore caller DBR.
01:CF7B  16  16   LDA $1E60
01:CF7E  16  16   STA $7FD2DC       ; Reset center indices 110 through 113, including byte +$0E3.
01:CF82  16  16   STA $7FD2DE
01:CF86  16  16   STA $7FD2E0
01:CF8A  16  16   STA $7FD2E2
01:CF8E  16  16   LDA #$D200
01:CF91  16  16   STA $11           ; Set the active indirect base to $D200.
```

### 01:CF93

Periodic scan of the lower-index half.

```asm
; Source    M   X   Instruction       Interpretation
01:CF93  16  16   DEC $3A
01:CF95  16  16   BNE $01:D00E      ; Skip both scans while the 16-bit count remains nonzero.
01:CF97  16  16   LDA #$0010
01:CF9A  16  16   STA $3A           ; Reload to 16 after the first 32 updates.
01:CF9C  16  16   LDA $1E60
01:CF9F  16  16   STA $14           ; Reference is current integer camera Y.
01:CFA1  16  16   PEA $067F         ; Push $06 then $7F.
01:CFA4  16  16   PLB               ; Use $7F for the indirect data bank. Absolute long table reads still use $06.
01:CFA5  16  16   LDY #$00DE        ; Start at word 111.
01:CFA8  16  16   LDA ($11),Y
01:CFAA  16  16   SEC
01:CFAB  16  16   SBC $14           ; Subtract reference from buffer value.
01:CFAD  16  16   BEQ $01:CFD0      ; Zero skips one word.
01:CFAF  16  16   CMP #$0004
01:CFB2  16  16   BCC $01:CFB5      ; For unsigned delta 1 to 3, use delta plus one. Otherwise DEC then INC is net zero.
01:CFB4  16  16   DEC A
01:CFB5  16  16   INC A
01:CFB6  16  16   ASL A             ; Double the resulting index for an offset word.
01:CFB7  16  16   TAX
01:CFB8  16  16   LDA $06B7ED,X     ; Fetch a byte offset relative to the same table base.
01:CFBC  16  16   TAX
01:CFBD  16  16   LDA $06B7ED,X     ; Read the next signed adjustment.
01:CFC1  16  16   BEQ $01:CFD0      ; A zero terminator skips one additional buffer word before resuming the scan.
01:CFC3  16  16   CLC
01:CFC4  16  16   ADC $14
01:CFC6  16  16   STA ($11),Y       ; Write reference plus adjustment.
01:CFC8  16  16   DEY
01:CFC9  16  16   DEY
01:CFCA  16  16   BMI $01:CFD4      ; Stop on Y underflow before increasing the table offset.
01:CFCC  16  16   INX
01:CFCD  16  16   INX
01:CFCE  16  16   BRA $01:CFBD      ; Advance to the next table word.
```

### 01:CFD0

Advance the first scan or start the higher-index half.

```asm
; Source    M   X   Instruction       Interpretation
01:CFD0  16  16   DEY
01:CFD1  16  16   DEY
01:CFD2  16  16   BPL $01:CFA8      ; Two-byte steps to offset zero inclusive.
01:CFD4  16  16   LDY #$00E0        ; Start at word 112.
01:CFD7  16  16   LDA $14
01:CFD9  16  16   SEC
01:CFDA  16  16   SBC ($11),Y       ; Reverse the subtraction order.
01:CFDC  16  16   BEQ $01:D006
01:CFDE  16  16   CMP #$0004
01:CFE1  16  16   BCC $01:CFE4      ; Use the same unsigned delta rule.
01:CFE3  16  16   DEC A
01:CFE4  16  16   INC A
01:CFE5  16  16   ASL A
01:CFE6  16  16   TAX
01:CFE7  16  16   LDA $06B7ED,X     ; Read the relative offset.
01:CFEB  16  16   TAX
01:CFEC  16  16   LDA $06B7ED,X     ; Follow that offset from the same base.
01:CFF0  16  16   BEQ $01:D006      ; Zero skips one word.
01:CFF2  16  16   EOR #$FFFF        ; Negate this adjustment before adding the reference.
01:CFF5  16  16   INC A
01:CFF6  16  16   CLC
01:CFF7  16  16   ADC $14
01:CFF9  16  16   STA ($11),Y       ; Write reference minus adjustment.
01:CFFB  16  16   INY
01:CFFC  16  16   INY
01:CFFD  16  16   CPY #$01C0
01:D000  16  16   BPL $01:D00D      ; At byte offset 448 exit without another read.
01:D002  16  16   INX
01:D003  16  16   INX
01:D004  16  16   BRA $01:CFEC      ; Continue through the run.
```

### 01:D006

Finish scan and test the independent injection timer.

```asm
; Source    M   X   Instruction       Interpretation
01:D006  16  16   INY
01:D007  16  16   INY
01:D008  16  16   CPY #$01C0
01:D00B  16  16   BMI $01:CFD7      ; Continue until byte offset 448.
01:D00D  16  16   PLB               ; Restore DBR to $06 from the explicit constant.
01:D00E  16  16   DEC $37           ; This decrement also runs on a skipped scan.
01:D010  16  16   BNE $01:D03A
01:D012  16  16   LDA #$0010
01:D015  16  16   STA $37           ; Repeat every 16 active updates.
01:D017  16  16   LDA $39
01:D019  16  16   LSR A
01:D01A  16  16   BCS $01:D02C      ; Use the pre-toggle phase.
01:D01C  16  16   LDA $1E60
01:D01F  16  16   INC A
01:D020  16  16   STA $7FD0DE       ; Set word 111 in the even target to camera Y plus one.
01:D024  16  16   DEC A
01:D025  16  16   DEC A
01:D026  16  16   STA $7FD0E0       ; Set word 112 to camera Y minus one.
01:D02A  16  16   BRA $01:D03A      ; Continue to the common phase toggle.
```

### 01:D02C

Odd phase injection.

```asm
; Source    M   X   Instruction       Interpretation
01:D02C  16  16   LDA $1E60
01:D02F  16  16   INC A
01:D030  16  16   STA $7FD2DE       ; Set the same pair in the odd destination.
01:D034  16  16   DEC A
01:D035  16  16   DEC A
01:D036  16  16   STA $7FD2E0       ; Subtract one from the current camera Y overall.
```

### 01:D03A

Toggle phase and expire after active update 180.

```asm
; Source    M   X   Instruction       Interpretation
01:D03A  16  16   SEP #$30
01:D03C   8   8   LDA $39
01:D03E   8   8   EOR #$01          ; Invert only bit zero. Other phase bits persist.
01:D040   8   8   STA $39
01:D042   8   8   DEC $3C           ; Decrement the eight-bit lifetime even on scan and injection visits.
01:D044   8   8   BNE $01:D050      ; Nonzero returns without touching the shared counter.
01:D046   8   8   LDA #$04
01:D048   8   8   STA $01           ; Queue mode 4.
01:D04A   8   8   STZ $08DF         ; Disable the local control byte.
01:D04D   8   8   DEC $1F4F         ; Balance the increment at $01:CED0.
01:D050   8   8   RTL
```

### 01:D051

One extra occupied visit.

```asm
; Source    M   X   Instruction       Interpretation
01:D051   8   8   LDA #$0C
01:D053   8   8   STA $01           ; Mode 4 writes mode $0C and returns.
01:D055   8   8   RTL
```

### 01:D056

Modes 8, 10 and 12.

```asm
; Source    M   X   Instruction       Interpretation
01:D056   8   8   JML $00DB67       ; Jump to generic cleanup without revisiting the normal expiration.
```

### 00:DB67

Generic cleanup for this pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Free header word.
00:DB6B  16   8   STZ $02           ; Clear two substate bytes.
00:DB6D  16   8   STZ $0E           ; Clear presentation word.
00:DB6F  16   8   STZ $2C           ; Clear +$2C word. Phase +$39 survives.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 01:D05A

Initialize both working arrays.

```asm
; Source    M   X   Instruction       Interpretation
01:D05A  16  16   LDA $1E60         ; Use the 16-bit integer camera Y.
01:D05D  16  16   PEA $067F         ; Arrange DBR $7F followed by $06.
01:D060  16  16   PLB
01:D061  16  16   LDX #$01BE        ; Start at byte offset 446.
01:D064  16  16   STA $D000,X       ; Write first array.
01:D067  16  16   STA $D200,X       ; Write second array.
01:D06A  16  16   DEX
01:D06B  16  16   DEX
01:D06C  16  16   BPL $01:D064      ; Descending by two includes offset zero for 224 iterations.
01:D06E  16  16   PLB               ; Restore DBR to the explicit bank $06.
01:D06F  16  16   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `XSharp.Bosses.X2/CrystalSnailShot.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `XSharpShared/Engine/Players/X2/X2CrystalHunterWarpControl.cs`
- `XSharpShared/Engine/Players/X2/X2CrystalHunterData.g.cs`
- `XSharp.Tests/X2CrystalHunterWarpTests.cs`

## Open questions

- Static ROM review and arithmetic comparison only. Visits count successful shot dispatches. No assumption about live frame scheduling, display consumption of the last word or camera anchors actually reached in the boss room. The Crystal Hunter fixture cited by the managed tests covers a separate entry. Its results are not evidence of a Crystal Snail capture.
- The managed warp step uses the camera anchor captured at turn 2 and starts with parity zero. The native routine rereads camera Y and toggles the existing parity bit. A constant anchor gives the same per-update values for either initial parity, with different target addresses. Neither the shot creator nor the shown cleanup clears +$39. The managed owner check can release the shot early. The native entry does not inspect an owner.
- The managed expansion guard rejects a relative index outside 0 through 4. Native comparison does not saturate deltas above 4. This review follows only the bounded paths from an unchanged anchor.
