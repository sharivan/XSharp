# X1 — Stage $01 horizontal region controller and linked actor

Family zero ID $0C has one placement in X1, stage $01 index 38 (decimal), parameter zero at ($1330,$01D0). Its $1628-pool controller requests a separate $0E68-pool ID $28 and stores the returned address. Player X below $1400, from $1400 through $170F, or at least $1710 selects offsets 2, 4 or 6 on a region change. The middle transition controls publication of two shared words and the linked address. Each outer region starts a separate 18-call delay. A region change preempts the current action before dispatch. The controller pass precedes the enemy pass, each gated separately.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Controller direct page | +$00 | 1 | Ordinary pass accepts any nonzero active byte. Restricted pass dispatches only negative values. | `80:D2FC`, `80:D31E`, `80:D322` |
| Controller direct page | +$01 | 1 | Phase offset 0 for allocation, 2 for active polling and 4 for release. | `82:EBC1`, `82:EBCE`, `82:839A` |
| Controller direct page | +$02 | 1 | Action offset 0 for idle, 2 for low X, 4 for middle X, 6 for high X. Written only on region changes or completion in this path. | `82:EBF7`, `82:ED42`, `82:EC87`, `82:ECF1`, `82:ED18` |
| Controller direct page | +$03 | 1 | Middle transition uses six even offsets. Outer transitions treat any nonzero byte as a countdown latch. | `82:EC05`, `82:EC18`, `82:ECCD`, `82:ECD1`, `82:ECF4`, `82:ECF8`, `82:ED44` |
| Controller direct page | +$0A | 1 | Family zero ID $0C. The $0E68 pool uses a separate bank $80 table. | `80:D354` |
| Controller direct page | +$0F | 1 | Current region 2, 4 or 6. Starts at 2. | `82:EBDA`, `82:ED21`, `82:ED38`, `82:ED3C` |
| Controller direct page | +$10 | 1 | Previous region retained for the equality test. | `82:EBDC`, `82:ED23`, `82:ED3E` |
| Controller direct page | +$12 | 1 | Outer transition timer loaded with 18. First decrement is on the next unchanged-region call. | `82:ECDA`, `82:ECEA`, `82:ED01`, `82:ED11` |
| Controller direct page | +$1A | 2 | Linked record address returned in X, zero on allocation failure. Later helpers reload it as a word. | `82:EBD2`, `82:EBEF`, `82:ED74` |
| Controller direct page | +$1C | 2 | Word explicitly cleared at initialization. Later use here is unconfirmed. | `82:EBD4` |
| Shared low WRAM | $0BAD | 2 | Player integer X. Unsigned thresholds $1400 and $1710 select the next region. | `82:ED27`, `82:ED2A`, `82:ED31` |
| Shared low WRAM | $1F16 | 1 | Ordinary or restricted object scan selector, rechecked after each slot. | `80:D303`, `80:D331` |
| Shared low WRAM | $1E88 | 1 | Control byte incremented in the middle transition and set to 1 on other steps. | `82:EC38`, `82:EC81`, `82:ECDE`, `82:ED05` |
| Shared low WRAM | $1E89 | 1 | Outer transition sets this byte to $0E. | `82:ECD5`, `82:ECFC` |
| Shared low WRAM | $1E8D | 2 | Seed $0A08. The middle transition adds $0100 then $FF00 on consecutive successful polls. | `82:EC26`, `82:EC56`, `82:EC71` |
| Shared low WRAM | $1E90 | 2 | Middle setup writes $0098. | `82:EC2C` |
| Shared low WRAM | $1E9A | 1 | Cleared on the first middle request and both outer transitions. | `82:EC3B`, `82:ECE1`, `82:ED08` |
| Shared low WRAM | $00C0 | 1 | Middle transition clears then sets bit 1. The outer actions replace this byte with $17 at expiry. | `82:ED5D`, `82:ED54`, `82:ED49` |
| Shared low WRAM | $00C1 | 1 | Middle transition clears then sets bit 1. The outer actions replace this byte with $13 at expiry. | `82:ED60`, `82:ED57`, `82:ED4E` |
| Shared low WRAM | $1F27 | 1 | Both requests store 6. Steps 4 and 6 wait for a zero read before progressing. | `80:E047`, `82:EC45`, `82:EC60`, `80:E01A` |
| Linked enemy direct page | +$0A | 1 | ID $28 in the $0E68 pool. The parent clears adjacent subtype +$0B. | `82:EBE9`, `82:EBEC`, `80:D556` |
| Linked enemy direct page | +$10 | 1 | Starts at zero. The parent sets this byte with a pointer check but clears it with an unconditional indexed write. | `82:D52A`, `82:ED6C`, `82:ED76`, `82:D7B7`, `82:D7B9` |
| Shared low WRAM | $1EAA | 4 | Two adjacent words copied from $1E8D and $1E90 when child +$10 permits publication. | `82:D7BD`, `82:D7C0`, `82:D7C3`, `82:D7C6` |
| Shared low WRAM | $1F2E | 2 | Receives the address of the publishing child record. | `82:D7C9`, `82:D7CA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F34E` | `98 F3` | `80` | `80:F398` | `80:D358` | Family zero slot $F336 plus twice $0C. |
| `80:F399` | `C1 EB 82` | encoded | `82:EBC1` | `80:F398` | Long call to the assigned controller. |
| `82:EBDF` | `21 83 82` | encoded | `82:8321` | `82:EBDE` | Allocate an actor from a separate pool. |
| `82:EBF5` | `1F ED` | `82` | `82:ED1F` | `82:EBF4` | Refresh region. |
| `82:ED1C` | `98 83 82` | encoded | `82:8398` | `82:ED1B` | Tail-call slot release. |
| `82:EBC6` | `CC EB` | `82` | `82:EBCC` | `82:EBC3` | Offset $00 selects Initialize controller state. |
| `82:EBC8` | `F4 EB` | `82` | `82:EBF4` | `82:EBC3` | Offset $02 selects Poll the player before running the selected action. |
| `82:EBCA` | `1B ED` | `82` | `82:ED1B` | `82:EBC3` | Offset $04 selects Release the controller. |
| `82:EBFD` | `F3 EC` | `82` | `82:ECF3` | `82:EBF9` | Offset $00 selects Stay idle. |
| `82:EBFF` | `CD EC` | `82` | `82:ECCD` | `82:EBF9` | Offset $02 selects Start the low region action. |
| `82:EC01` | `05 EC` | `82` | `82:EC05` | `82:EBF9` | Offset $04 selects Dispatch the middle region action. |
| `82:EC03` | `F4 EC` | `82` | `82:ECF4` | `82:EBF9` | Offset $06 selects Start the high region action. |
| `82:EC0A` | `16 EC` | `82` | `82:EC16` | `82:EC07` | Offset $00 selects Enter the middle region. |
| `82:EC0C` | `34 EC` | `82` | `82:EC34` | `82:EC07` | Offset $02 selects Request the first transition. |
| `82:EC0E` | `45 EC` | `82` | `82:EC45` | `82:EC07` | Offset $04 selects Wait before raising the transition word. |
| `82:EC10` | `60 EC` | `82` | `82:EC60` | `82:EC07` | Offset $06 selects Wait before reversing the adjustment. |
| `82:EC12` | `77 EC` | `82` | `82:EC77` | `82:EC07` | Offset $08 selects Finish the middle transition. |
| `82:EC14` | `87 EC` | `82` | `82:EC87` | `82:EC07` | Offset $0A selects Return the middle action to idle. |
| `82:EC1B` | `5B ED` | `82` | `82:ED5B` | `82:EC1A` | Disable shared bits during the middle transition. |
| `82:EC1E` | `1E E0 80` | encoded | `80:E01E` | `82:EC1D` | First service. |
| `82:EC3F` | `2E E0 80` | encoded | `80:E02E` | `82:EC3E` | Transition request. |
| `82:EC5C` | `2E E0 80` | encoded | `80:E02E` | `82:EC5B` | Repeat with changed $1E8D. |
| `82:EC85` | `64 ED` | `82` | `82:ED64` | `82:EC84` | Reapply linked-record setup. |
| `82:EC8A` | `52 ED` | `82` | `82:ED52` | `82:EC89` | Restore mask bits after middle transition. |
| `82:ECEF` | `47 ED` | `82` | `82:ED47` | `82:ECEE` | Finish low transition. |
| `82:ED16` | `47 ED` | `82` | `82:ED47` | `82:ED15` | Finish high transition. |
| `82:ECE8` | `72 ED` | `82` | `82:ED72` | `82:ECE7` | Clear child control during the low transition. |
| `82:ED0F` | `72 ED` | `82` | `82:ED72` | `82:ED0E` | Clear child control during the high transition. |
| `80:E02F` | `32 E0` | `80` | `80:E032` | `80:E02E` | Same-bank request helper. |
| `80:D260` | `16 D3` | `80` | `80:D316` | `80:D25F` | Restricted family zero entry. |
| `80:D265` | `F4 D2` | `80` | `80:D2F4` | `80:D264` | Ordinary family zero entry. |
| `80:F943` | `8F FA` | `80` | `80:FA8F` | `80:D55A` | Enemy $28 word at $80:F8F3 plus $50. |
| `80:FA90` | `19 D5 82` | encoded | `82:D519` | `80:FA8F` | Linked enemy long call. |
| `82:D51E` | `26 D5` | `82` | `82:D526` | `82:D51B` | Enemy phase zero initializer. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Ordinary enemy scan after controller scan. |
| `82:D5C0` | `B7 D7` | `82` | `82:D7B7` | `82:D5BF` | Child phase 2 publication check. |
| `82:D634` | `B7 D7` | `82` | `82:D7B7` | `82:D633` | Child phase 4 publication check. |
| `82:D782` | `B7 D7` | `82` | `82:D7B7` | `82:D781` | Child phase 6 publication check. |
| `82:D520` | `76 D5` | `82` | `82:D576` | `82:D51B` | Child phase 2 leads to the call at $82:D5BF. |
| `82:D522` | `F8 D5` | `82` | `82:D5F8` | `82:D51B` | Child phase 4 leads to the call at $82:D633. |
| `82:D524` | `81 D7` | `82` | `82:D781` | `82:D51B` | Child phase 6 publication. |
| `80:DFF5` | `F9 DF` | `80` | `80:DFF9` | `80:DFF2` | Offset $00 selects Offset the shared position. |
| `80:DFF7` | `08 E0` | `80` | `80:E008` | `80:DFF2` | Offset $02 selects Return toward the saved word and release the wait. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D2F4

Walk the ordinary $1628 pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D2F4   8   8   REP #$20
80:D2F6  16   8   LDA #$1628        ; First direct page is $1628.
80:D2F9  16   8   TCD
80:D2FA  16   8   SEP #$30          ; Narrow both registers.
80:D2FC   8   8   LDA $00
80:D2FE   8   8   BEQ $80:D303      ; Skip empty slots.
80:D300   8   8   JSR $D344         ; Call through the coordinate snapshot path.
80:D303   8   8   LDA $1F16
80:D306   8   8   BNE $80:D331      ; Switch to the restricted advance when $1F16 changes.
80:D308   8   8   REP #$21
80:D30A  16   8   TDC
80:D30B  16   8   ADC #$0030        ; Advance $30 bytes.
80:D30E  16   8   CMP #$1928        ; Stop at $1928 after sixteen possible records.
80:D311  16   8   BCC $80:D2F9
80:D313  16   8   SEP #$30
80:D315   8   8   RTS
```

### 80:D316

Check the restricted path.

```asm
; Source    M   X   Instruction       Interpretation
80:D316   8   8   REP #$20
80:D318  16   8   LDA #$1628        ; Use the same first record.
80:D31B  16   8   TCD
80:D31C  16   8   SEP #$30
80:D31E   8   8   LDA $00
80:D320   8   8   BEQ $80:D331      ; Skip when inactive.
80:D322   8   8   BPL $80:D329      ; Nonnegative active records bypass the controller.
80:D324   8   8   JSR $D34E         ; Negative records call dispatch after the snapshot code.
80:D327   8   8   BRA $80:D331      ; Join the advance step.
```

### 80:D329

Submit or advance under restriction.

```asm
; Source    M   X   Instruction       Interpretation
80:D329   8   8   LDA $0E
80:D32B   8   8   BPL $80:D331      ; Skip presentation unless bit 7 of +$0E is set.
80:D32D   8   8   JSL $8280B4       ; Invoke the presentation helper.
80:D331   8   8   LDA $1F16
80:D334   8   8   BEQ $80:D303      ; Rejoin the ordinary advance when $1F16 clears.
80:D336   8   8   REP #$21
80:D338  16   8   TDC
80:D339  16   8   ADC #$0030        ; Advance the same stride.
80:D33C  16   8   CMP #$1928
80:D33F  16   8   BCC $80:D31B      ; Loop only below $1928.
80:D341  16   8   SEP #$30
80:D343   8   8   RTS
```

### 80:D344

Select the family zero record handler.

```asm
; Source    M   X   Instruction       Interpretation
80:D344   8   8   REP #$20
80:D346  16   8   LDA $05
80:D348  16   8   STA $22           ; Snapshot X.
80:D34A  16   8   LDA $08
80:D34C  16   8   STA $24           ; Snapshot Y.
80:D34E  16   8   SEP #$20          ; Restricted dispatch enters here.
80:D350   8   8   LDA #$80
80:D352   8   8   TRB $0E           ; Clear +$0E bit 7.
80:D354   8   8   LDA $0A           ; Load ID byte.
80:D356   8   8   ASL A             ; Double $0C to $18.
80:D357   8   8   TAX
80:D358   8   8   JMP ($F336,X)     ; Index bank $80 table $F336.
```

### 80:F398

Enter object $0C.

```asm
; Source    M   X   Instruction       Interpretation
80:F398   8   8   JSL $82EBC1       ; Call $82:EBC1 with the current slot as direct page.
80:F39C   8   8   RTS               ; Return to the ordinary or restricted loop.
```

### 82:EBC1

Dispatch controller phase.

```asm
; Source    M   X   Instruction       Interpretation
82:EBC1   8   8   LDX $01           ; Use +$01 as an unscaled byte offset.
82:EBC3   8   8   JMP ($EBC6,X)     ; Jump through three words in bank $82.
```

### 82:EBCC

Initialize controller state.

```asm
; Source    M   X   Instruction       Interpretation
82:EBCC   8   8   LDA #$02
82:EBCE   8   8   STA $01           ; Enter phase 2.
82:EBD0   8   8   REP #$20
82:EBD2  16   8   STZ $1A           ; Clear the prospective link word.
82:EBD4  16   8   STZ $1C           ; Clear the second word.
82:EBD6  16   8   SEP #$20
82:EBD8   8   8   LDA #$02
82:EBDA   8   8   STA $0F           ; Seed current region 2.
82:EBDC   8   8   STA $10           ; Seed previous region 2.
82:EBDE   8   8   JSL $828321       ; Request a slot in the $0E68 pool. Return status uses Z and wide X.
```

### 82:EBE2

Configure the allocated record.

```asm
; Source    M   X   Instruction       Interpretation
82:EBE2   8  16   BNE $82:EBF1      ; Failure skips all child writes, leaving +$1A zero.
82:EBE4   8  16   INC $0000,X       ; Activate the new record.
82:EBE7   8  16   LDA #$28
82:EBE9   8  16   STA $000A,X       ; Set ID $28 in that pool.
82:EBEC   8  16   STZ $000B,X       ; Clear its subtype.
82:EBEF   8  16   STX $1A           ; Save the full 16-bit slot address.
82:EBF1   8  16   SEP #$10          ; Narrow X again on either path.
82:EBF3   8   8   RTL               ; Return without processing regions until the next call.
```

### 82:EBF4

Poll the player before running the selected action.

```asm
; Source    M   X   Instruction       Interpretation
82:EBF4   8   8   JSR $ED1F         ; Refresh region and process changes.
82:EBF7   8   8   LDX $02           ; Read action after the comparison.
82:EBF9   8   8   JSR ($EBFD,X)     ; Call one of four bank $82 words.
82:EBFC   8   8   RTL               ; Return through the bridge.
```

### 82:ED1B

Release the controller.

```asm
; Source    M   X   Instruction       Interpretation
82:ED1B   8   8   JML $828398       ; Tail-call the slot clear helper.
```

### 82:ED1F

Detect horizontal region changes.

```asm
; Source    M   X   Instruction       Interpretation
82:ED1F   8   8   REP #$20
82:ED21  16   8   LDX $0F           ; Load previous region with narrow X.
82:ED23  16   8   STX $10           ; Save it at +$10.
82:ED25  16   8   LDX #$02          ; Default to 2.
82:ED27  16   8   LDA $0BAD         ; Load player X as a word.
82:ED2A  16   8   CMP #$1400
82:ED2D  16   8   BCC $82:ED38      ; Below $1400 keep 2.
82:ED2F  16   8   INX               ; Add two for the middle region.
82:ED30  16   8   INX
82:ED31  16   8   CMP #$1710
82:ED34  16   8   BCC $82:ED38      ; Below $1710 keep 4.
82:ED36  16   8   INX               ; Otherwise add two again.
82:ED37  16   8   INX
82:ED38  16   8   STX $0F           ; Store current region.
82:ED3A  16   8   SEP #$20
82:ED3C   8   8   LDA $0F
82:ED3E   8   8   CMP $10
82:ED40   8   8   BEQ $82:ED46      ; If unchanged preserve action and step.
82:ED42   8   8   STA $02           ; On change select the new action immediately.
82:ED44   8   8   STZ $03           ; Restart the step at zero.
82:ED46   8   8   RTS
```

### 82:8321

Search the dependent actor pool.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30
82:8323  16  16   LDX #$0E68        ; Start at $0E68 with 16-bit X.
82:8326  16  16   LDA $0000,X
82:8329  16  16   BEQ $82:833B      ; A zero leading word selects the record.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Advance $40 bytes.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228        ; Stop at $1228.
82:8334  16  16   BCC $82:8326
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; Return nonzero and leave X wide.
82:833A   8  16   RTL
```

### 82:833B

Return a free record.

```asm
; Source    M   X   Instruction       Interpretation
82:833B   8   8   SEP #$22          ; Set M and Z while retaining 16-bit X.
82:833D   8   8   RTL               ; Return slot address in X.
```

### 82:8398

Reset the current record.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear active byte and phase as one word.
82:839C  16   8   STZ $02           ; Clear action and step.
82:839E  16   8   STZ $0E           ; Clear the word at +$0E.
82:83A0  16   8   SEP #$20          ; Restore narrow A.
82:83A2   8   8   RTL
```

### 82:ECCD

Start the low region action.

```asm
; Source    M   X   Instruction       Interpretation
82:ECCD   8   8   LDX $03
82:ECCF   8   8   BNE $82:ECEA      ; Nonzero step enters the countdown.
82:ECD1   8   8   INC $03           ; Latch initialization once.
82:ECD3   8   8   LDA #$0E
82:ECD5   8   8   STA $1E89         ; Set $1E89 to $0E.
82:ECD8   8   8   LDA #$12
82:ECDA   8   8   STA $12           ; Seed an 18-call countdown.
82:ECDC   8   8   LDA #$01
82:ECDE   8   8   STA $1E88         ; Set $1E88 to 1.
82:ECE1   8   8   STZ $1E9A         ; Clear $1E9A.
82:ECE4   8   8   JSR $ED5B         ; Call the common setup.
82:ECE7   8   8   JMP $ED72         ; Tail-call the second helper.
```

### 82:ECEA

Wait in the low region.

```asm
; Source    M   X   Instruction       Interpretation
82:ECEA   8   8   DEC $12           ; Decrement on calls after initialization.
82:ECEC   8   8   BNE $82:ECF3      ; Return if nonzero.
82:ECEE   8   8   JSR $ED47         ; On zero invoke completion.
82:ECF1   8   8   STZ $02           ; Select action zero.
```

### 82:ECF3

Stay idle.

```asm
; Source    M   X   Instruction       Interpretation
82:ECF3   8   8   RTS               ; Return without additional work.
```

### 82:ECF4

Start the high region action.

```asm
; Source    M   X   Instruction       Interpretation
82:ECF4   8   8   LDX $03
82:ECF6   8   8   BNE $82:ED11      ; Nonzero step enters the countdown.
82:ECF8   8   8   INC $03           ; Latch initialization.
82:ECFA   8   8   LDA #$0E
82:ECFC   8   8   STA $1E89         ; Set $1E89 to $0E.
82:ECFF   8   8   LDA #$12
82:ED01   8   8   STA $12           ; Seed 18.
82:ED03   8   8   LDA #$01
82:ED05   8   8   STA $1E88         ; Set $1E88 to 1.
82:ED08   8   8   STZ $1E9A         ; Clear $1E9A.
82:ED0B   8   8   JSR $ED5B         ; Call common setup.
82:ED0E   8   8   JMP $ED72         ; Tail-call the second helper.
```

### 82:ED11

Wait in the high region.

```asm
; Source    M   X   Instruction       Interpretation
82:ED11   8   8   DEC $12           ; Decrement on calls after initialization.
82:ED13   8   8   BNE $82:ED1A      ; Return if nonzero.
82:ED15   8   8   JSR $ED47         ; Invoke completion at zero.
82:ED18   8   8   STZ $02           ; Return to idle.
82:ED1A   8   8   RTS
```

### 82:EC05

Dispatch the middle region action.

```asm
; Source    M   X   Instruction       Interpretation
82:EC05   8   8   LDX $03           ; Use +$03 as a byte offset.
82:EC07   8   8   JMP ($EC0A,X)     ; Select one of six words in bank $82.
```

### 82:EC16

Enter the middle region.

```asm
; Source    M   X   Instruction       Interpretation
82:EC16   8   8   LDA #$02
82:EC18   8   8   STA $03           ; Set step 2.
82:EC1A   8   8   JSR $ED5B         ; Clear bit 1 of both shared masks.
82:EC1D   8   8   JSL $80E01E       ; Call $80:E01E.
82:EC21   8   8   REP #$20
82:EC23  16   8   LDA #$0A08
82:EC26  16   8   STA $1E8D         ; Seed the word at $1E8D with $0A08.
82:EC29  16   8   LDA #$0098
82:EC2C  16   8   STA $1E90         ; Seed $1E90 with $0098.
82:EC2F  16   8   SEP #$20
82:EC31   8   8   JMP $ED64         ; Tail-call the linked-record helper.
```

### 82:EC34

Request the first transition.

```asm
; Source    M   X   Instruction       Interpretation
82:EC34   8   8   LDA #$04
82:EC36   8   8   STA $03           ; Set step 4.
82:EC38   8   8   INC $1E88         ; Increment $1E88.
82:EC3B   8   8   STZ $1E9A         ; Clear $1E9A.
82:EC3E   8   8   JSL $80E02E       ; Call $80:E02E.
82:EC42   8   8   JMP $ED72         ; Tail-call the helper that clears child +$10.
```

### 82:EC45

Wait before raising the transition word.

```asm
; Source    M   X   Instruction       Interpretation
82:EC45   8   8   LDA $1F27
82:EC48   8   8   BNE $82:EC5F      ; Hold until $1F27 is zero.
82:EC4A   8   8   LDA #$06
82:EC4C   8   8   STA $03           ; Set step 6.
82:EC4E   8   8   REP #$21          ; Widen A and clear carry.
82:EC50  16   8   LDA $1E8D
82:EC53  16   8   ADC #$0100
82:EC56  16   8   STA $1E8D         ; Add $0100 to $1E8D, preserving its low byte.
82:EC59  16   8   SEP #$20
82:EC5B   8   8   JSL $80E02E       ; Repeat the service request.
82:EC5F   8   8   RTS
```

### 82:EC60

Wait before reversing the adjustment.

```asm
; Source    M   X   Instruction       Interpretation
82:EC60   8   8   LDA $1F27
82:EC63   8   8   BNE $82:EC76      ; Hold while $1F27 is nonzero.
82:EC65   8   8   LDA #$08
82:EC67   8   8   STA $03           ; Set step 8.
82:EC69   8   8   REP #$21          ; Clear carry for word addition.
82:EC6B  16   8   LDA $1E8D
82:EC6E  16   8   ADC #$FF00
82:EC71  16   8   STA $1E8D         ; Add $FF00, reversing the preceding high-byte adjustment modulo 65536.
82:EC74  16   8   SEP #$20
82:EC76   8   8   RTS
```

### 82:EC77

Finish the middle transition.

```asm
; Source    M   X   Instruction       Interpretation
82:EC77   8   8   LDA #$0A
82:EC79   8   8   STA $03           ; Advance to step $0A.
82:EC7B   8   8   JSL $80E01E       ; Repeat the first service.
82:EC7F   8   8   LDA #$01
82:EC81   8   8   STA $1E88         ; Set $1E88 to 1.
82:EC84   8   8   JMP $ED64         ; Reapply linked-record setup.
```

### 82:EC87

Return the middle action to idle.

```asm
; Source    M   X   Instruction       Interpretation
82:EC87   8   8   STZ $02           ; Reset action.
82:EC89   8   8   JMP $ED52         ; Tail-call the final mask helper.
```

### 82:ED47

Finish the outer transition.

```asm
; Source    M   X   Instruction       Interpretation
82:ED47   8   8   LDA #$17
82:ED49   8   8   STA $00C0         ; Replace $00C0 with $17.
82:ED4C   8   8   LDA #$13
82:ED4E   8   8   STA $00C1         ; Replace $00C1 with $13.
82:ED51   8   8   RTS
```

### 82:ED5B

Temporarily mask the transition.

```asm
; Source    M   X   Instruction       Interpretation
82:ED5B   8   8   LDA #$02
82:ED5D   8   8   TRB $00C0         ; Clear bit 1 of $00C0.
82:ED60   8   8   TRB $00C1         ; Clear bit 1 of $00C1.
82:ED63   8   8   RTS
```

### 82:ED72

Clear the linked control byte.

```asm
; Source    M   X   Instruction       Interpretation
82:ED72   8   8   REP #$10          ; Widen X.
82:ED74   8  16   LDX $1A           ; Load the saved slot address.
82:ED76   8  16   STZ $0010,X       ; Clear linked +$10 without a null check.
82:ED79   8  16   SEP #$10          ; Restore narrow indexes.
82:ED7B   8   8   RTS
```

### 82:ED52

Finish the middle transition.

```asm
; Source    M   X   Instruction       Interpretation
82:ED52   8   8   LDA #$02
82:ED54   8   8   TSB $00C0         ; Set bit 1 of $00C0 without replacing other bits.
82:ED57   8   8   TSB $00C1         ; Set the same bit of $00C1.
82:ED5A   8   8   RTS
```

### 82:ED64

Set the linked control byte.

```asm
; Source    M   X   Instruction       Interpretation
82:ED64   8   8   REP #$10
82:ED66   8  16   LDX $1A           ; Fetch a 16-bit linked address.
82:ED68   8  16   BEQ $82:ED6F      ; A zero address skips the write.
82:ED6A   8  16   LDA #$01
82:ED6C   8  16   STA $0010,X       ; Otherwise set linked +$10 to 1.
82:ED6F   8  16   SEP #$10          ; Return X to byte mode.
82:ED71   8   8   RTS
```

### 80:E01E

Prepare common transition state.

```asm
; Source    M   X   Instruction       Interpretation
80:E01E   8   8   PHP               ; Preserve caller status.
80:E01F   8   8   SEP #$20
80:E021   8   8   LDA #$0C
80:E023   8   8   STA $1E89         ; Write $0C to $1E89.
80:E026   8   8   STA $1E9A         ; Also write $0C to $1E9A.
80:E029   8   8   STZ $1E88         ; Reset $1E88.
80:E02C   8   8   PLP               ; Restore caller status.
```

### 80:E02E

Invoke the request helper.

```asm
; Source    M   X   Instruction       Interpretation
80:E02E   8   8   JSR $E032         ; Use the same bank as the request handler.
80:E031   8   8   RTL               ; Return to the controller.
```

### 80:E032

Request shared work.

```asm
; Source    M   X   Instruction       Interpretation
80:E032   8   8   PHP
80:E033   8   8   SEP #$30          ; Force narrow registers.
80:E035   8   8   LDA $1E89
80:E038   8   8   CMP #$06
80:E03A   8   8   BEQ $80:E03F      ; If $1E89 is already 6 do not replace its backup.
80:E03C   8   8   STA $1E8B         ; Save the previous value at $1E8B.
80:E03F   8   8   LDA #$06
80:E041   8   8   STA $1E89         ; Put 6 in $1E89.
80:E044   8   8   STZ $1E8A         ; Clear $1E8A.
80:E047   8   8   STA $1F27         ; Set $1F27 to 6, making the next poll wait.
80:E04A   8   8   PLP               ; Restore caller status.
```

### 80:D25A

Choose the family zero sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D25A   8   8   LDX $1F16         ; Read $1F16.
80:D25D   8   8   BEQ $80:D264      ; Zero selects ordinary processing.
80:D25F   8   8   JSR $D316         ; Otherwise run the restricted sweep.
80:D262   8   8   BRA $80:D267      ; Continue to the enemy selector.
```

### 80:D264

Select the later enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D264   8   8   JSR $D2F4         ; Ordinary family zero sweep runs first.
80:D267   8   8   LDX $1F15         ; Test $1F15 separately for the enemy pool.
80:D26A   8   8   BEQ $80:D271
80:D26C   8   8   JSR $D51D         ; Nonzero selects the restricted enemy sweep.
80:D26F   8   8   BRA $80:D274      ; Skip the ordinary path.
```

### 80:D546

Dispatch the linked enemy record.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Copy horizontal coordinate.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Copy vertical coordinate.
80:D550  16   8   SEP #$20          ; Restricted entry skips both copies.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E
80:D556   8   8   LDA $0A           ; Read the enemy ID.
80:D558   8   8   ASL A             ; Double $28 to $50.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Use bank $80 table $F8F3, distinct from $F336.
```

### 80:FA8F

Call linked ID $28.

```asm
; Source    M   X   Instruction       Interpretation
80:FA8F   8   8   JSL $82D519       ; Enter $82:D519.
80:FA93   8   8   RTS               ; Return to the enemy loop.
```

### 82:D519

Select the child phase.

```asm
; Source    M   X   Instruction       Interpretation
82:D519   8   8   LDX $01
82:D51B   8   8   JMP ($D51E,X)     ; The first bank $82 word selects initialization.
```

### 82:D526

Initialize the linked enemy.

```asm
; Source    M   X   Instruction       Interpretation
82:D526   8   8   LDA #$02
82:D528   8   8   STA $01           ; Enter child phase 2.
82:D52A   8   8   STZ $10           ; Start +$10 at zero.
82:D52C   8   8   LDA #$40
82:D52E   8   8   STA $27           ; Set +$27 to $40.
82:D530   8   8   LDA #$01
82:D532   8   8   STA $0E
82:D534   8   8   LDA #$08
82:D536   8   8   STA $28           ; Set +$28 to 8.
82:D538   8   8   STZ $11
82:D53A   8   8   STZ $17
82:D53C   8   8   REP #$20
82:D53E  16   8   LDA $0B
82:D540  16   8   AND #$00FF        ; Mask subtype to one byte.
82:D543  16   8   ASL A
82:D544  16   8   ASL A             ; Second doubling produces an index of four times the subtype.
82:D545  16   8   TAX
82:D546  16   8   LDA $CDAE,X       ; Subtype zero uses the first coordinate word at $CDAE.
82:D549  16   8   STA $05
82:D54B  16   8   LDA $CDB0,X       ; Read Y from $CDB0.
82:D54E  16   8   STA $08
82:D550  16   8   LDA $CDB2,X
82:D553  16   8   STA $12           ; Store two more words at +$12 and +$14.
82:D555  16   8   LDA $CDB4,X
82:D558  16   8   STA $14
82:D55A  16   8   STZ $1A           ; Clear +$1A.
82:D55C  16   8   LDA #$0040
82:D55F  16   8   STA $1C           ; Set +$1C to $0040.
82:D561  16   8   SEP #$20
82:D563   8   8   JSR $D8E2
82:D566   8   8   JSR $B7DB
82:D569   8   8   STZ $1F
82:D56B   8   8   LDA #$01
82:D56D   8   8   STA $1E
82:D56F   8   8   LDA #$41
82:D571   8   8   STA $0F           ; Seed +$0F with $41.
82:D573   8   8   STZ $16           ; Clear the movement selector.
82:D575   8   8   RTL
```

### 80:D271

Run ordinary enemy work.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; Zero $1F15 permits ordinary processing of the linked record after controller work.
```

### 80:E02D

Return from preparation.

```asm
; Source    M   X   Instruction       Interpretation
80:E02D   8   8   RTL               ; Exit with restored caller status.
```

### 80:E04B

Return from the inner request.

```asm
; Source    M   X   Instruction       Interpretation
80:E04B   8   8   RTS               ; Resume at the long return.
```

### 82:D5BC

Check publication during child phase 2.

```asm
; Source    M   X   Instruction       Interpretation
82:D5BC   8   8   JSR $D785         ; Call the motion helper.
82:D5BF   8   8   JSR $D7B7         ; Then call the publication check.
```

### 82:D62C

Check publication during child phase 4.

```asm
; Source    M   X   Instruction       Interpretation
82:D62C   8  16   SEP #$10          ; Restore narrow X.
82:D62E   8   8   LDX $02
82:D630   8   8   JSR ($D63F,X)     ; Call the child action.
82:D633   8   8   JSR $D7B7         ; Check the publication flag after that action.
```

### 82:D781

Check publication during child phase 6.

```asm
; Source    M   X   Instruction       Interpretation
82:D781   8   8   JSR $D7B7         ; This phase only requests publication.
82:D784   8   8   RTL               ; Return to the child bridge.
```

### 82:D7B7

Publish shared coordinates and the child address.

```asm
; Source    M   X   Instruction       Interpretation
82:D7B7   8   8   LDA $10
82:D7B9   8   8   BEQ $82:D7CF      ; Zero child +$10 suppresses all three writes.
82:D7BB   8   8   REP #$20
82:D7BD  16   8   LDA $1E8D
82:D7C0  16   8   STA $1EAA         ; Copy the word from $1E8D to $1EAA.
82:D7C3  16   8   LDA $1E90
82:D7C6  16   8   STA $1EAC         ; Copy $1E90 to $1EAC.
82:D7C9  16   8   TDC               ; Read the child direct page.
82:D7CA  16   8   STA $1F2E         ; Publish its address to $1F2E.
82:D7CD  16   8   SEP #$20
82:D7CF   8   8   RTS
```

### 80:DFF0

Select the shared transition step.

```asm
; Source    M   X   Instruction       Interpretation
80:DFF0  16   8   LDX $02           ; Indexes remain narrow. Word addition in step zero and subtraction in step two require 16-bit A.
80:DFF2  16   8   JMP ($DFF5,X)     ; Use +$02 as a byte offset into two words.
```

### 80:DFF9

Offset the shared position.

```asm
; Source    M   X   Instruction       Interpretation
80:DFF9  16   8   LDA $08
80:DFFB  16   8   STA $1C           ; Save +$08 at +$1C.
80:DFFD  16   8   CLC
80:DFFE  16   8   ADC #$0100        ; Add $0100 to the saved position.
80:E001  16   8   STA $08
80:E003  16   8   LDX #$02
80:E005  16   8   STX $02           ; Enter step 2.
80:E007  16   8   RTS
```

### 80:E008

Return toward the saved word and release the wait.

```asm
; Source    M   X   Instruction       Interpretation
80:E008  16   8   LDA $08
80:E00A  16   8   SEC
80:E00B  16   8   SBC #$0010        ; Subtract 16 each call.
80:E00E  16   8   STA $08
80:E010  16   8   CMP $1C
80:E012  16   8   BNE $80:E01D      ; Continue until +$08 equals +$1C.
80:E014  16   8   LDX $03
80:E016  16   8   STX $01           ; Restore the state byte from +$03.
80:E018  16   8   STZ $02           ; Clear the step word.
80:E01A  16   8   STZ $1F27         ; Clear the word starting at $1F27. The controller tests its low byte.
80:E01D  16   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `EnemyExtractor/Cpu65816.cs`
- `docs/parity/native-code/x1/x1-service-80d2c1.md`
- `docs/levels/x1-event-review.md`

## Open questions

- Initialization seeds both region bytes to 2. An initial low-X update preserves the existing action. No reviewed local write forces controller phase 4, and the slot release path does not explicitly release the linked actor.
- Allocation failure leaves the saved address zero. The set helper checks it, while the clear helper still addresses absolute $0010,X with X zero. No failed allocation or actual effect on low memory was observed.
- Child coordinate reads use absolute indexed operands. Their data bank is not established by the program-bank jump table. The review does not assign a character name from a matching ID in another family or game.
- The static placement and scheduler establish a possible path. They do not establish activation in play, unrestricted scheduling, a displayed duration or runtime agreement with a host implementation.
- The shared return path at $80:E008 needs 16 subtractions from a $0100 displacement without interference. The full outer dispatcher and its cadence were not traced. The two waits test status, so they cannot be treated as fixed 6-update delays.
- The separately documented X1 type 2 event $0C uses another dispatcher. Its placements do not name this family zero record.
