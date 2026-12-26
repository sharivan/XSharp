# X3 — Two effect IDs share three part handlers

The X3 $F527 pool dispatches $1B and $1C to one bridge. The controller selects a part with the unscaled +$0B byte. No direct type 1 event for either ID occurs in the 1,637 supplied records. The two pool passes agree on the word table but differ in which slots run the controller. For part 0 assume DBR $06 from $008036. Bit 6 set after the flag adjustment selects X minus 26, clear selects plus 26. For part 2 bit 6 set selects plus six, clear selects minus six. The $02D859 allocator returns M8 X16 with Z set on success. Constructors reach their common SEP with M16 on success or M8 on failure. $1F29 nonzero chooses the selective pass at $80DA16. Only $1C is established in the three constructors here. $08A072 sets $7FCD90 before the allocation attempt. A full pool leaves that flag set on this path. Part 0 links to Blizzard Buffalo $03C861 through $03C896 and $03C95A. The $80F918 word points to the second owner bridge at $80F9D9.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Effect | +$0A | 1 | Byte ID doubled for word dispatch, $1B or $1C. | `80:DB17`, `80:DB3E`, `03:CDBE`, `08:A089`, `08:A0B9` |
| Effect | +$0B | 1 | Even byte offset into the local three-word table. | `01:CFB7`, `03:CDD1`, `08:A0A0`, `08:A0CB` |
| Effect | +$00 | 1 | Activity byte. Selective pass only calls the controller when bit 7 is set. | `80:DB0F`, `80:DB34` |
| Effect | +$0E | 1 | Prior submission in bit 7 controls the selective pass for positive slots. | `80:DB15`, `80:DB3C`, `80:DB47` |
| Effect | +$1A | 2 | For parts 0 and 2, absolute parent base dereferenced with X16. | `01:CFCB`, `01:CFF6`, `01:D027`, `03:CDDA`, `08:A0A6`, `08:A0D1` |
| Effect | +$1C | 1 | Part 0 caches parent low two bits across updates. Part 4 clears this byte. | `01:CFD6`, `01:CFDA`, `01:CFED`, `03:CDD6`, `01:D0B0` |
| Parent | +$3D | 1 | Part 0 is hidden when bits 0 and 1 are both clear. | `01:CFCD`, `03:C977` |
| Low RAM | $1F54 | 1 | Value 4 retires part 0 even before parent access. | `01:CFC2` |
| Effect | +$02 | 1 | Mirrors parent state on part 2. Local state 0, 2 or 4 on part 4. | `01:D050`, `01:D077`, `01:D092`, `01:D0A2` |
| Effect | +$03 | 1 | Part 2 initializes script only while this latch is zero. | `01:D05A`, `01:D060` |
| Effect | +$05 | 2 | Integer X. Part 0 adds signed $06:D9FA or $06:D9FC to parent X. Part 2 uses parent +$1A instead. | `01:D00C`, `01:D017`, `01:D03D`, `01:D0CB` |
| Effect | +$08 | 2 | Integer Y. Part 0 follows at minus four, part 2 copies directly. | `01:D020`, `01:D042`, `01:D0D0` |
| Effect | +$11 | 1 | Part 0 adds two to parent flags. Part 2 toggles bit 6. | `01:CFFD`, `01:D04B` |
| Effect | +$0F | 1 | Part 4 leaves state 2 on bit 7 set. | `01:D09C` |
| Effect | +$12 | 1 | Submission selector for parts 0, 4 and 2. | `03:CDCE`, `08:A093`, `08:A0C3` |
| Parent | +$1A | 2 | Part 2 uses this word as its X origin. | `01:D03A`, `08:9D53` |
| WRAM | $7FCD91 | 2 | Two adjacent bytes hold the remaining updates and the number of positive samples. Start at 30 and 0 in state 4. | `01:D088`, `01:D08C`, `01:D0A6`, `01:D0AC`, `01:D138`, `01:D12F`, `01:D152`, `01:D158` |
| Low RAM | $09DA | 1 | Player state must equal $1E to continue part 4 state 4. | `01:D0B6` |
| Low RAM | $09FF | 1 | Only $01 through $7F allow the time window to run. | `01:D114` |
| Low RAM | $00AC | 2 | A nonzero OR of both bytes adds one sample per eligible update. | `01:D122`, `01:D125` |
| WRAM | $7FCD90 | 1 | Part 4 continuation flag. Also used outside this effect. | `01:D0C0`, `01:D11D`, `01:D148`, `08:A034`, `08:A072`, `01:D0DE` |
| Effect | +$1D | 1 | Part 4 clears this with +$1C when entering state 4. | `01:D0B2` |
| Parent | +$03 | 1 | Part 0 caller advances to step 2 before allocation. | `03:C97B` |
| Parent | +$36 | 1 | Setup branch selecting the part 2 caller. | `08:9CF7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F55D` | `36 F6` | `80` | `80:F636` | `80:DB1B` | ID $1B in full pass. |
| `80:F55F` | `36 F6` | `80` | `80:F636` | `80:DB1B` | ID $1C in full pass. |
| `80:F637` | `B7 CF 01` | encoded | `01:CFB7` | `80:F636` | Common handler. |
| `01:CFBC` | `C2 CF` | `01` | `01:CFC2` | `01:CFB9` | Part 0. |
| `01:CFBE` | `25 D0` | `01` | `01:D025` | `01:CFB9` | Part 2. |
| `01:CFC0` | `77 D0` | `01` | `01:D077` | `01:CFB9` | Part 4. |
| `01:CFE3` | `F4 CF` | `01` | `01:CFF4` | `01:CFE2` | Part 0 transform. |
| `01:D07C` | `82 D0` | `01` | `01:D082` | `01:D079` | Part 4 setup. |
| `01:D07E` | `9C D0` | `01` | `01:D09C` | `01:D079` | Part 4 waits for status. |
| `01:D080` | `B6 D0` | `01` | `01:D0B6` | `01:D079` | Part 4 final stage. |
| `03:CDB4` | `59 D8 02` | encoded | `02:D859` | `03:CDB3` | Allocate part 0. |
| `08:A07F` | `59 D8 02` | encoded | `02:D859` | `08:A07E` | Allocate part 4. |
| `08:A0AF` | `59 D8 02` | encoded | `02:D859` | `08:A0AE` | Allocate part 2. |
| `01:D0BE` | `14 D1` | `01` | `01:D114` | `01:D0BD` | Evaluate eligibility and sample count. |
| `01:D14D` | `EF D1 04` | encoded | `04:D1EF` | `01:D14C` | Handle threshold. |
| `03:C97E` | `B1 CD` | `03` | `03:CDB1` | `03:C97D` | Part 0 request. |
| `08:A077` | `7C A0` | `08` | `08:A07C` | `08:A076` | Part 4 request. |
| `08:9D74` | `AC A0` | `08` | `08:A0AC` | `08:9D73` | Part 2 request. |
| `03:C89F` | `5A C9` | `03` | `03:C95A` | `03:C898` | Boss substate 4. |
| `03:C96B` | `75 C9` | `03` | `03:C975` | `03:C95C` | Boss step 0. |
| `80:F9DA` | `E6 9C 08` | encoded | `08:9CE6` | `80:F9D9` | Owner entry. |
| `08:9CEB` | `F7 9C` | `08` | `08:9CF7` | `08:9CE8` | Owner setup. |
| `08:9CFE` | `47 9D` | `08` | `08:9D47` | `08:9CF9` | Variant 2. |
| `08:9E80` | `2F A0` | `08` | `08:A02F` | `08:9E7F` | Check part 4 eligibility. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F636

Shared bridge for both IDs.

```asm
; Source    M   X   Instruction       Interpretation
80:F636   8   8   JSL $01CFB7       ; Enter with byte A and indexes.
80:F63A   8   8   RTS               ; Return to the pool pass.
```

### 01:CFB7

Part dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:CFB7   8   8   LDX $0B           ; Load the raw offset.
01:CFB9   8   8   JMP ($CFBC,X)     ; Three known words and no range check.
```

### 80:DB07

Full effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DB07   8   8   REP #$20
80:DB09  16   8   LDA #$1818        ; Start at $1818.
80:DB0C  16   8   TCD               ; Select the next direct page.
80:DB0D  16   8   SEP #$30
80:DB0F   8   8   LDA $00
80:DB11   8   8   BEQ $80:DB1E      ; Skip inactive slots.
80:DB13   8   8   LDA #$80
80:DB15   8   8   TRB $0E           ; Clear the previous submission bit.
80:DB17   8   8   LDA $0A
80:DB19   8   8   ASL A             ; Double the ID.
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; Both aliases call $F636.
80:DB1E   8   8   REP #$21
80:DB20  16   8   TDC
80:DB21  16   8   ADC #$0020        ; Advance by $20 bytes.
80:DB24  16   8   CMP #$1D18
80:DB27  16   8   BCC $80:DB0C      ; Stop before $1D18.
80:DB29  16   8   SEP #$30
80:DB2B   8   8   RTS
```

### 80:DB2C

Selective effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DB2C   8   8   REP #$20
80:DB2E  16   8   LDA #$1818
80:DB31  16   8   TCD               ; Same 40 slots.
80:DB32  16   8   SEP #$30
80:DB34   8   8   LDA $00
80:DB36   8   8   BEQ $80:DB4F      ; Skip zero.
80:DB38   8   8   BPL $80:DB47      ; Positive activity goes to conditional submission only.
80:DB3A   8   8   LDA #$80
80:DB3C   8   8   TRB $0E           ; Clear bit 7.
80:DB3E   8   8   LDA $0A
80:DB40   8   8   ASL A
80:DB41   8   8   TAX
80:DB42   8   8   JSR ($F527,X)     ; Dispatch negative activity.
80:DB45   8   8   BRA $80:DB4F      ; Advance.
```

### 80:DB47

Selective pass continuation.

```asm
; Source    M   X   Instruction       Interpretation
80:DB47   8   8   LDA $0E
80:DB49   8   8   BPL $80:DB4F      ; Skip unless bit 7 is set.
80:DB4B   8   8   JSL $02D636       ; Resubmit.
80:DB4F   8   8   REP #$21
80:DB51  16   8   TDC
80:DB52  16   8   ADC #$0020
80:DB55  16   8   CMP #$1D18
80:DB58  16   8   BCC $80:DB31      ; Continue while below the end.
80:DB5A  16   8   SEP #$30
80:DB5C   8   8   RTS
```

### 01:CFC2

Part 0 follows two low parent bits.

```asm
; Source    M   X   Instruction       Interpretation
01:CFC2   8   8   LDA $1F54
01:CFC5   8   8   CMP #$04
01:CFC7   8   8   BEQ $01:CFF0      ; Global phase 4 retires the slot.
01:CFC9   8   8   REP #$10
01:CFCB   8  16   LDX $1A           ; Use parent base with X16.
01:CFCD   8  16   LDA $003D,X
01:CFD0   8  16   SEP #$10
01:CFD2   8   8   AND #$03          ; Mask to two bits.
01:CFD4   8   8   BEQ $01:CFED      ; Zero clears cache and returns.
01:CFD6   8   8   CMP $1C
01:CFD8   8   8   BEQ $01:CFE2      ; Unchanged nonzero skips the restart.
01:CFDA   8   8   STA $1C           ; Cache a new phase.
01:CFDC   8   8   LDA #$02
01:CFDE   8   8   JSL $04B967       ; Select script 2.
01:CFE2   8   8   JSR $CFF4         ; Synchronize.
01:CFE5   8   8   JSL $02D636       ; Submit.
01:CFE9   8   8   JML $04B94A       ; Advance animation.
```

### 01:CFED

Hidden part 0.

```asm
; Source    M   X   Instruction       Interpretation
01:CFED   8   8   STA $1C           ; Clear cached phase.
01:CFEF   8   8   RTL
```

### 01:CFF0

Part 0 retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:CFF0   8   8   JML $02D928       ; Clear slot via shared service.
```

### 01:CFF4

Part 0 orientation and X displacement.

```asm
; Source    M   X   Instruction       Interpretation
01:CFF4   8   8   REP #$10
01:CFF6   8  16   LDX $1A           ; Read parent base.
01:CFF8   8  16   LDA $0011,X
01:CFFB   8  16   INC A
01:CFFC   8  16   INC A
01:CFFD   8  16   STA $11           ; Store parent flags plus two with byte wrap.
01:CFFF   8  16   BIT #$40          ; Test bit 6 of the result.
01:D001   8  16   REP #$20
01:D003  16  16   BEQ $01:D010      ; Clear selects the alternate word.
01:D005  16  16   LDA $D9FA         ; Read X displacement.
01:D008  16  16   CLC
01:D009  16  16   ADC $0005,X
01:D00C  16  16   STA $05           ; Set integer X.
01:D00E  16  16   BRA $01:D019      ; Join Y calculation.
```

### 01:D025

Part 2 widens A and indexes.

```asm
; Source    M   X   Instruction       Interpretation
01:D025   8   8   REP #$30
01:D027  16  16   LDX $1A           ; Load parent base.
01:D029  16  16   LDA $0011,X
01:D02C  16  16   BIT #$0040        ; Test parent bit 6.
01:D02F  16  16   BEQ $01:D036      ; Clear selects the opposite displacement.
01:D031  16  16   LDA #$0006
01:D034  16  16   BRA $01:D039      ; Use positive six.
```

### 01:D010

Alternate X and shared Y adjustment.

```asm
; Source    M   X   Instruction       Interpretation
01:D010  16  16   LDA $D9FC         ; Use $06:D9FC.
01:D013  16  16   CLC
01:D014  16  16   ADC $0005,X
01:D017  16  16   STA $05           ; Store integer X.
01:D019  16  16   LDA $D9FE         ; Read signed Y offset.
01:D01C  16  16   CLC
01:D01D  16  16   ADC $0008,X
01:D020  16  16   STA $08           ; Store parent Y minus four.
01:D022  16  16   SEP #$30          ; Restore byte widths.
01:D024   8   8   RTS
```

### 01:D036

Part 2 position, orientation and state.

```asm
; Source    M   X   Instruction       Interpretation
01:D036  16  16   LDA #$FFFA        ; Negative six.
01:D039  16  16   CLC
01:D03A  16  16   ADC $001A,X       ; Add to parent +$1A, distinct from +$05.
01:D03D  16  16   STA $05           ; Store X.
01:D03F  16  16   LDA $0008,X
01:D042  16  16   STA $08           ; Copy Y.
01:D044  16  16   SEP #$20
01:D046   8  16   LDA $0011,X
01:D049   8  16   EOR #$40
01:D04B   8  16   STA $11           ; Flip parent bit 6.
01:D04D   8  16   LDA $0002,X
01:D050   8  16   STA $02           ; Mirror parent state.
01:D052   8  16   SEP #$10
01:D054   8   8   LDA $02
01:D056   8   8   CMP #$02
01:D058   8   8   BNE $01:D06C      ; Only 2 can submit.
01:D05A   8   8   LDA $03
01:D05C   8   8   BNE $01:D068      ; Skip repeat initialization.
01:D05E   8   8   LDA #$01
01:D060   8   8   STA $03           ; Set the latch.
01:D062   8   8   LDA #$0D
01:D064   8   8   JSL $04B967       ; Select script $0D once.
01:D068   8   8   JML $02D636       ; Tail-submit without a local animation step.
```

### 01:D077

Part 4 state machine.

```asm
; Source    M   X   Instruction       Interpretation
01:D077   8   8   LDX $02           ; Read local state.
01:D079   8   8   JMP ($D07C,X)     ; Index three words by byte.
```

### 01:D082

Part 4 startup.

```asm
; Source    M   X   Instruction       Interpretation
01:D082   8   8   JSL $04D1CA       ; Run shared setup.
01:D086   8   8   LDA #$00
01:D088   8   8   STA $7FCD91       ; Zero two long-addressed bytes.
01:D08C   8   8   STA $7FCD92
01:D090   8   8   LDA #$02
01:D092   8   8   STA $02           ; Enter state 2.
01:D094   8   8   LDA #$04
01:D096   8   8   JSL $04B967       ; Select script 4.
01:D09A   8   8   BRA $01:D0C6      ; Follow the player.
```

### 01:D09C

Wait for script status.

```asm
; Source    M   X   Instruction       Interpretation
01:D09C   8   8   LDA $0F
01:D09E   8   8   BPL $01:D0B4      ; Nonnegative keeps waiting.
01:D0A0   8   8   LDA #$04
01:D0A2   8   8   STA $02           ; Enter state 4.
01:D0A4   8   8   LDA #$1E
01:D0A6   8   8   STA $7FCD91       ; Write $1E.
01:D0AA   8   8   LDA #$00
01:D0AC   8   8   STA $7FCD92       ; Clear companion byte.
01:D0B0   8   8   STZ $1C           ; Clear local counters.
01:D0B2   8   8   STZ $1D
01:D0B4   8   8   BRA $01:D0C6      ; Continue this frame.
```

### 01:D114

Part 4 check on player byte.

```asm
; Source    M   X   Instruction       Interpretation
01:D114   8   8   LDA $09FF
01:D117   8   8   BMI $01:D11B      ; Bit 7 routes to clear.
01:D119   8   8   BNE $01:D122      ; Only values 1 to $7F skip it.
01:D11B   8   8   LDA #$00
01:D11D   8   8   STA $7FCD90       ; Clear control flag.
01:D121   8   8   RTS
```

### 03:CDB1

Construct part 0.

```asm
; Source    M   X   Instruction       Interpretation
03:CDB1   8   8   REP #$10
03:CDB3   8  16   JSL $02D859       ; Allocate a $20-byte effect slot.
03:CDB7   8  16   BNE $03:CDDD      ; Nonzero skips construction.
03:CDB9   8  16   INC $0000,X
03:CDBC   8  16   LDA #$1C
03:CDBE   8  16   STA $000A,X       ; Set ID $1C.
03:CDC1   8  16   LDA $16
03:CDC3   8  16   INC A
03:CDC4   8  16   STA $0016,X       ; Selector is parent +$16 plus one.
03:CDC7   8  16   LDA $18
03:CDC9   8  16   STA $0018,X
03:CDCC   8  16   LDA #$04
03:CDCE   8  16   STA $0012,X       ; Set submission selector 4.
03:CDD1   8  16   STZ $000B,X       ; Part 0.
03:CDD4   8  16   REP #$20
03:CDD6  16  16   STZ $001C,X       ; Clear the cache word.
03:CDD9  16  16   TDC
03:CDDA  16  16   STA $001A,X       ; Store parent base.
03:CDDD  16  16   SEP #$30          ; Restore bytes on success or failure.
03:CDDF   8   8   RTS
```

### 08:A07C

Construct part 4.

```asm
; Source    M   X   Instruction       Interpretation
08:A07C   8   8   REP #$10
08:A07E   8  16   JSL $02D859       ; Request an effect slot.
08:A082   8  16   BNE $08:A0A9      ; Nonzero skips construction.
08:A084   8  16   INC $0000,X
08:A087   8  16   LDA #$1C
08:A089   8  16   STA $000A,X       ; Set ID $1C.
08:A08C   8  16   LDA $16
08:A08E   8  16   STA $0016,X
08:A091   8  16   LDA #$02
08:A093   8  16   STA $0012,X       ; Use selector 2.
08:A096   8  16   LDA $11
08:A098   8  16   STA $0011,X       ; Copy flags.
08:A09B   8  16   STZ $0018,X
08:A09E   8  16   LDA #$04
08:A0A0   8  16   STA $000B,X       ; Part 4.
08:A0A3   8  16   REP #$20
08:A0A5  16  16   TDC
08:A0A6  16  16   STA $001A,X       ; Store parent link.
08:A0A9  16  16   SEP #$30          ; Restore bytes on either path.
08:A0AB   8   8   RTS
```

### 08:A0AC

Construct part 2.

```asm
; Source    M   X   Instruction       Interpretation
08:A0AC   8   8   REP #$10
08:A0AE   8  16   JSL $02D859       ; Request an effect slot.
08:A0B2   8  16   BNE $08:A0D4      ; Nonzero skips construction.
08:A0B4   8  16   INC $0000,X
08:A0B7   8  16   LDA #$1C
08:A0B9   8  16   STA $000A,X       ; Set ID $1C.
08:A0BC   8  16   LDA $16
08:A0BE   8  16   STA $0016,X
08:A0C1   8  16   LDA $12
08:A0C3   8  16   STA $0012,X       ; Inherit submission selector.
08:A0C6   8  16   STZ $0018,X
08:A0C9   8  16   LDA #$02
08:A0CB   8  16   STA $000B,X       ; Part 2.
08:A0CE   8  16   REP #$20
08:A0D0  16  16   TDC
08:A0D1  16  16   STA $001A,X       ; Store parent link.
08:A0D4  16  16   SEP #$30          ; Restore bytes on either path.
08:A0D6   8   8   RTS
```

### 01:D06C

Part 2 state outside 2.

```asm
; Source    M   X   Instruction       Interpretation
01:D06C   8   8   LDA $02
01:D06E   8   8   CMP #$04
01:D070   8   8   BPL $01:D073      ; BPL tests bit 7 of (state - 4) modulo 256.
01:D072   8   8   RTL               ; Otherwise return without submitting.
```

### 01:D073

Part 2 retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:D073   8   8   JML $02D928       ; Release the effect slot.
```

### 01:D0B6

Part 4 final state and shared follow.

```asm
; Source    M   X   Instruction       Interpretation
01:D0B6   8   8   LDA $09DA
01:D0B9   8   8   CMP #$1E
01:D0BB   8   8   BNE $01:D0DC      ; Exit unless player state is $1E.
01:D0BD   8   8   JSR $D114         ; Sample conditions before checking flag.
01:D0C0   8   8   LDA $7FCD90
01:D0C4   8   8   BEQ $01:D0DC      ; Zero exits.
01:D0C6   8   8   REP #$20          ; Startup and wait join here without that check.
01:D0C8  16   8   LDA $09DD
01:D0CB  16   8   STA $05           ; Copy player X.
01:D0CD  16   8   LDA $09E0
01:D0D0  16   8   STA $08           ; Copy player Y.
01:D0D2  16   8   SEP #$20
01:D0D4   8   8   JSL $02D636       ; Submit.
01:D0D8   8   8   JML $04B94A       ; Advance animation.
```

### 01:D122

Sample a 30-update window.

```asm
; Source    M   X   Instruction       Interpretation
01:D122   8   8   LDA $00AC
01:D125   8   8   ORA $00AD         ; Combine two bytes.
01:D128   8   8   BEQ $01:D133      ; Zero skips only the hit count.
01:D12A   8   8   LDA $7FCD92
01:D12E   8   8   INC A
01:D12F   8   8   STA $7FCD92       ; Count at most once per update.
01:D133   8   8   LDA $7FCD91
01:D137   8   8   DEC A
01:D138   8   8   STA $7FCD91       ; Decrement remaining ticks.
01:D13C   8   8   BNE $01:D15C      ; Stop until expiry.
01:D13E   8   8   LDA $7FCD92
01:D142   8   8   CMP #$08
01:D144   8   8   BMI $01:D150      ; Fewer than eight hits in an ordinary window only resets it.
01:D146   8   8   LDA #$00
01:D148   8   8   STA $7FCD90       ; Otherwise clear flag.
01:D14C   8   8   JSL $04D1EF       ; Run shared exit service.
01:D150   8   8   LDA #$1E
01:D152   8   8   STA $7FCD91       ; Reload 30.
01:D156   8   8   LDA #$00
01:D158   8   8   STA $7FCD92       ; Reset count even after success.
01:D15C   8   8   RTS
```

### 01:D0DC

Part 4 exit.

```asm
; Source    M   X   Instruction       Interpretation
01:D0DC   8   8   LDA #$00
01:D0DE   8   8   STA $7FCD90       ; Clear continuation flag.
01:D0E2   8   8   LDA #$02
01:D0E4   8   8   STA $0000         ; Pass selector 2.
01:D0E7   8   8   LDA #$2B
01:D0E9   8   8   STA $0001         ; Write argument $2B.
01:D0EC   8   8   LDA #$0F
01:D0EE   8   8   JSL $02D9C0       ; Try effect $2B subcode $0F.
01:D0F2   8   8   LDA #$10
01:D0F4   8   8   JSL $02D9C0       ; Try $10.
01:D0F8   8   8   LDA #$11
01:D0FA   8   8   JSL $02D9C0       ; Try $11.
01:D0FE   8   8   LDA #$12
01:D100   8   8   JSL $02D9C0       ; Try $12.
01:D104   8   8   LDA #$0E
01:D106   8   8   JSL $02D9C0       ; Try $0E. All five ignore failure.
01:D10A   8   8   LDA #$2C
01:D10C   8   8   JSL $01802B       ; Request cue.
01:D110   8   8   JML $02D928       ; Release slot.
```

### 03:C975

Part 0 caller.

```asm
; Source    M   X   Instruction       Interpretation
03:C975   8   8   LDA #$02
03:C977   8   8   TSB $3D           ; Set parent bit 1.
03:C979   8   8   LDA #$02
03:C97B   8   8   STA $03           ; Advance parent step.
03:C97D   8   8   JMP $CDB1         ; Tail-call constructor.
```

### 08:A02F

Part 4 eligibility.

```asm
; Source    M   X   Instruction       Interpretation
08:A02F   8   8   LDA $0A43
08:A032   8   8   BNE $08:A079      ; Skip when $0A43 is set.
08:A034   8   8   LDA $7FCD90
08:A038   8   8   BNE $08:A079      ; Suppress a second request while flag set.
08:A03A   8   8   LDY #$1A
08:A03C   8   8   JSL $02DAB8
08:A040   8   8   BCS $08:A079      ; Require player Y minus parent Y in [-26,26).
08:A042   8   8   REP #$20
08:A044  16   8   LDA $11
08:A046  16   8   BIT #$0040
08:A049  16   8   BEQ $08:A057      ; Clear bit 6 chooses upper-bound adjustment.
08:A04B  16   8   LDA $0004
08:A04E  16   8   CLC
08:A04F  16   8   ADC #$0004
08:A052  16   8   STA $0004         ; Move lower bound inward by four.
08:A055  16   8   BRA $08:A061      ; Test player X.
```

### 08:A057

Part 4 horizontal check.

```asm
; Source    M   X   Instruction       Interpretation
08:A057  16   8   LDA $0006
08:A05A  16   8   SEC
08:A05B  16   8   SBC #$0004
08:A05E  16   8   STA $0006         ; Move upper bound inward by four.
08:A061  16   8   LDA $09DD
08:A064  16   8   CMP $0004
08:A067  16   8   BMI $08:A079      ; Reject below lower.
08:A069  16   8   CMP $0006
08:A06C  16   8   BPL $08:A079      ; Reject at or beyond upper.
08:A06E  16   8   SEP #$20
08:A070   8   8   LDA #$01
08:A072   8   8   STA $7FCD90       ; Set flag before allocation.
08:A076   8   8   JSR $A07C         ; Request part 4.
08:A079   8   8   SEP #$20          ; Restore byte A. Range rejection enters with M16, other paths M8.
08:A07B   8   8   RTS
```

### 08:9D73

Part 2 caller.

```asm
; Source    M   X   Instruction       Interpretation
08:9D73   8   8   JSR $A0AC         ; Request part 2.
08:9D76   8   8   LDA #$0C
08:9D78   8   8   JML $04B967       ; Continue parent setup.
```

### 03:C896

Boss initialization substate.

```asm
; Source    M   X   Instruction       Interpretation
03:C896   8   8   LDX $02
03:C898   8   8   JMP ($C89B,X)     ; Offset 4 selects the caller.
```

### 03:C95A

Boss step.

```asm
; Source    M   X   Instruction       Interpretation
03:C95A   8   8   LDX $03
03:C95C   8   8   JSR ($C96B,X)     ; Step zero marks the parent and creates part 0.
03:C95F   8   8   JSL $02D636
03:C963   8   8   JSL $04B94A
03:C967   8   8   JML $04BCA2
```

### 80:F9D9

Other owner bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F9D9   8   8   JSL $089CE6       ; Dispatch owner of parts 2 and 4.
80:F9DD   8   8   RTS
```

### 08:9CE6

Owner state.

```asm
; Source    M   X   Instruction       Interpretation
08:9CE6   8   8   LDX $01
08:9CE8   8   8   JMP ($9CEB,X)     ; State zero enters setup.
```

### 08:9CF7

Owner variant.

```asm
; Source    M   X   Instruction       Interpretation
08:9CF7   8   8   LDX $36
08:9CF9   8   8   JMP ($9CFC,X)     ; Offset 2 selects part 2 setup.
```

### 08:9D47

Prepare parent anchor.

```asm
; Source    M   X   Instruction       Interpretation
08:9D47   8   8   JSR $9F6B
08:9D4A   8   8   REP #$20
08:9D4C  16   8   LDA #$EE73
08:9D4F  16   8   STA $20
08:9D51  16   8   LDA $05
08:9D53  16   8   STA $1A           ; Save X at +$1A.
08:9D55  16   8   SEP #$20
08:9D57   8   8   LDA #$40
08:9D59   8   8   TSB $00
08:9D5B   8   8   LDA #$02
08:9D5D   8   8   STA $28
08:9D5F   8   8   LDA $11
08:9D61   8   8   STA $10
08:9D63   8   8   LDA #$04
08:9D65   8   8   STA $12
08:9D67   8   8   LDA #$02
08:9D69   8   8   STA $26
08:9D6B   8   8   LDA #$09
08:9D6D   8   8   STA $27
08:9D6F   8   8   LDA #$02
08:9D71   8   8   STA $01           ; Activate parent.
```

### 08:9E7F

Part 4 call site.

```asm
; Source    M   X   Instruction       Interpretation
08:9E7F   8   8   JSR $A02F         ; Test before submitting the parent.
08:9E82   8   8   LDA #$20
08:9E84   8   8   STA $27
08:9E86   8   8   JSL $04CB74
08:9E8A   8   8   JSL $02D636
08:9E8E   8   8   JML $04B94A
```

## Sources

- `docs/levels/x3-event-review.md`
- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/Research/mmx3-neon-tiger.json`
- `docs/bosses/X3.md`

## Open questions

- Register and slot effects are static. Timing in a live scene, caller completeness and behavior with a stale parent pointer require runtime checks.
- The $1B slot resolves to the same code. No live $1B constructor was established in this pool. The input mapping of $00AC/$00AD and recovery after a failed part 4 request remain open.
