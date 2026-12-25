# X2 — Magna Centipede hit response and tail fragment slots

In the supplied X2 USA revision, both accepted-hit branches call the same three-instruction request wrapper at $04:B2EB. The wrapper allocates nothing. A lethal hit can request fragments immediately, while a surviving break waits for descent and hurt expiry. Four descending variant requests use the first free 32-byte slots, stopping on the first failure. The ordinary pass dispatches type $2B through $00:F6A9. The restricted pass skips execution for the producer's positive activation byte. Each initialized fragment samples the shared generator twice and replaces the variant with slot parity. Later updates gate removal before motion and alternate presentation by slot. Shared routines run in the named ROM banks or their LoROM mirrors. This path needs no relocated work-RAM entry.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Magna Centipede body direct page | +$01 | 1 | Lifetime selector. A negative weapon result commits defeat at offset six. | `04:ACD5` |
| Magna Centipede body direct page | +$03 | 1 | Break phase byte. Zero selects launch, two tests descent and four waits for hurt expiry. | `04:ACD9`, `04:AFA3`, `04:AFB4` |
| Magna Centipede body direct page | +$05 | 2 | Integer X copied to the new effect. No fractional coordinate is copied by this helper. | `08:E2D4` |
| Magna Centipede body direct page | +$08 | 2 | Integer Y copied to the child actor. | `08:E2D9` |
| Magna Centipede body direct page | +$11 | 1 | Owner attributes. The low six bits are combined with separate orientation before the child store. | `04:ACC9`, `04:B483` |
| Magna Centipede body direct page | +$1D | 1 | Signed high byte of upward velocity. A negative sign schedules the final waiting phase before the current motion. | `04:AFAE` |
| Magna Centipede body direct page | +$33 | 1 | Owner orientation flags. Lethal handling clears this byte before requesting fragments. | `04:ACDB`, `04:B487` |
| Magna Centipede body direct page | +$35 | 1 | Hurt countdown. A surviving hit starts at 90 and a fresh tail break changes it to 120. The waiting phase tests the value before the common decrement. | `04:ACFD`, `04:AD20`, `04:AFBC` |
| Magna Centipede body direct page | +$36 | 1 | Bit 0 identifies capture release work. Bit 6 suppresses duplicate visible debris. The delayed break path sets bit 6 before allocation. | `04:ACEB`, `04:AD22`, `04:AD2A`, `04:AFC0`, `04:AFC9` |
| Low WRAM mirror | $1F55 | 1 | Tail-loss byte. The lethal path increments after the conditional allocation, while the visible delayed break increments before it. | `04:ACEF`, `04:ACF7`, `04:AD06`, `04:AD2E`, `04:AFC4` |
| Low WRAM mirror | $1818 | 1280 | Forty $20-byte slots at $1818 through $1CF8 inclusive. The first word must be zero for reuse. The ordinary update pass tests only its low byte. | `00:DA99`, `00:DA9C`, `00:DAA3`, `00:DAA7`, `00:D00A`, `00:D010`, `00:D022`, `00:D025` |
| Small effect slot direct page | +$00 | 1 | Activation byte. Incremented from zero after the allocator finds a free status word. A subsequent status-word clear releases the slot. | `04:B4BC`, `00:D010`, `00:DB5E`, `00:D035` |
| Small effect slot direct page | +$01 | 1 | Initialization phase. The allocator requires this byte to be zero as part of the first word. The first actor call increments it. | `00:DA9C`, `01:F068`, `01:F06F`, `00:DB5E` |
| Small effect slot direct page | +$05 | 2 | Integer X. The child copy leaves fractional byte +$04 outside its store. Checked against the camera before movement. | `08:E2D6`, `00:D816` |
| Small effect slot direct page | +$08 | 2 | Integer Y. The child copy leaves fractional byte +$07 outside its store. A generic optional limit can replace it. | `08:E2DB`, `01:F0F7`, `01:F0FB`, `00:D825` |
| Small effect slot direct page | +$0A | 1 | Small effect type $2B. Double the type to select a 16-bit stub address from the program-bank directory. | `04:B4C1`, `00:D018`, `01:F076`, `01:F112` |
| Small effect slot direct page | +$0B | 1 | Initially $E8 for index three or $E7 for the remaining indices. Bits 0..6 select a record and bit 7 enables randomized launch. After initialization the byte holds the slot offset masked to $20. | `04:B4C7`, `01:F083`, `01:F0BC`, `01:F0E8`, `01:F12A` |
| Small effect slot direct page | +$0C | 2 | Optional world Y limit in integer pixels. A nonzero value below current Y triggers a one-time snap and speed change. | `01:F0F3`, `01:F0FD` |
| Small effect slot direct page | +$0E | 2 | Temporary data-bank descriptor base during initialization. The ordinary scheduler clears bit 7 of its low byte before each actor call. Retirement clears the word. | `00:D016`, `01:F07F`, `01:F090`, `01:F0AE`, `01:F0B4`, `01:F0EB`, `00:DB62`, `00:D03D`, `00:D048` |
| Small effect slot direct page | +$10 | 1 | Movement counter initialized to zero, incremented before the range check. Its low bit controls alternate presentation after movement. | `01:F0B8`, `01:F10A`, `01:F127` |
| Small effect slot direct page | +$11 | 1 | Combined owner attributes. Nonzero bits 1..3 preserve the inherited selection during descriptor setup. | `04:B489`, `01:F099`, `01:F0A1`, `01:F0A9` |
| Small effect slot direct page | +$16 | 1 | Group identifier from descriptor byte one, later used by the animation selector. | `01:F0B6` |
| Small effect slot direct page | +$18 | 1 | Initially copied from the body and overwritten from the indexed WRAM lookup on initialization. | `04:B480`, `01:F097` |
| Small effect slot direct page | +$1A | 2 | Signed horizontal velocity in 1/256 pixel per update. Generated from the first independent random index. | `01:F0D0` |
| Small effect slot direct page | +$1C | 2 | Upward-positive signed velocity in 1/256 pixel per update. The second random index selects its initial value. | `01:F0DD`, `01:F0FF`, `01:F106` |
| Small effect slot direct page | +$1E | 2 | Vertical acceleration byte $30 in 1/256 pixel per squared update and adjacent zero horizontal term. The word write initializes both. | `01:F0C3` |
| ROM bank $06 | $CED2 | 4 | One variant byte per descending request. A failed attempt stops the loop without retrying that index or attempting lower ones. | `04:B4C4` |
| ROM bank $06 | $ECD4 | 8 | The two four-byte descriptor records for masked indices $67 and $68 relative to $EB38. Bytes zero, one, two and three feed a WRAM index, group, selector and status respectively. | `01:F073`, `01:F085`, `01:F090`, `01:F0AE`, `01:F0B4`, `01:F0EB` |
| ROM bank $06 | $EE38 | 16 | Eight signed horizontal velocity words, indexed by a random word masked to $000E. | `01:F0CD` |
| ROM bank $06 | $EE48 | 16 | Eight upward velocity words, using a separate draw and the same even byte offsets. | `01:F0DA` |
| Low WRAM mirror | $1F29 | 1 | At this scheduler call site zero runs ordinary effect updates and nonzero selects the scan that preserves positive active actors without advancing them. | `00:CF2F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:ACCC` | `EB B2` | `04` | `04:B2EB` | `04:ACCB` | Local request wrapper called before lethal state changes. |
| `04:AD00` | `EB B2` | `04` | `04:B2EB` | `04:ACFF` | The surviving branch calls the identical wrapper before changing the receiver. |
| `04:B2EE` | `1E 85 00` | encoded | `00:851E` | `04:B2ED` | Long CPU command submission. Its implementation is shared with other actors. |
| `04:ACF5` | `B1 B4` | `04` | `04:B4B1` | `04:ACF4` | Immediate fragment request for an intact visible tail on defeat. |
| `04:AFA8` | `64 AF` | `04` | `04:AF64` | `04:AFA5` | Break phase zero shares the initial recoil launch. |
| `04:AFAA` | `AE AF` | `04` | `04:AFAE` | `04:AFA5` | Phase two checks the vertical speed sign before motion. |
| `04:AFAC` | `BC AF` | `04` | `04:AFBC` | `04:AFA5` | Phase four waits for a zero hurt timer. |
| `04:AFCC` | `B1 B4` | `04` | `04:B4B1` | `04:AFCB` | Delayed fragment request after an eligible surviving break. |
| `04:AFD1` | `8F B3` | `04` | `04:B38F` | `04:AFD0` | Tail jump to the common action setter after the delayed break. |
| `04:B4B7` | `97 DA 00` | encoded | `00:DA97` | `04:B4B6` | Long call to the first-free search in the $1818 pool. |
| `04:B4C5` | `D2 CE` | `06` | `06:CED2` | `04:B4C4` | Absolute indexed base under DBR $06. Y addresses one of four single-byte variants. |
| `04:B4CB` | `7E B4` | `04` | `04:B47E` | `04:B4CA` | Local attribute copy with byte A and word X. |
| `04:B4D0` | `D4 E2 08` | encoded | `08:E2D4` | `04:B4CF` | Long integer coordinate copy with both widths set to 16. |
| `00:F6A9` | `AE F7` | `00` | `00:F7AE` | `00:D01C` | Type $2B selects $F653 + 2 times $2B. This bank-local word leads to the effect stub. |
| `00:F7AF` | `68 F0 01` | encoded | `01:F068` | `00:F7AE` | Long call from the type $2B stub to the shared actor. |
| `01:F06D` | `F1 F0` | `01` | `01:F0F1` | `01:F06C` | Later actor calls jump to the update handler. |
| `01:F074` | `38 EB` | `06` | `06:EB38` | `01:F073` | Immediate descriptor base stored at +$0E for type $2B. Indirect indexed reads use the data bank and four-byte records. |
| `01:F0C6` | `42 CB 08` | encoded | `08:CB42` | `01:F0C5` | First long generator call, used for horizontal velocity. |
| `01:F0CE` | `38 EE` | `06` | `06:EE38` | `01:F0CD` | Horizontal word table base, indexed by an even displacement from zero through fourteen. |
| `01:F0D3` | `42 CB 08` | encoded | `08:CB42` | `01:F0D2` | Second long generator call, used for upward velocity. |
| `01:F0DB` | `48 EE` | `06` | `06:EE48` | `01:F0DA` | Upward word table with a separate even displacement. |
| `01:F0EE` | `90 C6 08` | encoded | `08:C690` | `01:F0ED` | Tail call into the selector after the slot parity write. |
| `01:F10D` | `13 D8 00` | encoded | `00:D813` | `01:F10C` | Pre-motion bounds check returns carry set for retirement. |
| `01:F11C` | `5C DB 00` | encoded | `00:DB5C` | `01:F11B` | Out-of-range slot release without movement. |
| `01:F120` | `19 D9 00` | encoded | `00:D919` | `01:F11F` | Velocity and position update before animation. |
| `01:F124` | `73 C6 08` | encoded | `08:C673` | `01:F123` | Animation advance precedes the parity gate. |
| `01:F135` | `59 D8 00` | encoded | `00:D859` | `01:F134` | Presentation service for the selected slot parity. |
| `00:CF35` | `2D D0` | `00` | `00:D02D` | `00:CF34` | Bank-local restricted scan of the same 40 slots. |
| `00:CF3A` | `08 D0` | `00` | `00:D008` | `00:CF39` | Ordinary scan of all slots with a nonzero activation byte. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CF2F

Choose the restricted or ordinary scan of the $1818 pool.

```asm
; Source    M   X   Instruction       Interpretation
00:CF2F   8   8   LDX $1F29         ; The scheduler reads adjacent controls $1F29 and $1F2A separately with byte indexes. The latter controls the next pool.
00:CF32   8   8   BEQ $00:CF39      ; A zero byte selects the ordinary pass.
00:CF34   8   8   JSR $D02D         ; Nonzero selects the restricted pass, which distinguishes negative and positive active bytes.
00:CF37   8   8   BRA $00:CF3C      ; Rejoin the scheduler beyond the ordinary call.
```

### 00:CF39

Run the ordinary scan when $1F29 is clear.

```asm
; Source    M   X   Instruction       Interpretation
00:CF39   8   8   JSR $D008         ; Call the same 40-slot pool with ordinary dispatch rules.
```

### 00:D008

Dispatch active small slots with byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
00:D008   8   8   REP #$20          ; The entry widens A for the direct-page base. Its first SEP establishes byte indexes regardless of incoming width.
00:D00A  16   8   LDA #$1818
00:D00D  16   8   TCD               ; Move the slot base to D so child offsets are direct-page relative.
00:D00E  16   8   SEP #$30          ; Reset M and X to eight bits before each dispatch.
00:D010   8   8   LDA $00
00:D012   8   8   BEQ $00:D01F      ; Zero status skips this slot's dispatch. Unlike allocation, this test reads only the first byte.
00:D014   8   8   LDA #$80
00:D016   8   8   TRB $0E           ; Clear the prior presentation bit before running the active slot.
00:D018   8   8   LDA $0A
00:D01A   8   8   ASL A             ; Double the type byte. Type $2B becomes offset $56 into the program-bank word directory.
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; Call the word at $00:F6A9 for a tail fragment. The long-call stub returns to the pool loop.
```

### 00:D01F

Advance the direct page after a fragment's initialization return.

```asm
; Source    M   X   Instruction       Interpretation
00:D01F   8  16   REP #$21          ; The initial fragment path can return with 16-bit indexes after its animation tail call. Only A and carry are forced here. The later path may instead have X8 and uses the same instruction boundaries.
00:D021  16  16   TDC
00:D022  16  16   ADC #$0020        ; Increment D's copied value by the 32-byte stride.
00:D025  16  16   CMP #$1D18
00:D028  16  16   BCC $00:D00D      ; Repeat below $1D18. The next iteration resets both widths before reading the active byte.
00:D02A  16  16   SEP #$30          ; Restore byte indexes and accumulator at the end of the pool.
00:D02C   8   8   RTS
```

### 00:D02D

In the restricted scan only negative status bytes run the actor.

```asm
; Source    M   X   Instruction       Interpretation
00:D02D   8   8   REP #$20
00:D02F  16   8   LDA #$1818
00:D032  16   8   TCD               ; Set D from the same pool base and stride as the ordinary loop.
00:D033  16   8   SEP #$30          ; Restore byte-sized A, X and Y before inspecting status.
00:D035   8   8   LDA $00
00:D037   8   8   BEQ $00:D050      ; An inactive slot advances directly to the next record.
00:D039   8   8   BPL $00:D048      ; The new fragment starts at positive one. It cannot reach the actor's first random draws through this branch.
00:D03B   8   8   LDA #$80
00:D03D   8   8   TRB $0E           ; Only a negative status clears bit 7 of +$0E for a fresh actor call.
00:D03F   8   8   LDA $0A
00:D041   8   8   ASL A
00:D042   8   8   TAX
00:D043   8   8   JSR ($F653,X)     ; Negative status uses the ordinary table. A positive fragment never reaches this dispatch in the restricted scan.
00:D046   8   8   BRA $00:D050      ; Skip the presentation-only path after dispatch.
```

### 00:D048

Process positive slots without advancing their effect logic.

```asm
; Source    M   X   Instruction       Interpretation
00:D048   8   8   LDA $0E
00:D04A   8   8   BPL $00:D050      ; A clear bit 7 at +$0E skips even the presentation call.
00:D04C   8   8   JSL $00D859       ; With the prior presentation bit set, use only the common display helper. The effect counter and movement service are bypassed here.
00:D050   8   8   REP #$21
00:D052  16   8   TDC
00:D053  16   8   ADC #$0020        ; Continue in 32-byte steps, ending before $1D18.
00:D056  16   8   CMP #$1D18
00:D059  16   8   BCC $00:D032
00:D05B  16   8   SEP #$30          ; Leave the scheduler with byte registers.
00:D05D   8   8   RTS
```

### 00:D813

Apply unsigned bounds to the pre-motion camera displacement.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D         ; Subtract integer camera X, then bias the difference by 64.
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180        ; An unsigned result below 384 admits relative X in [-64, 320).
00:D822  16   8   BCS $00:D831      ; An X failure exits with carry set without checking Y.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60         ; Apply the same 64-pixel bias to relative Y.
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; An unsigned result below 352 admits relative Y in [-64, 288).
00:D831  16   8   SEP #$20          ; Narrow A without disturbing the carry result.
00:D833   8   8   RTL
```

### 00:DA97

Search the 40 small slots from low to high.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8  16   REP #$30          ; Force both register widths to 16 bits while preserving the caller's Y loop counter.
00:DA99  16  16   LDX #$1818        ; First slot starts at $1818.
00:DA9C  16  16   LDA $0000,X       ; Inspect the full two-byte status and phase word. A zero low byte alone does not satisfy this free-slot test.
00:DA9F  16  16   BEQ $00:DAFF      ; Branch to success with X still pointing at the first zero word.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Advance by 32 bytes after each occupied slot.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; The exclusive upper bound $1D18 leaves $1CF8 as the final candidate.
00:DAAA  16  16   BCC $00:DA9C
00:DAAC  16  16   SEP #$20          ; Narrow only A on exhaustion.
00:DAAE   8  16   LDA #$01          ; Returning one clears Z and leaves X at the exclusive bound.
00:DAB0   8  16   RTL
```

### 00:DAFF

Return the selected slot with success in Z.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP sets both M and Z. X and Y remain 16-bit. The caller tests Z before marking the slot occupied.
00:DB01   8  16   RTL
```

### 00:DB5C

Release the small slot by clearing selected words.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear the active and phase bytes together so the allocator's word test succeeds.
00:DB60  16   8   STZ $02           ; Clear the next two bytes.
00:DB62  16   8   STZ $0E           ; Clear the word at +$0E as well. This sequence leaves both coordinate fractions and +$0C untouched.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

### 00:F7AE

Cross into the shared type $2B implementation.

```asm
; Source    M   X   Instruction       Interpretation
00:F7AE   8   8   JSL $01F068       ; The word table selects this bank-local stub, which calls the bank $01 actor with M8 and X8.
```

### 00:F7B2

Return from the fragment initialization path.

```asm
; Source    M   X   Instruction       Interpretation
00:F7B2   8  16   RTS               ; Initialization tail-calls the selector with wide indexes. A later movement tick can reach this same width-independent return with byte indexes.
```

### 01:F068

Separate actor initialization from later updates.

```asm
; Source    M   X   Instruction       Interpretation
01:F068   8   8   LDA $01
01:F06A   8   8   BEQ $01:F06F      ; A newly occupied zero-phase slot follows the initialization path.
01:F06C   8   8   JMP $F0F1         ; Nonzero phase jumps to the movement and retirement checks.
```

### 01:F06F

Resolve a four-byte descriptor using the low seven variant bits.

```asm
; Source    M   X   Instruction       Interpretation
01:F06F   8   8   INC $01           ; Mark initialization complete before resolving the descriptor.
01:F071   8   8   REP #$20          ; Use a word pointer but keep the type index eight bits, as shown by the one-byte CPX immediate.
01:F073  16   8   LDA #$EB38
01:F076  16   8   LDX $0A
01:F078  16   8   CPX #$37
01:F07A  16   8   BNE $01:F07F      ; Type $2B keeps the $EB38 base. Only $37 switches to the other base.
01:F07C  16   8   LDA #$ED34
01:F07F  16   8   STA $0E           ; Temporarily use +$0E as the descriptor base in the data bank.
01:F081  16   8   REP #$10          ; Widen indexes for a byte displacement up to $01FC.
01:F083  16  16   LDA $0B
01:F085  16  16   AND #$007F        ; Mask to seven bits before multiplying by four. Variants $E7 and $E8 resolve to $06:ECD4 and $06:ECD8.
01:F088  16  16   ASL A
01:F089  16  16   ASL A
01:F08A  16  16   TAY
01:F08B  16  16   SEP #$20
01:F08D   8  16   LDA #$00
01:F08F   8  16   XBA               ; Move zero to the high accumulator byte so TAX zero-extends the next byte into X16.
01:F090   8  16   LDA ($0E),Y       ; Read descriptor byte zero for the shared WRAM lookup.
01:F092   8  16   TAX
01:F093   8  16   LDA $7F8200,X
01:F097   8  16   STA $18           ; This lookup replaces the initial copy of +$18.
01:F099   8  16   LDA $11
01:F09B   8  16   BIT #$0E
01:F09D   8  16   BNE $01:F0AB      ; Existing attribute bits 1..3 bypass the default attribute merge.
01:F09F   8  16   AND #$70
01:F0A1   8  16   STA $11
01:F0A3   8  16   LDA $7F8300,X
01:F0A7   8  16   AND #$0F
01:F0A9   8  16   TSB $11           ; Apply the default low nibble only on the fallback path.
```

### 01:F0AB

Load the remaining descriptor fields and test the launch flag.

```asm
; Source    M   X   Instruction       Interpretation
01:F0AB   8  16   INY
01:F0AC   8  16   INY
01:F0AD   8  16   INY
01:F0AE   8  16   LDA ($0E),Y       ; Y now addresses descriptor byte three, copied to +$12.
01:F0B0   8  16   STA $12
01:F0B2   8  16   DEY
01:F0B3   8  16   DEY
01:F0B4   8  16   LDA ($0E),Y       ; Return to descriptor byte one and store the animation group at +$16.
01:F0B6   8  16   STA $16
01:F0B8   8  16   STZ $10           ; Zero the update counter. Initialization does not perform a movement tick.
01:F0BA   8  16   REP #$20
01:F0BC  16  16   BIT $0A           ; A 16-bit BIT at +$0A puts bit 7 of the variant at +$0B into N.
01:F0BE  16  16   BPL $01:F0DF      ; Skip launch generation only if that high bit was clear. Both tail variants set it.
```

### 01:F0C0

Generate velocities with two separate shared random draws.

```asm
; Source    M   X   Instruction       Interpretation
01:F0C0  16  16   LDA #$0030
01:F0C3  16  16   STA $1E           ; Store $0030 as a word. Vertical gravity is $30 and the adjacent horizontal term is explicitly zero.
01:F0C5  16  16   JSL $08CB42       ; The RNG saves and restores P. The call returns with M16 and X16 for the word mask.
01:F0C9  16  16   AND #$000E        ; Bits 1..3 yield even byte offsets 0..14, selecting one of eight signed words.
01:F0CC  16  16   TAX
01:F0CD  16  16   LDA $EE38,X       ; Use the first draw for horizontal speed in 1/256 pixel units.
01:F0D0  16  16   STA $1A
01:F0D2  16  16   JSL $08CB42       ; Draw again for upward velocity independently of the preceding index.
01:F0D6  16  16   AND #$000E
01:F0D9  16  16   TAX
01:F0DA  16  16   LDA $EE48,X       ; The second eight-word table starts immediately after the horizontal table.
01:F0DD  16  16   STA $1C           ; Store the upward-positive velocity before replacing the variant byte.
```

### 01:F0DF

Replace the variant byte with slot parity, then select the initial pose.

```asm
; Source    M   X   Instruction       Interpretation
01:F0DF  16  16   TDC
01:F0E0  16  16   SEC
01:F0E1  16  16   SBC #$1818        ; Subtract the pool base from the direct page. The difference is slot number times $20.
01:F0E4  16  16   SEP #$20
01:F0E6   8  16   AND #$20          ; Retain byte bit 5, yielding zero on even slots or $20 on odd slots.
01:F0E8   8  16   STA $0B           ; Overwrite the variant only after consuming its launch flag.
01:F0EA   8  16   INY
01:F0EB   8  16   LDA ($0E),Y       ; The descriptor index still points at byte two after INY. The first variant selects $19 and the other three select $18.
01:F0ED   8  16   JML $08C690       ; Tail-call the selector with M8 and X16. Initialization ends without motion.
```

### 01:F0F1

Check the optional Y limit and retire out-of-range fragments before movement.

```asm
; Source    M   X   Instruction       Interpretation
01:F0F1   8   8   REP #$20
01:F0F3  16   8   LDA $0C
01:F0F5  16   8   BEQ $01:F108      ; A zero limit bypasses the generic bounce branch. The tail producer does not explicitly initialize this word.
01:F0F7  16   8   CMP $08
01:F0F9  16   8   BCS $01:F108      ; Unsigned limit greater than or equal to integer Y also bypasses the branch.
01:F0FB  16   8   STA $08           ; Otherwise snap to the supplied limit, clear it and form a new vertical speed by negating then logically shifting right.
01:F0FD  16   8   STZ $0C
01:F0FF  16   8   LDA $1C
01:F101  16   8   EOR #$FFFF
01:F104  16   8   INC A
01:F105  16   8   LSR A
01:F106  16   8   STA $1C
01:F108  16   8   SEP #$20
01:F10A   8   8   INC $10           ; Increment age before the range check or motion.
01:F10C   8   8   JSL $00D813       ; Check the current integer position against a camera-relative margin.
01:F110   8   8   BCC $01:F11F      ; Carry clear admits the movement pass. Carry set retires the actor.
01:F112   8   8   LDA $0A
01:F114   8   8   CMP #$08
01:F116   8   8   BNE $01:F11B      ; Type $2B bypasses the special type-eight counter.
01:F118   8   8   DEC $0A0D
01:F11B   8   8   JML $00DB5C       ; Tail-call the status-clearing helper instead of moving or advancing.
```

### 01:F11F

Advance motion and animation before the parity test.

```asm
; Source    M   X   Instruction       Interpretation
01:F11F   8   8   JSL $00D919       ; Apply acceleration and displacement before deciding whether to present this slot.
01:F123   8   8   JSL $08C673       ; Even suppressed draws still advance the animation.
01:F127   8   8   LDA $10
01:F129   8   8   LSR A             ; Shift the incremented counter's low bit into carry.
01:F12A   8   8   LDX $0B
01:F12C   8   8   BEQ $01:F132      ; LDX changes Z but preserves carry. Slot parity zero uses the separate carry-clear test.
01:F12E   8   8   BCS $01:F138      ; Odd slots skip presentation on odd movement ticks.
01:F130   8   8   BRA $01:F134      ; Odd slots on even ticks enter the presentation path.
```

### 01:F132

Admit even slots on odd movement ticks.

```asm
; Source    M   X   Instruction       Interpretation
01:F132   8   8   BCC $01:F138      ; An even slot skips presentation when the movement tick is even.
01:F134   8   8   JML $00D859       ; Eligible parity reaches the common presentation service, which may still cull the actor.
```

### 01:F138

Finish a suppressed presentation tick.

```asm
; Source    M   X   Instruction       Interpretation
01:F138   8   8   RTL               ; Return to the slot stub after movement and animation, without drawing.
```

### 04:ACB5

Separate missed weapon checks from accepted hits.

```asm
; Source    M   X   Instruction       Interpretation
04:ACB5   8   8   JSL $08D79A       ; Scan after terrain and linked-tail synchronization. The existing combat dispatch uses byte A and X, also required by the hit immediates below.
04:ACB9   8   8   BNE $04:ACBE      ; Only a nonzero result reaches the sign test with the scan flags preserved.
04:ACBB   8   8   JMP $AD45         ; A miss bypasses the request entirely.
```

### 04:ACBE

Use the common hit request, then gate lethal fragments separately.

```asm
; Source    M   X   Instruction       Interpretation
04:ACBE   8   8   BPL $04:ACFB      ; A positive nonzero result branches to the surviving-hit caller. Negative continues into defeat.
04:ACC0   8   8   LDA $7F8348
04:ACC4   8   8   AND #$3F
04:ACC6   8   8   ORA $1F2D
04:ACC9   8   8   STA $11           ; Compose the saved low six attribute bits and the incoming orientation before the request.
04:ACCB   8   8   JSR $B2EB         ; Call the same local wrapper as the surviving-hit path. No fragment allocation takes place there.
04:ACCE   8   8   LDA #$06
04:ACD0   8   8   STA $12
04:ACD2   8   8   STA $1F1D
04:ACD5   8   8   STA $01           ; Select defeat lifetime $06 before processing the tail.
04:ACD7   8   8   STZ $02
04:ACD9   8   8   STZ $03
04:ACDB   8   8   STZ $33           ; Clear orientation before the lethal fragment path copies the launch attributes.
04:ACDD   8   8   STZ $0A33
04:ACE0   8   8   STZ $0A32
04:ACE3   8   8   STZ $1FAC
04:ACE6   8   8   LDA #$12
04:ACE8   8   8   JSR $B352         ; Update the body and linked script request before checking the hide flag.
04:ACEB   8   8   BIT $36
04:ACED   8   8   BVS $04:ACF7      ; Bit 6 of +$36 suppresses debris from a hidden tail.
04:ACEF   8   8   LDA $1F55
04:ACF2   8   8   BNE $04:ACF7      ; A prior nonzero loss count also suppresses debris.
04:ACF4   8   8   JSR $B4B1         ; Request up to four fragments only for an intact, visible tail.
04:ACF7   8   8   INC $1F55         ; Increment the loss byte even if allocation failed or was skipped. No retry is scheduled.
04:ACFA   8   8   RTL               ; Lethal damage exits before normal flash and player-contact processing.
```

### 04:ACFB

Start the hurt countdown on survival and decide whether to defer a visible break.

```asm
; Source    M   X   Instruction       Interpretation
04:ACFB   8   8   LDA #$5A
04:ACFD   8   8   STA $35           ; Arm the ordinary hit timer for 90 updates before invoking the wrapper.
04:ACFF   8   8   JSR $B2EB         ; The wrapper loads its own request byte. Its caller supplies no variant index.
04:AD02   8   8   LDA #$05
04:AD04   8   8   STA $28           ; Install hurt receiver row five.
04:AD06   8   8   LDA $1F55
04:AD09   8   8   BNE $04:AD33      ; Previous loss skips the special break route.
04:AD0B   8   8   LDA $1F2F
04:AD0E   8   8   CMP #$1B
04:AD10   8   8   BEQ $04:AD16      ; Weapon column $1B qualifies for a new break.
04:AD12   8   8   CMP #$20
04:AD14   8   8   BNE $04:AD33      ; The only other qualifying column is $20.
04:AD16   8   8   STZ $1FAC
04:AD19   8   8   LDA #$0E
04:AD1B   8   8   JSR $B38F         ; Request action $0E with phase reset. Visible fragments are deferred.
04:AD1E   8   8   LDA #$78
04:AD20   8   8   STA $35           ; Replace 90 with 120 on this route, before the same-update countdown tick.
04:AD22   8   8   LDA $36
04:AD24   8   8   LSR A
04:AD25   8   8   BCC $04:AD2A      ; A clear capture bit skips release.
04:AD27   8   8   JSR $B70B         ; Release a captive before testing whether the tail is visible.
04:AD2A   8   8   BIT $36
04:AD2C   8   8   BVC $04:AD45      ; A visible tail stays unmarked until its later break phase.
04:AD2E   8   8   INC $1F55         ; For an already hidden tail, record loss now and skip later fragment production.
04:AD31   8   8   BRA $04:AD45
```

### 04:AFA3

Select the break phase by an unscaled even offset.

```asm
; Source    M   X   Instruction       Interpretation
04:AFA3   8   8   LDX $03           ; Use an eight-bit phase independently of the next byte, which is fractional X.
04:AFA5   8   8   JMP ($AFA8,X)     ; Offsets 0, 2 and 4 select shared launch, in-flight motion and expiry wait through three program-bank words.
```

### 04:AFAE

Latch descent before the current movement pass.

```asm
; Source    M   X   Instruction       Interpretation
04:AFAE   8   8   LDA $1D           ; Use the signed high byte of stored upward velocity.
04:AFB0   8   8   BPL $04:AFB6      ; Nonnegative velocity keeps the existing phase. Negative velocity schedules the wait.
04:AFB2   8   8   LDA #$04
04:AFB4   8   8   STA $03           ; Select phase four, but finish this update's motion first.
04:AFB6   8   8   JSR $B3EB         ; Dispatch the orientation-dependent movement helper.
04:AFB9   8   8   JMP $B394         ; Tail-call animation advancement even on the update that latched descent.
```

### 04:AFBC

Wait for hurt expiry and emit visible fragments once.

```asm
; Source    M   X   Instruction       Interpretation
04:AFBC   8   8   LDA $35
04:AFBE   8   8   BNE $04:AFD3      ; A nonzero countdown exits this action before motion or fragment requests.
04:AFC0   8   8   BIT $36
04:AFC2   8   8   BVS $04:AFCE      ; The hidden branch jumps directly to landing.
04:AFC4   8   8   INC $1F55         ; Mark the tail lost before trying to allocate effects. This order differs from the lethal path.
04:AFC7   8   8   LDA #$40
04:AFC9   8   8   TSB $36           ; Latch the hidden bit on the body before the first allocation attempt.
04:AFCB   8   8   JSR $B4B1         ; Reuse the same fragment routine invoked by the lethal caller.
04:AFCE   8   8   LDA #$04
04:AFD0   8   8   JMP $B38F         ; Tail-call the action setter with landing offset four, regardless of allocation results.
```

### 04:AFD3

Return to the common combat tail while waiting.

```asm
; Source    M   X   Instruction       Interpretation
04:AFD3   8   8   RTS               ; The common combat tail can still decrement the timer after this early action return.
```

### 04:B2EB

Submit the shared hit request and return.

```asm
; Source    M   X   Instruction       Interpretation
04:B2EB   8   8   LDA #$21          ; Replace the caller's accumulator with a fixed byte. The aligned following long call confirms M8.
04:B2ED   8   8   JSL $00851E       ; Enter the generic command service. There is no local object allocation, hit classification or conditional branch in this wrapper.
04:B2F1   8   8   RTS               ; The long-call return is followed by a bank-local return to either hit path.
```

### 04:B47E

Transfer launch attributes from the owner to the child slot.

```asm
; Source    M   X   Instruction       Interpretation
04:B47E   8  16   LDA $18
04:B480   8  16   STA $0018,X       ; Copy the owner's +$18 byte to the same offset in the child.
04:B483   8  16   LDA $11
04:B485   8  16   AND #$3F          ; Retain the low six attribute bits before merging the owner's separate orientation flags.
04:B487   8  16   ORA $33
04:B489   8  16   STA $0011,X       ; Write the merged flags relative to the 16-bit slot base in X.
04:B48C   8  16   RTS
```

### 04:B4B1

Request up to four type $2B actors in descending variant order.

```asm
; Source    M   X   Instruction       Interpretation
04:B4B1   8   8   REP #$10          ; REP widens X and Y, preserving byte A. Y is the variant index and X receives the slot base.
04:B4B3   8  16   LDY #$0003        ; Start at index three. DEY and BPL include zero and stop on $FFFF.
04:B4B6   8  16   JSL $00DA97       ; Search from the start of the small-slot pool on every attempt. The allocator preserves Y.
04:B4BA   8  16   BNE $04:B4D8      ; A clear Z means no free slot. Exit immediately and retain any earlier successes.
04:B4BC   8  16   INC $0000,X       ; Increment only the low byte of the zero status word, activating the slot with byte one.
04:B4BF   8  16   LDA #$2B
04:B4C1   8  16   STA $000A,X       ; Set the effect type to $2B for the later dispatch through $00:F653.
04:B4C4   8  16   LDA $CED2,Y       ; Read $06:CED2 + Y. Index three supplies $E8, then indices two through zero supply $E7.
04:B4C7   8  16   STA $000B,X       ; Write the variant with bit 7 set, requesting generated velocities at actor initialization.
04:B4CA   8  16   JSR $B47E         ; Copy the owner's attributes with M8 and 16-bit indexes.
04:B4CD   8  16   REP #$20          ; Only the position copy requires a word accumulator.
04:B4CF  16  16   JSL $08E2D4       ; Copy integer X and Y into the reserved slot, leaving fractions untouched here.
04:B4D3  16  16   SEP #$20          ; Restore byte A before the next allocation.
04:B4D5   8  16   DEY
04:B4D6   8  16   BPL $04:B4B6
04:B4D8   8  16   SEP #$10          ; Restore byte indexes on both success and exhaustion exits.
04:B4DA   8   8   RTS
```

### 08:E2D4

Transfer integer coordinates without copying fractions.

```asm
; Source    M   X   Instruction       Interpretation
08:E2D4  16  16   LDA $05           ; The caller widened both accumulator and index. Read only the two integer bytes at +$05.
08:E2D6  16  16   STA $0005,X       ; The child receives its integer X at +$05. Fractional +$04 is outside this write.
08:E2D9  16  16   LDA $08
08:E2DB  16  16   STA $0008,X       ; Likewise write integer Y at +$08 without touching fractional +$07.
08:E2DE  16  16   RTL
```

## Sources

- `docs/bosses/review/X2-MagnaCentipede.md`
- `docs/bosses/review/magna-centipede/Timing.md`
- `docs/bosses/review/magna-centipede/Tail.md`
- `MegaEDXCore/Research/mmx2-magna-centipede.json`
- `XSharp.Bosses.X2/Controllers/MagnaCentipedeControl.cs`
- `XSharp.Bosses.X2/MagnaCentipedeTail.cs`
- `docs/parity/native-code/x2/x2-magna-centipede.md`

## Open questions

- The request wrapper is reviewed only as CPU control flow. The command service, its output and presentation timing are outside this note. No emulator or live allocator trace was run.
- The variant, descriptor and velocity addresses use data bank $06 as identified by the local catalog and table checks. The full data-bank history across the scheduler was not traced. Bank $00 stubs and tables use the low-bank notation for the mirrored code.
- XSharp initializes fragment positions from integer body coordinates and has no optional bounce limit in MagnaCentipedeTailDebris. The reviewed allocator, integer position copy and retirement helper do not clear fractional bytes +$04 and +$07 or the Y limit at +$0C. Check their values across slot reuse before concluding that live outcomes differ. The word store at +$1E does clear horizontal acceleration for the two tail variants.
- MagnaCentipedeTailDebris.TrySpawn models the same 40 slots but can also fail to allocate a host entity. Drawing parity is derived from the reserved slot. The order of this pool relative to other actor types and exact RNG consumption across scheduler passes remain unverified. The host fragment class itself does not check $1F29. This note does not establish whether a higher-level host pause suppresses equivalent ticks.
