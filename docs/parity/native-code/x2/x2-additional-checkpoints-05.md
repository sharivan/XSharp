# X2 — Stage 05 scripted checkpoint selection

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The stage 05 directory has eight records. X2/05 exports the first four byte-for-byte, with native respawn markers for 1, 2 and 3. Scripts select 5 after a progression check, 6 in the opening and 7 after variant 5 redirects the main dispatcher. Index 4 resolves to a real record but its use is unresolved. The marker at its exact spawn is a palette trigger. Stage variant 4, actor $67's selector $0F and checkpoint index 4 are separate values. The camera loader and the player coordinate loader have distinct call sites.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM mirror | $1FAD | 1 | Stage byte. Stage 05 can be chosen by stage-select variants of at least four or by any of the three scene writers. | `00:BFC6`, `00:89D5`, `00:9ABE`, `00:A26F`, `00:E69C` |
| Low WRAM mirror | $1FAE | 1 | Progression variant, distinct from stage and checkpoint. Five redirects the progression branch to mode six before the mask tests. | `00:BFB8`, `00:9A67`, `2A:D8E2`, `00:A284` |
| Low WRAM mirror | $1FAF | 1 | Bit 6 suppresses another empty-mask setup after the record 5 writer sets it. The two-entry path does not test this bit. | `00:9A77`, `00:9AC3` |
| Low WRAM mirror | $1FB2 | 1 | Mode-transition flag. Its nonzero override on the separate ordinary entry path selects checkpoint three. | `00:976F`, `00:9B2E` |
| Low WRAM mirror | $1FB4 | 1 | Checkpoint byte used in the two-level directory. Writes of five, six and seven occur in distinct scripts. The default package supplies no ordinary marker for any of them. | `00:976C`, `00:9776`, `01:FCA0`, `00:9AD8`, `00:89DF`, `00:A274`, `00:E692`, `02:E81C`, `08:9534` |
| Low WRAM mirror | $1FBB | 15 | Eight sampled bytes at even displacements 0..14 relative to $1FBB. Only bit 6 contributes to the mask and count. The intervening bytes are skipped. | `00:A118` |
| Low WRAM mirror | $1FD6 | 3 | Three progression bytes. All must be zero on the count-equals-two branch to the second record 5 setup. | `00:9A82`, `00:9A85`, `00:9A88` |
| Sequence direct page at zero | +$00 | 1 | Eight-bit mask assembled by $00:A110, sampled through TAY. This scratch area is reused for other functions. | `00:A110`, `00:A116`, `00:A11F`, `00:A127`, `00:9A74` |
| Sequence direct page at zero | +$01 | 1 | Number of set bits sampled by the mask loop, 0 through 8. | `00:A112`, `00:A121`, `00:9A7C` |
| Sequence direct page at zero | +$3A | 1 | Opening phase offset. $10 dispatches stage 05 record 6 setup and $12 polls the camera target. | `00:88C4`, `00:89CE` |
| Sequence direct page at zero | +$D1 | 1 | Main mode offset. Four and six select separate nested dispatch tables. | `00:96AE`, `00:977E`, `00:9B22` |
| Sequence direct page at zero | +$D2 | 1 | Mode-local group offset. $0A enters the checks for record 5 in mode four. Zero is the first record 7 group in mode six. | `00:9785`, `00:9A08`, `00:9B24`, `00:A250` |
| Sequence direct page at zero | +$D3 | 1 | Sequence offset used by the delay, camera and record 7 dispatches. Four and $0C share the same record 5 camera function. | `00:9A0D`, `00:9A3B`, `00:9A4D`, `00:9AEB`, `00:9B93`, `00:9B26`, `00:A25B`, `00:A2A2` |
| Sequence direct page at zero | +$D4 | 1 | Record 7 setup latch. Zero admits the load. A subsequent nonzero visit requests actor $6B instead of reloading. | `00:9B28`, `00:A266`, `00:A28A`, `00:A2A4` |
| Sequence direct page at zero | +$D6 | 2 | First a one-byte delay, subsequently the full integer camera Y target used in the preloaded sequences. | `00:9A44`, `00:9A47`, `00:A206`, `00:9B61`, `00:9B6C`, `00:8921`, `00:892C` |
| Low WRAM mirror | $1F18 | 4 | Four record selectors. Actor $67 separately chooses object $0F, later $0E. Dynamic event $1A instead writes just the palette byte at $1F1A. | `00:9D7E`, `00:9D84`, `00:9D8A`, `00:9D90`, `2A:DF4E`, `2A:E572`, `01:FDEC` |
| Low WRAM mirror | $1E60 | 2 | Current integer camera Y. The loader initializes it from the record. The preload routine subtracts 256, and subsequent camera calls advance by 32. | `00:E600`, `00:A203`, `00:A20C`, `00:9B5E`, `00:9B6E`, `00:891E`, `00:892E`, `00:A6E4` |
| Low WRAM mirror | $1E99 | 1 | Scroll control initialized to two. Record 6 alone among the four extra entries selects the program that changes it to $0C. | `00:E5E9`, `01:8240` |
| ROM bank $06 | $A4CF | 2 | Stage 05 list displacement $0048 from $06:A4C5. The directory starts at $06:A50D and ends before $06:A51D. | `00:E6A4` |
| ROM bank $06 | $A515 | 8 | The four additional little-endian relative record offsets at $A515, $A517, $A519 and $A51B address $A8A2, $A8C1, $A8E0 and $A8FF in bank $06. | `00:E6A8`, `00:E6AC` |
| ROM bank $06 | $A8A2 | 31 | Index 4. Player (3712,512), camera (3584,512), background (1792,1664), X fixed at 3584, Y bounds 512..3328. Setup selector $0F does not prove selection of this whole record. | `00:E6AC`, `00:9D7B`, `00:E5F1`, `00:E5FD`, `00:E66F`, `00:E674` |
| ROM bank $06 | $A8C1 | 31 | Index 5. Player (100,864), camera (0,784), background (0,264). Both axes have fixed bounds. The Y parameter is -128. | `00:E6AC`, `00:9AD8`, `00:9B7B`, `00:E648` |
| ROM bank $06 | $A8E0 | 31 | Index 6. Player (280,384), camera (280,640), background (0,0). X is fixed. Y starts with minimum 640 and maximum 768, with zero stored for the optional later minimum. | `00:E6AC`, `00:89DF`, `00:E609`, `00:E639`, `00:E685` |
| ROM bank $06 | $A8FF | 31 | Index 7. Stored player (4096,3584), camera (3840,3840), background (1792,256). X bounds 0..3840 and Y fixed at 3840. Signed parameters -128 and -1664. | `00:E6AC`, `00:A274`, `00:E642`, `00:E648` |
| Type 1 actor $2A direct page | +$1A | 2 | Timer pair. Stage 05 checkpoint 6 copies +$07 and +$08 here, then skips the ordinary countdown logic in active phase four. | `02:E5D4`, `02:E5D8`, `02:E5DC`, `02:E5DE`, `02:E645`, `02:E651`, `02:E65A` |
| Type 3 actor $67 direct page | +$33 | 1 | The common defeat completion value $FF satisfies the negative test that advances actor $67 to the replacement route. | `2A:C07F`, `2A:E54E` |
| Type 3 actor $5E direct page | +$39 | 1 | Final byte countdown initialized to 63 when the phase sees $0058 = 4. Expiry publishes variant five. | `2A:D8D2`, `2A:D8D9`, `2A:D8E2` |
| Type 3 actor $6B direct page | +$0B | 1 | Role zero requested after the record 7 load. The actor uses the value directly as a program-bank table offset. | `00:A6DA`, `2F:F887` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:F84E` | `B1 F8` | `00` | `00:F8B1` | `00:D06E` | Type 2 ID $0B reaches the ordinary checkpoint marker. |
| `00:F86C` | `F8 F8` | `00` | `00:F8F8` | `00:D06E` | Type 2 ID $1A reaches the dynamic crossing used at the spawn of record 4. |
| `00:F8B2` | `64 FC 01` | encoded | `01:FC64` | `00:F8B1` | Long call into the ordinary marker routine. |
| `00:F8F9` | `1F FD 01` | encoded | `01:FD1F` | `00:F8F8` | Long call into the dynamic line routine. |
| `01:FDAD` | `E6 FD` | `01` | `01:FDE6` | `01:FD73` | Forward direction for ID $1A at offset $0A from $FDA3. |
| `00:96B7` | `85 97` | `00` | `00:9785` | `00:96B0` | Mode four enters stage processing. |
| `00:96B9` | `16 9D` | `00` | `00:9D16` | `00:96B0` | Mode six enters the separate scripted sequence. |
| `00:9794` | `0D 9A` | `00` | `00:9A0D` | `00:9787` | D2 = $0A selects the progression sequence in mode four. |
| `00:9A12` | `36 9A` | `00` | `00:9A36` | `00:9A0F` | D3 = 0 starts the countdown. |
| `00:9A14` | `47 9A` | `00` | `00:9A47` | `00:9A0F` | D3 = 2 waits for the progression check. |
| `00:9A16` | `56 9B` | `00` | `00:9B56` | `00:9A0F` | D3 = 4 after empty-mask setup. |
| `00:9A1E` | `56 9B` | `00` | `00:9B56` | `00:9A0F` | D3 = $0C after the two-entry setup uses the same camera code. |
| `00:9A6F` | `20 9B` | `00` | `00:9B20` | `00:9A6E` | Variant five redirects to the builder of mode six. |
| `00:9A72` | `10 A1` | `00` | `00:A110` | `00:9A71` | Build the progression mask and count. |
| `00:9AE7` | `BC 9A` | `00` | `00:9ABC` | `00:9AE6` | The second qualifying case calls the same record 5 writer. |
| `00:9ADF` | `F0 A1` | `00` | `00:A1F0` | `00:9ADE` | Jump to the preload wrapper for record 5. |
| `00:9B7C` | `5B E6 00` | encoded | `00:E65B` | `00:9B7B` | Explicit player-field copy during the record 5 handoff. |
| `00:88D9` | `CC 89` | `00` | `00:89CC` | `00:88C6` | Opening phase $10 selects the writer of stage 05 checkpoint 6. |
| `00:88DB` | `16 89` | `00` | `00:8916` | `00:88C6` | Opening phase $12 advances the preloaded camera. |
| `00:89E8` | `CE F4 2A` | encoded | `2A:F4CE` | `00:89E7` | Prepare the actor requested by the opening. |
| `00:89EC` | `F0 A1` | `00` | `00:A1F0` | `00:89EB` | Record 6 uses the same preload wrapper as record 5. |
| `2A:F4E6` | `CB E7 02` | encoded | `02:E7CB` | `2A:F4E5` | Long tail call to the opening actor's allocator. |
| `00:F6A7` | `A9 F7` | `00` | `00:F7A9` | `00:D01C` | Type 1 actor $2A uses the local word at $F653 + $54. |
| `00:F7AA` | `0F E5 02` | encoded | `02:E50F` | `00:F7A9` | Long entry for type $2A. |
| `02:E51F` | `52 E5` | `02` | `02:E552` | `02:E518` | Setup phase four reaches the actor timer initialization. |
| `02:E608` | `42 E6` | `02` | `02:E642` | `02:E601` | Active phase four reaches the timer bypass. |
| `02:E5CE` | `13 E8` | `02` | `02:E813` | `02:E5CD` | Check the special stage and checkpoint pair during initialization. |
| `02:E643` | `13 E8` | `02` | `02:E813` | `02:E642` | Repeat the same comparison in active phase four. |
| `08:953C` | `86 BA` | `08` | `08:BA86` | `08:953B` | Checkpoint 6 selects the state $18 exit. |
| `00:9D17` | `50 A2` | `00` | `00:A250` | `00:9D16` | Mode six enters the D2 dispatch. |
| `00:A255` | `5B A2` | `00` | `00:A25B` | `00:A252` | First row of the mode-six group table. |
| `00:A260` | `66 A2` | `00` | `00:A266` | `00:A25D` | First state selects record 7 while D4 is zero. |
| `00:A280` | `B5 A6` | `00` | `00:A6B5` | `00:A27F` | Use the load wrapper without a camera preload. |
| `00:A292` | `C6 A6` | `00` | `00:A6C6` | `00:A291` | Issue role zero after the first setup. |
| `00:A6CA` | `E5 DA 00` | encoded | `00:DAE5` | `00:A6C9` | Allocate the type 3 actor $6B conditionally. |
| `00:FC64` | `68 FE` | `00` | `00:FE68` | `00:D225` | The $6B actor dispatch word in the type 3 table. |
| `00:FE69` | `87 F8 2F` | encoded | `2F:F887` | `00:FE68` | Role dispatcher in bank $2F. |
| `2F:F88C` | `9A F8` | `2F` | `2F:F89A` | `2F:F889` | First role of actor $6B. |
| `00:FC5C` | `54 FE` | `00` | `00:FE54` | `00:D225` | Type 3 actor $67 at stage 05 placement 50. |
| `00:FE55` | `28 DF 2A` | encoded | `2A:DF28` | `00:FE54` | Enter the actor $67 lifetime dispatcher. |
| `2A:DF2D` | `35 DF` | `2A` | `2A:DF35` | `2A:DF2A` | Lifetime zero enters the initial action table. |
| `2A:DF3A` | `44 DF` | `2A` | `2A:DF44` | `2A:DF37` | Initial action requests object selector $0F. |
| `2A:DF31` | `4E E5` | `2A` | `2A:E54E` | `2A:DF2A` | Lifetime four polls the defeat result. |
| `2A:DF33` | `68 E5` | `2A` | `2A:E568` | `2A:DF2A` | Lifetime six requests a replacement. |
| `2A:E581` | `E5 DA 00` | encoded | `00:DAE5` | `2A:E580` | Attempt allocation for $5E. |
| `00:FC4A` | `30 FE` | `00` | `00:FE30` | `00:D225` | Actor $5E in the type 3 table. |
| `00:FE31` | `D4 D0 2A` | encoded | `2A:D0D4` | `00:FE30` | Long call to actor $5E. |
| `2A:D0E1` | `74 D6` | `2A` | `2A:D674` | `2A:D0D6` | Lifetime four selects the final phase table. |
| `2A:D6C8` | `C9 D8` | `2A` | `2A:D8C9` | `2A:D67B` | Phase $20 checks $0058 and starts the timer. |
| `2A:D6CA` | `D9 D8` | `2A` | `2A:D8D9` | `2A:D67B` | Phase $22 writes the progression variant after the wait. |
| `00:A1F4` | `67 9D` | `00` | `00:9D67` | `00:A1F3` | Shared stage loader from the scrolling sequence. |
| `00:A6B9` | `67 9D` | `00` | `00:9D67` | `00:A6B8` | Shared stage loader from the fixed sequence. |
| `00:9D79` | `90 E6` | `00` | `00:E690` | `00:9D78` | Resolve the stage-relative record offset. |
| `00:E6A5` | `C5 A4` | `06` | `06:A4C5` | `00:E6A4` | Absolute indexed base for the stage directory under DBR $06. |
| `00:E6AD` | `C5 A4` | `06` | `06:A4C5` | `00:E6AC` | The same base is reused for the second relative lookup. |
| `00:9E83` | `E2 E5` | `00` | `00:E5E2` | `00:9E82` | Call the camera installer. |
| `00:E656` | `0B 82 01` | encoded | `01:820B` | `00:E655` | Interpret the selected camera write list. |
| `01:820C` | `0F 82` | `01` | `01:820F` | `01:820B` | Enter the local list reader. |
| `06:A423` | `35 A4` | `06` | `06:A435` | `01:8219` | Empty program used by records 4, 5 and 7. The reader combines two byte loads. |
| `06:A433` | `BF A4` | `06` | `06:A4BF` | `01:8219` | Offset $10 used by record 6 writes $0C to $1E99. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:88C4

Select the opening phase.

```asm
; Source    M   X   Instruction       Interpretation
00:88C4   8   8   LDX $3A
00:88C6   8   8   JMP ($88C9,X)     ; The opening's unscaled byte offset $10 points to the stage 05 checkpoint 6 writer.
```

### 00:8916

Poll the opening camera target.

```asm
; Source    M   X   Instruction       Interpretation
00:8916   8   8   REP #$21
00:8918  16   8   LDA $1E60
00:891B  16   8   ADC #$0020        ; Advance 32 pixels per dispatch for phase $12.
00:891E  16   8   STA $1E60
00:8921  16   8   CMP $D6
00:8923  16   8   BEQ $00:8927      ; Exactly equal still takes the waiting exit.
00:8925  16   8   BPL $00:892C      ; The higher value on the following step enters the clamp, leaving A at word width.
00:8927  16   8   SEP #$20
00:8929   8   8   JMP $DC50
```

### 00:892C

Restore the opening target after overshoot.

```asm
; Source    M   X   Instruction       Interpretation
00:892C  16   8   LDA $D6
00:892E  16   8   STA $1E60         ; The saved target for stage 05 checkpoint 6 is 640.
00:8931  16   8   STA $1E7C         ; Restore the second Y word too. This is separate from the minimum-Y field.
00:8934  16   8   SEP #$20
```

### 00:89CC

Load record 6 in the opening sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:89CC   8   8   LDA #$12
00:89CE   8   8   STA $3A           ; The next phase is $12, which polls the camera target.
00:89D0   8   8   JSR $A1CC
00:89D3   8   8   LDA #$05
00:89D5   8   8   STA $1FAD         ; Write stage 05 before its setup request.
00:89D8   8   8   LDY #$0E
00:89DA   8   8   JSR $AFB6
00:89DD   8   8   LDA #$06
00:89DF   8   8   STA $1FB4         ; Select checkpoint 6 rather than the ordinary stage 05 entry.
00:89E2   8   8   JSR $815F
00:89E5   8   8   LDA #$0F
00:89E7   8   8   JSL $2AF4CE       ; Pass $0F to a wrapper that requests a type 1 actor $2A. It is a separate allocation from the checkpoint lookup.
00:89EB   8   8   JSR $A1F0         ; Load the scene and temporarily move the current camera Y from 640 to 384.
00:89EE   8   8   LDA #$01
00:89F0   8   8   STA $C1
00:89F2   8   8   LDA #$04
00:89F4   8   8   STA $1E59         ; Set $1E59 to four before returning.
00:89F7   8   8   RTS
```

### 00:96AE

Select the main mode controlling the two progression routes.

```asm
; Source    M   X   Instruction       Interpretation
00:96AE   8   8   LDX $D1           ; D1 is an even byte offset, read with byte indexes like the adjacent D2 and D3 selectors.
00:96B0   8   8   JMP ($96B3,X)     ; Mode four enters the stage loop. Mode six jumps to the separate sequence that selects record 7.
```

### 00:9761

Initialize a normal stage entry independently of the variant.

```asm
; Source    M   X   Instruction       Interpretation
00:9761   8   8   LDA $1FAD
00:9764   8   8   ASL A             ; Form twice the stage plus four for the setup request. Stage 05 gives $0E.
00:9765   8   8   CLC
00:9766   8   8   ADC #$04
00:9768   8   8   TAY
00:9769   8   8   JSR $AFB6
00:976C   8   8   STZ $1FB4         ; Start the checkpoint byte at zero.
00:976F   8   8   LDA $1FB2
00:9772   8   8   BEQ $00:9779      ; Only a nonzero $1FB2 causes the override to three in this path.
00:9774   8   8   LDA #$03
00:9776   8   8   STA $1FB4         ; Even for stage 05 the override is exactly three.
00:9779   8   8   JSR $9FE9
00:977C   8   8   LDA #$04
00:977E   8   8   STA $D1           ; Return to main mode four with the nested selectors cleared.
00:9780   8   8   STZ $D2
00:9782   8   8   STZ $D3
00:9784   8   8   RTS
```

### 00:9785

Select the stage-loop subroutine.

```asm
; Source    M   X   Instruction       Interpretation
00:9785   8   8   LDX $D2
00:9787   8   8   JMP ($978A,X)     ; Offset $0A points to the progression dispatcher at $00:9A0D.
```

### 00:9A06

Schedule the progression check.

```asm
; Source    M   X   Instruction       Interpretation
00:9A06   8   8   LDA #$0A
00:9A08   8   8   STA $D2           ; Select D2 = $0A.
00:9A0A   8   8   STZ $D3           ; The first dispatch of this sequence uses D3 = 0.
00:9A0C   8   8   RTS
```

### 00:9A0D

Dispatch the progression sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:9A0D   8   8   LDX $D3
00:9A0F   8   8   JMP ($9A12,X)     ; Offsets 0 and 2 initialize and poll the delay. Offsets 4 and $0C both start the record 5 camera handoff.
```

### 00:9A36

Arm the delay before testing progression.

```asm
; Source    M   X   Instruction       Interpretation
00:9A36   8   8   STZ $1FB5
00:9A39   8   8   LDA #$02
00:9A3B   8   8   STA $D3           ; Advance D3 to two.
00:9A3D   8   8   LDY #$02
00:9A3F   8   8   JSR $84EF
00:9A42   8   8   LDA #$3C
00:9A44   8   8   STA $D6           ; Seed a byte countdown of 60 calls.
00:9A46   8   8   RTS
```

### 00:9A47

Test the variant before the record 5 conditions.

```asm
; Source    M   X   Instruction       Interpretation
00:9A47   8   8   DEC $D6
00:9A49   8   8   BNE $00:9A46      ; A nonzero remainder returns through the preceding RTS.
00:9A4B   8   8   LDA #$04
00:9A4D   8   8   STA $D3           ; Set D3 = 4 before making the conditional calls.
00:9A4F   8   8   LDA #$3C
00:9A51   8   8   STA $D6
00:9A53   8   8   JSR $8619
00:9A56   8   8   STZ $09D1
00:9A59   8   8   JSR $A1CC
00:9A5C   8   8   LDA $1FD4
00:9A5F   8   8   BNE $00:9A64      ; Only zero at $1FD4 reaches the extra setup call.
00:9A61   8   8   JSR $A7AC
00:9A64   8   8   JSR $A1CC
00:9A67   8   8   LDA $1FAE
00:9A6A   8   8   CMP #$05
00:9A6C   8   8   BNE $00:9A71      ; All variants except five continue to the mask and count tests.
00:9A6E   8   8   JMP $9B20         ; When $1FAE equals five, change the main mode before either record 5 branch can run.
```

### 00:9A71

Recognize either route to checkpoint 5.

```asm
; Source    M   X   Instruction       Interpretation
00:9A71   8   8   JSR $A110
00:9A74   8   8   TAY               ; TAY sets Z from the returned mask, independent of the helper's comparison with $FF.
00:9A75   8   8   BNE $00:9A7C      ; Any nonzero mask proceeds to the count test.
00:9A77   8   8   BIT $1FAF         ; With an empty mask, BIT exposes the one-time latch in V.
00:9A7A   8   8   BVC $00:9ABC      ; A clear bit 6 enters the record 5 writer directly with D3 still four.
00:9A7C   8   8   LDA $01
00:9A7E   8   8   CMP #$02
00:9A80   8   8   BNE $00:9A8D      ; The second route requires a count of exactly two.
00:9A82   8   8   LDA $1FD6
00:9A85   8   8   ORA $1FD7
00:9A88   8   8   ORA $1FD8
00:9A8B   8   8   BEQ $00:9AE1      ; The OR of $1FD6, $1FD7 and $1FD8 must be zero. This branch uses a wrapper around the same writer.
```

### 00:9ABC

Load stage 05 checkpoint 5.

```asm
; Source    M   X   Instruction       Interpretation
00:9ABC   8   8   LDA #$05
00:9ABE   8   8   STA $1FAD         ; Write the stage byte before setting the one-time latch.
00:9AC1   8   8   LDA #$40
00:9AC3   8   8   TSB $1FAF         ; Set bit 6 of $1FAF. The two-entry route itself did not require a clear latch.
00:9AC6   8   8   STZ $1F18         ; Clear the object selector before common loading replaces it from the record.
00:9AC9   8   8   LDA #$2C
00:9ACB   8   8   JSR $8465
00:9ACE   8   8   JSR $A1CC
00:9AD1   8   8   LDY #$0E          ; Use setup displacement $0E for stage 05.
00:9AD3   8   8   JSR $AFB6
00:9AD6   8   8   LDA #$05
00:9AD8   8   8   STA $1FB4         ; Set checkpoint five after stage setup, independently of all ordinary respawn markers.
00:9ADB   8   8   JSR $815F
00:9ADE   8   8   JMP $A1F0         ; Tail-call the same camera preload wrapper used for the opening's checkpoint six.
```

### 00:9AE1

Use a separate continuation for the two-entry case.

```asm
; Source    M   X   Instruction       Interpretation
00:9AE1   8   8   LDA #$2C
00:9AE3   8   8   JSR $8465
00:9AE6   8   8   JSR $9ABC         ; Invoke the same setup that the empty-mask branch enters directly.
00:9AE9   8   8   LDA #$0C
00:9AEB   8   8   STA $D3           ; After setup, replace D3 with $0C. This and offset four share a camera routine but lead to different following states.
00:9AED   8   8   RTS
```

### 00:9B20

Convert variant five into the main mode selecting record 7.

```asm
; Source    M   X   Instruction       Interpretation
00:9B20   8   8   LDA #$06
00:9B22   8   8   STA $D1           ; Select D1 = 6 rather than dispatching by the variant value itself.
00:9B24   8   8   STZ $D2           ; Reset D2 through D5 so all three nested zero-offset checks lead to first-time setup.
00:9B26   8   8   STZ $D3
00:9B28   8   8   STZ $D4
00:9B2A   8   8   STZ $D5
00:9B2C   8   8   LDA #$01
00:9B2E   8   8   STA $1FB2         ; Set $1FB2 to one. This is separate from the checkpoint byte.
00:9B31   8   8   RTS
```

### 00:9B56

Scroll toward the target saved for checkpoint 5.

```asm
; Source    M   X   Instruction       Interpretation
00:9B56   8   8   REP #$21          ; REP clears carry and widens the accumulator for integer Y updates.
00:9B58  16   8   LDA $1E60
00:9B5B  16   8   ADC #$0020        ; Add 32 to the current camera Y. The preload starts at 528 for a target of 784.
00:9B5E  16   8   STA $1E60
00:9B61  16   8   CMP $D6
00:9B63  16   8   BEQ $00:9B67      ; Equality follows the ordinary waiting route. Reaching exactly 784 does not finish the handoff.
00:9B65  16   8   BPL $00:9B6C      ; For these nearby coordinates only an overshoot enters the clamp and player setup with M16.
00:9B67  16   8   SEP #$20
00:9B69   8   8   JMP $DC50
```

### 00:9B6C

Clamp camera Y and explicitly load player fields for record 5.

```asm
; Source    M   X   Instruction       Interpretation
00:9B6C  16   8   LDA $D6
00:9B6E  16   8   STA $1E60         ; Restore the saved Y to both camera words after the overshooting increment.
00:9B71  16   8   STA $1E7C
00:9B74  16   8   SEP #$20
00:9B76   8   8   PHD
00:9B77   8   8   PEA $09D8         ; Temporarily set D to the player slot at $09D8.
00:9B7A   8   8   PLD
00:9B7B   8   8   JSL $00E65B       ; For checkpoint 5 this reads integer (100,864), collision guard 18 and +$69 = $40.
00:9B7F   8   8   PLD               ; Restore the previous direct page before touching the sequence state again.
00:9B80   8   8   REP #$20
00:9B82  16   8   STZ $1E80
00:9B85  16   8   LDA #$00E0
00:9B88  16   8   STA $1E82
00:9B8B  16   8   STZ $1E84
00:9B8E  16   8   STA $1E86
00:9B91  16   8   SEP #$20
00:9B93   8   8   INC $D3           ; The two increments move D3 from 4 to 6 or from $0C to $0E.
00:9B95   8   8   INC $D3
00:9B97   8   8   JMP $8641
```

### 00:9D16

Enter the mode-six dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
00:9D16   8   8   JMP $A250         ; Main offset six tail-jumps to the D2 table.
```

### 00:9D67

Resolve the four resource bytes for the selected record.

```asm
; Source    M   X   Instruction       Interpretation
00:9D67   8   8   REP #$10          ; REP selects word indexing while leaving A at byte width.
00:9D69   8  16   LDA #$A0
00:9D6B   8  16   STA $09FF
00:9D6E   8  16   REP #$10
00:9D70   8  16   LDA #$09
00:9D72   8  16   STA $00CF
00:9D75   8  16   STZ $09D1
00:9D78   8  16   JSR $E690         ; Every scripted route under review uses this stage and checkpoint lookup.
00:9D7B   8  16   LDA $A4C5,X
00:9D7E   8  16   STA $1F18         ; Object selectors for indices 4 through 7 are $0F, $10, $00 and $00.
00:9D81   8  16   LDA $A4C6,X
00:9D84   8  16   STA $1F19         ; The tile selector is zero in all four records.
00:9D87   8  16   LDA $A4C7,X
00:9D8A   8  16   STA $1F1A         ; Palette selectors are $03, $06, $02 and $00.
00:9D8D   8  16   LDA $A4C8,X
00:9D90   8  16   STA $1F1B         ; The fourth byte is $02 for records 4 and 5, zero for 6 and 7.
00:9D93   8  16   SEP #$10
```

### 00:9E82

Install the initial camera for this stage.

```asm
; Source    M   X   Instruction       Interpretation
00:9E82   8   8   JSR $E5E2         ; The shared loader independently resolves the checkpoint for geometry.
```

### 00:A110

Count bit 6 over eight two-byte progression entries.

```asm
; Source    M   X   Instruction       Interpretation
00:A110   8   8   STZ $00           ; Reset the mask and its independent population count in direct-page scratch.
00:A112   8   8   STZ $01
00:A114   8   8   LDX #$0E          ; Start at $1FBB + $0E = $1FC9 and visit every other byte down to $1FBB.
00:A116   8   8   ASL $00
00:A118   8   8   BIT $1FBB,X       ; BIT transfers each sampled bit 6 to V.
00:A11B   8   8   BVC $00:A123      ; Skip the inserted one and the count increment when V is clear.
00:A11D   8   8   LDA #$01
00:A11F   8   8   TSB $00
00:A121   8   8   INC $01           ; Count exactly one for each sampled entry carrying bit 6.
00:A123   8   8   DEX
00:A124   8   8   DEX
00:A125   8   8   BPL $00:A116      ; Two decrements per iteration visit eight entries.
00:A127   8   8   LDA $00
00:A129   8   8   CMP #$FF          ; A retains the assembled mask after the comparison. The caller immediately executes TAY, replacing the comparison's Z flag.
00:A12B   8   8   RTS
```

### 00:A1F0

Preload the camera for records 5 and 6.

```asm
; Source    M   X   Instruction       Interpretation
00:A1F0   8   8   JSR $DB74
00:A1F3   8   8   JSR $9D67         ; Invoke the shared stage loader for the previously stored stage and checkpoint.
00:A1F6   8   8   LDA #$04
00:A1F8   8   8   STA $1F23
00:A1FB   8   8   STA $1F22
00:A1FE   8   8   JSR $815F
00:A201   8   8   REP #$20          ; Widen A for pixel coordinates.
00:A203  16   8   LDA $1E60
00:A206  16   8   STA $D6           ; Keep the original camera Y as the scroll target in $D6.
00:A208  16   8   SEC
00:A209  16   8   SBC #$0100
00:A20C  16   8   STA $1E60         ; Subtract 256 from the current Y. The two targets 784 and 640 become 528 and 384.
00:A20F  16   8   SEC
00:A210  16   8   SBC #$0020
00:A213  16   8   STA $1E7C         ; Store the additional 32-pixel lead at $1E7C, giving 496 and 352 respectively.
00:A216  16   8   SEP #$20
00:A218   8   8   RTS
```

### 00:A250

Select the first group of the mode-six sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:A250   8   8   LDX $D2
00:A252   8   8   JMP ($A255,X)     ; D2 = 0 resolves to $00:A25B.
```

### 00:A25B

Select the initial state within the first group.

```asm
; Source    M   X   Instruction       Interpretation
00:A25B   8   8   LDX $D3
00:A25D   8   8   JMP ($A260,X)     ; D3 = 0 enters the setup and continuation split.
```

### 00:A266

Write checkpoint 7 exactly on first setup.

```asm
; Source    M   X   Instruction       Interpretation
00:A266   8   8   LDA $D4
00:A268   8   8   BNE $00:A28F      ; D4 nonzero skips the entire stage and checkpoint setup.
00:A26A   8   8   JSR $A1CC
00:A26D   8   8   LDA #$05
00:A26F   8   8   STA $1FAD         ; Set stage 05.
00:A272   8   8   LDA #$07
00:A274   8   8   STA $1FB4         ; Set checkpoint seven before the stage setup call.
00:A277   8   8   LDY #$0E
00:A279   8   8   JSR $AFB6
00:A27C   8   8   JSR $815F
00:A27F   8   8   JSR $A6B5         ; This wrapper loads selectors and camera without the $0100 Y subtraction used by five and six.
00:A282   8   8   LDA #$05
00:A284   8   8   STA $1FAE         ; Restore variant five, which remains distinct from the newly loaded checkpoint seven.
00:A287   8   8   STZ $1F54
00:A28A   8   8   INC $D4           ; Set D4 nonzero so the next dispatch continues instead of loading again.
00:A28C   8   8   JMP $815F
```

### 00:A28F

Issue the subsequent type $6B request.

```asm
; Source    M   X   Instruction       Interpretation
00:A28F   8   8   LDA #$00
00:A291   8   8   JSR $A6C6         ; Pass zero as the role. The allocation is conditional on a free slot.
00:A294   8   8   JSR $A6ED
00:A297   8   8   JSL $15F92C
00:A29B   8   8   LDA #$0F
00:A29D   8   8   STA $00B4
00:A2A0   8   8   LDA #$02
00:A2A2   8   8   STA $D3           ; Set D3 to two after the helper calls.
00:A2A4   8   8   STZ $D4           ; Reset D4 for that next phase.
00:A2A6   8   8   RTS
```

### 00:A6B5

Use a separate load wrapper for record 7.

```asm
; Source    M   X   Instruction       Interpretation
00:A6B5   8   8   JSR $DB74
00:A6B8   8   8   JSR $9D67         ; Load the same selectors and geometry as the other wrapper.
00:A6BB   8   8   LDA #$04
00:A6BD   8   8   STA $1F23
00:A6C0   8   8   STA $1F22
00:A6C3   8   8   JMP $815F         ; Exit after setting the two control bytes. No local camera-Y preload occurs here.
```

### 00:A6C6

Preserve the role across the type 3 allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:A6C6   8   8   STA $0000         ; Save the role byte in scratch, zero on this path.
00:A6C9   8   8   JSL $00DAE5       ; The actor allocator returns X16 and byte A.
```

### 00:A6CD

Place the actor at the current camera origin.

```asm
; Source    M   X   Instruction       Interpretation
00:A6CD   8  16   BNE $00:A6EA      ; Failure skips slot writes. The helper still restores byte widths.
00:A6CF   8  16   INC $0000,X
00:A6D2   8  16   LDA #$6B
00:A6D4   8  16   STA $000A,X       ; Write actor $6B.
00:A6D7   8  16   LDA $0000
00:A6DA   8  16   STA $0B,X         ; Copy the saved zero role to +$0B under the sequence's zero direct page.
00:A6DC   8  16   REP #$20
00:A6DE  16  16   LDA $1E5D         ; Use the current camera coordinates, distinct from record 7's stored player position.
00:A6E1  16  16   STA $0005,X
00:A6E4  16  16   LDA $1E60
00:A6E7  16  16   STA $0008,X       ; Complete the Y word copy before restoring byte widths.
00:A6EA  16  16   SEP #$30
00:A6EC   8   8   RTS
```

### 00:BFB8

Separate the fortress variant from the checkpoint number.

```asm
; Source    M   X   Instruction       Interpretation
00:BFB8   8   8   LDA $1FAE         ; Read the variant byte from the special stage-select entry.
00:BFBB   8   8   CMP #$04
00:BFBD   8   8   BCC $00:BFC3      ; Values 0 through 3 take the addition route. Variant 4 and higher choose stage 05.
00:BFBF   8   8   LDA #$05
00:BFC1   8   8   BRA $00:BFC6      ; Jump to the stage write with A = 5. There is no checkpoint assignment here.
```

### 00:BFC6

Write the chosen stage.

```asm
; Source    M   X   Instruction       Interpretation
00:BFC6   8   8   STA $1FAD         ; This byte is $1FAD. The checkpoint index is separately stored at $1FB4.
```

### 00:D018

Dispatch the opening's type 1 actor.

```asm
; Source    M   X   Instruction       Interpretation
00:D018   8   8   LDA $0A
00:D01A   8   8   ASL A             ; Double the byte ID under the pool's M8 and X8 dispatch contract.
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; For type $2A the resulting word displacement is $54.
```

### 00:D06A

Compare the two relevant type 2 directory entries.

```asm
; Source    M   X   Instruction       Interpretation
00:D06A   8   8   LDA $0A
00:D06C   8   8   ASL A             ; Double the event ID in byte A. The preceding scheduler SEP at $00:D064 establishes M8 and X8.
00:D06D   8   8   TAX
00:D06E   8   8   JSR ($F838,X)     ; IDs $0B and $1A use separate words at $00:F84E and $00:F86C.
```

### 00:D221

Follow the type 3 actors associated with the progression path.

```asm
; Source    M   X   Instruction       Interpretation
00:D221   8   8   LDA $0A
00:D223   8   8   ASL A             ; Double the byte type for the table of bank-local words. The scheduler uses M8 and X8.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Entries $67, $5E and $6B lead to separate stubs. Stage 05 placement 50 supplies $67, distinct from the normal boss $34 at placement 118.
```

### 00:DAE5

Use the same type 3 pool for both scene allocations.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8   8   REP #$30          ; Force word A and indexes for a full status-word search.
00:DAE7  16  16   LDX #$0D18
00:DAEA  16  16   LDA $0000,X       ; Only the first zero word is available, starting at $0D18.
00:DAED  16  16   BEQ $00:DAFF
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Advance by $40 bytes per occupied actor.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8        ; The exclusive end $10D8 permits 15 slots.
00:DAF8  16  16   BCC $00:DAEA
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; Exhaustion returns one with Z clear and X still wide.
00:DAFE   8  16   RTL
```

### 00:DAFF

Return the successful actor slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and restore byte A while keeping the slot address in X16.
00:DB01   8  16   RTL
```

### 00:E5E2

Apply the camera and parameter words before script-specific adjustments.

```asm
; Source    M   X   Instruction       Interpretation
00:E5E2   8   8   PHP
00:E5E3   8   8   SEP #$20
00:E5E5   8   8   REP #$10
00:E5E7   8  16   LDA #$02
00:E5E9   8  16   STA $1E99         ; Default scroll control to two before applying the record's list.
00:E5EC   8  16   JSR $E690
00:E5EF   8  16   REP #$20
00:E5F1  16  16   LDA $A4CD,X
00:E5F4  16  16   STA $1E5D         ; Camera X for 4..7 is 3584, 0, 280 or 3840.
00:E5F7  16  16   STA $1E7A
00:E5FA  16  16   STA $00B5
00:E5FD  16  16   LDA $A4CF,X
00:E600  16  16   STA $1E60         ; Initial Y for the same indices is 512, 784, 640 or 3840.
00:E603  16  16   STA $1E7C
00:E606  16  16   STA $00B7
00:E609  16  16   STA $1E6A         ; Initialize both minimum-Y words from camera Y. Record 6 has a separate stored minimum of zero.
00:E60C  16  16   STA $1E78
00:E60F  16  16   LDA $A4D1,X
00:E612  16  16   STA $1E9D
00:E615  16  16   STA $1EBA
00:E618  16  16   STA $00B9
00:E61B  16  16   LDA $A4D3,X
00:E61E  16  16   STA $1EA0         ; Background Y for 4..7 is 1664, 264, 0 or 256.
00:E621  16  16   STA $1EBC
00:E624  16  16   STA $00BB
00:E627  16  16   LDA $A4D5,X
00:E62A  16  16   STA $1E66
00:E62D  16  16   STA $1E6E
00:E630  16  16   LDA $A4D7,X
00:E633  16  16   STA $1E68
00:E636  16  16   STA $1E70         ; The first three extra records fix X to the initial camera. Record 7 permits 0..3840.
00:E639  16  16   LDA $A4DB,X
00:E63C  16  16   STA $1E6C
00:E63F  16  16   STA $1E7E         ; The four Y maxima are 3328, 784, 768 and 3840.
00:E642  16  16   LDA $A4DD,X
00:E645  16  16   STA $1EA2         ; Install the signed X parameter. Only record 7 has a nonzero value here, -128.
00:E648  16  16   LDA $A4DF,X
00:E64B  16  16   STA $1EA4         ; Signed Y parameters are 128, -128, 0 and -1664.
00:E64E  16  16   LDA $A4E1,X
00:E651  16  16   AND #$00FF        ; Mask to the one-byte write-list offset. Only record 6 selects offset $10.
00:E654  16  16   TAY
00:E655  16  16   JSL $01820B       ; The $10 list changes scroll control to $0C. The other three offsets select the empty list.
00:E659  16  16   PLP               ; Restore the saved register widths before the return.
```

### 00:E65B

Read the player fields when the sequence requests them.

```asm
; Source    M   X   Instruction       Interpretation
00:E65B   8   8   PHP
00:E65C   8   8   SEP #$20
00:E65E   8   8   REP #$10          ; Use 16-bit indexing for records beyond the first page.
00:E660   8  16   JSR $E690
00:E663   8  16   LDA $A4E2,X
00:E666   8  16   STA $64           ; Each extra record has a collision guard of 18 updates.
00:E668   8  16   LDA $A4E3,X
00:E66B   8  16   STA $69           ; Player +$69 receives $40 at indices 4 through 6 and zero at index 7.
00:E66D   8  16   REP #$20
00:E66F  16  16   LDA $A4C9,X
00:E672  16  16   STA $05           ; Stored player X is 3712, 100, 280 or 4096 for the four extra entries.
00:E674  16  16   LDA $A4CB,X
00:E677  16  16   STA $08           ; Stored player Y is 512, 864, 384 or 3584. The sequence for index 5 explicitly calls this routine.
00:E679  16  16   PLP
```

### 00:E67B

Distinguish the optional minimum-Y handoff from the initial camera.

```asm
; Source    M   X   Instruction       Interpretation
00:E67B   8   8   PHP
00:E67C   8   8   SEP #$20
00:E67E   8   8   REP #$10
00:E680   8  16   JSR $E690
00:E683   8  16   REP #$20
00:E685  16  16   LDA $A4D9,X       ; Only index 6 among these four differs from its initial Y, with zero stored at record offset $14.
00:E688  16  16   STA $1E6A
00:E68B  16  16   STA $1E78         ; Both minimum words are updated if the teleport path reaches this helper. The opening's special exit must be considered separately.
00:E68E  16  16   PLP
```

### 00:E690

Derive the physical stage 05 row and the four extra records.

```asm
; Source    M   X   Instruction       Interpretation
00:E690   8  16   REP #$20
00:E692  16  16   LDA $1FB4         ; Load the checkpoint and its neighbor. The mask retains only $1FB4.
00:E695  16  16   AND #$00FF
00:E698  16  16   ASL A
00:E699  16  16   STA $0000         ; Store twice the checkpoint in scratch. For 4..7 this is 8, 10, 12 or 14 bytes.
00:E69C  16  16   LDA $1FAD
00:E69F  16  16   AND #$00FF
00:E6A2  16  16   ASL A
00:E6A3  16  16   TAX
00:E6A4  16  16   LDA $A4C5,X       ; Index $000A reads displacement $0048 at $06:A4CF, locating the row at $06:A50D.
00:E6A7  16  16   CLC
00:E6A8  16  16   ADC $0000         ; The row ends before $06:A51D, the next higher list. The four extra entries occupy $06:A515..A51C.
00:E6AB  16  16   TAX
00:E6AC  16  16   LDA $A4C5,X       ; Read relative words $03DD, $03FC, $041B and $043A. Both levels are relative to $06:A4C5, not raw CPU addresses.
00:E6AF  16  16   TAX               ; X now addresses $06:A8A2, $06:A8C1, $06:A8E0 or $06:A8FF when combined with the base.
00:E6B0  16  16   SEP #$20          ; Return with byte A and 16-bit indexes.
00:E6B2   8  16   RTS
```

### 00:F7A9

Cross into the opening actor.

```asm
; Source    M   X   Instruction       Interpretation
00:F7A9   8   8   JSL $02E50F       ; The type $2A stub calls the actor containing the stage 05 checkpoint 6 timer test.
00:F7AD   8   8   RTS
```

### 00:F8B1

Route ordinary respawn markers.

```asm
; Source    M   X   Instruction       Interpretation
00:F8B1   8   8   JSL $01FC64       ; The three stage 05 marker placements are indices 53, 100 and 115 with subtypes 1, 2 and 3.
00:F8B5   8   8   RTS
```

### 00:F8F8

Route the placement coincident with the spawn of record 4.

```asm
; Source    M   X   Instruction       Interpretation
00:F8F8   8   8   JSL $01FD1F       ; Stage 05 placement 49 at (3712,512) has type 2, ID $1A and subtype $04. It reaches the dynamic line handler.
00:F8FC   8   8   RTS
```

### 00:FE30

Route the replacement actor.

```asm
; Source    M   X   Instruction       Interpretation
00:FE30   8   8   JSL $2AD0D4       ; Event $5E reaches a distinct bank $2A state machine.
00:FE34   8   8   RTS
```

### 00:FE54

Route stage 05 placement 50.

```asm
; Source    M   X   Instruction       Interpretation
00:FE54   8   8   JSL $2ADF28       ; The package places event $67 at (3712,2048), below the spawn stored in checkpoint 4.
00:FE58   8   8   RTS
```

### 00:FE68

Route the actor requested after record 7.

```asm
; Source    M   X   Instruction       Interpretation
00:FE68   8   8   JSL $2FF887       ; Event $6B uses a role table in bank $2F.
00:FE6C   8   8   RTS
```

### 01:820B

Call the local write-list interpreter.

```asm
; Source    M   X   Instruction       Interpretation
01:820B  16  16   JSR $820F         ; The long caller supplied a 16-bit Y displacement. The interpreter narrows it after saving P.
01:820E  16  16   RTL
```

### 01:820F

Read the camera write-list address.

```asm
; Source    M   X   Instruction       Interpretation
01:820F  16  16   PHD
01:8210  16  16   PHP
01:8211  16  16   REP #$20
01:8213  16  16   LDA #$0000
01:8216  16  16   TCD               ; Temporarily set D to zero for scratch and indirect access.
01:8217  16  16   SEP #$30
01:8219   8   8   LDA $A423,Y       ; The low pointer byte comes from $06:A423 + Y, where Y is already a byte displacement.
01:821C   8   8   STA $10
01:821E   8   8   LDA $A424,Y       ; Use the following byte as the high address in bank $06.
01:8221   8   8   STA $11
01:8223   8   8   LDY #$00
01:8225   8   8   LDA ($10),Y       ; The record 6 list at $06:A4BF starts with count one. The empty list at $06:A435 starts with zero.
```

### 01:8227

Apply the nonempty camera assignment.

```asm
; Source    M   X   Instruction       Interpretation
01:8227   8   8   BEQ $01:8253      ; Zero terminates the list.
01:8229   8   8   INY
01:822A   8   8   STA $00
01:822C   8   8   LDA ($10),Y
01:822E   8   8   INY
01:822F   8   8   STA $02           ; For offset $10 the transfer width is one byte.
01:8231   8   8   LDA ($10),Y
01:8233   8   8   INY
01:8234   8   8   STA $14           ; Combine the address bytes $99 and $1E in direct-page scratch.
01:8236   8   8   LDA ($10),Y
01:8238   8   8   INY
01:8239   8   8   STA $15
01:823B   8   8   LDX $02
01:823D   8   8   LDA ($10),Y
01:823F   8   8   INY
01:8240   8   8   STA ($14)         ; The only data byte for this entry is $0C, written to $1E99.
01:8242   8   8   DEX
01:8243   8   8   BEQ $01:824D      ; A one-byte transfer immediately reaches the group countdown.
```

### 01:FC9C

Commit the accepted marker's low six bits.

```asm
; Source    M   X   Instruction       Interpretation
01:FC9C   8   8   LDA $0B
01:FC9E   8   8   AND #$3F          ; This is the accepted side of the marker test. Removing both direction bits yields only 1..3 for the three packaged markers.
01:FCA0   8   8   STA $1FB4         ; The marker writes the actual checkpoint byte.
01:FCA3   8   8   JML $00DB4B
```

### 01:FD69

Index the dynamic trigger's forward-crossing table.

```asm
; Source    M   X   Instruction       Interpretation
01:FD69  16   8   STZ $02           ; This is the accepted side of the forward crossing. The handler widened A while retaining byte indexes.
01:FD6B  16   8   LDA $0A
01:FD6D  16   8   SEC
01:FD6E  16   8   SBC #$0015        ; Subtract the first dynamic ID $15. X receives the low byte of the doubled result, $0A for ID $1A.
01:FD71  16   8   ASL A
01:FD72  16   8   TAX
01:FD73  16   8   JSR ($FDA3,X)     ; The entry at $01:FDAD leads to a palette selector. Its SEP changes the register widths.
```

### 01:FDE6

Write the palette selector on the $1A forward crossing.

```asm
; Source    M   X   Instruction       Interpretation
01:FDE6  16   8   SEP #$30          ; Switch to byte widths before masking the subtype.
01:FDE8   8   8   LDA $0B
01:FDEA   8   8   AND #$0F          ; The low nibble of subtype $04 is four.
01:FDEC   8   8   STA $1F1A         ; Write $1F1A, the palette byte. This coordinate match is insufficient evidence for checkpoint 4.
01:FDEF   8   8   JSL $00B1A8       ; Call the palette service.
01:FDF3   8   8   RTS
```

### 02:E50F

Choose initialization or later updates for the opening actor.

```asm
; Source    M   X   Instruction       Interpretation
02:E50F   8   8   LDX $01
02:E511   8   8   BEQ $02:E516      ; A zero lifetime selector enters the setup phase dispatcher.
02:E513   8   8   JMP $E5FF         ; The nonzero lifetime selects the active phase table.
```

### 02:E516

Select the setup phase.

```asm
; Source    M   X   Instruction       Interpretation
02:E516   8   8   LDX $02
02:E518   8   8   JMP ($E51B,X)     ; Offset four leads to the setup routine containing the timer selection at $02:E5CD.
```

### 02:E5CD

Initialize the special actor timers.

```asm
; Source    M   X   Instruction       Interpretation
02:E5CD   8   8   JSR $E813         ; The stage and checkpoint comparison decides whether to seed the timers.
02:E5D0   8   8   BNE $02:E5DC      ; Stage 05 checkpoint 6 keeps the stored inputs instead of clearing both counters.
02:E5D2   8   8   LDA $07
02:E5D4   8   8   STA $1A           ; Copy +$07 to +$1A.
02:E5D6   8   8   LDA $08
02:E5D8   8   8   STA $1B           ; Copy +$08 to +$1B.
02:E5DA   8   8   BRA $02:E5E0
```

### 02:E5DC

Clear the timers in the alternate case.

```asm
; Source    M   X   Instruction       Interpretation
02:E5DC   8   8   STZ $1A           ; The nonmatching branch clears both +$1A and +$1B.
02:E5DE   8   8   STZ $1B
```

### 02:E5FF

Select the later actor phases.

```asm
; Source    M   X   Instruction       Interpretation
02:E5FF   8   8   LDX $02
02:E601   8   8   JMP ($E604,X)     ; Active phase four rechecks the stage and checkpoint before any countdown updates.
```

### 02:E642

Apply the opening-specific timer bypass.

```asm
; Source    M   X   Instruction       Interpretation
02:E642   8   8   JSR $E813
02:E645   8   8   BEQ $02:E663      ; Stage 05 checkpoint 6 jumps directly to the $1F38 test. The ordinary countdown decrements are bypassed.
02:E647   8   8   STZ $0000
02:E64A   8   8   LDA $1A
02:E64C   8   8   BEQ $02:E653
02:E64E   8   8   INC $0000
02:E651   8   8   DEC $1A           ; A nonzero first timer is decremented only on the other route.
02:E653   8   8   LDA $1B
02:E655   8   8   BEQ $02:E65C
02:E657   8   8   INC $0000
02:E65A   8   8   DEC $1B           ; Handle the second timer in the same way.
02:E65C   8   8   LDA $0000
02:E65F   8   8   CMP #$01
02:E661   8   8   BNE $02:E6B2      ; The alternate path takes a separate exit unless exactly one timer was nonzero.
```

### 02:E7CB

Acquire a small effect slot for the opening.

```asm
; Source    M   X   Instruction       Interpretation
02:E7CB   8   8   JSL $00DA97       ; The allocator returns with byte A and 16-bit indexes. Z indicates success.
```

### 02:E7CF

Publish type $2A and pass the two timing inputs.

```asm
; Source    M   X   Instruction       Interpretation
02:E7CF   8  16   BNE $02:E80B      ; On allocation failure skip actor setup but still execute the common exit.
02:E7D1   8  16   INC $0000,X
02:E7D4   8  16   LDA #$2A
02:E7D6   8  16   STA $000A,X       ; Write type $2A at slot offset $0A.
02:E7D9   8  16   STA $1F4F
02:E7DC   8  16   LDA $00C1
02:E7DF   8  16   STA $7FCD4B
02:E7E3   8  16   LDA #$04
02:E7E5   8  16   TRB $00C1
02:E7E8   8  16   LDA #$80
02:E7EA   8  16   TSB $1F3F         ; Set the shared in-progress bit.
02:E7ED   8  16   LDA $0000
02:E7F0   8  16   STA $0004,X
02:E7F3   8  16   LDA $0002
02:E7F6   8  16   STA $0005,X
02:E7F9   8  16   LDA $0004
02:E7FC   8  16   STA $0007,X       ; Copy the $80 input into +$07.
02:E7FF   8  16   LDA $0006
02:E802   8  16   STA $0008,X       ; Copy the $1C input into +$08.
02:E805   8  16   LDA $0008
02:E808   8  16   STA $0006,X       ; Write the opening parameter $0F at +$06.
02:E80B   8  16   SEP #$10          ; Restore byte indexes on both exits.
02:E80D   8   8   LDA #$01
02:E80F   8   8   TRB $1F3F
02:E812   8   8   RTL
```

### 02:E813

Recognize stage zero and the stage 05 opening case.

```asm
; Source    M   X   Instruction       Interpretation
02:E813   8   8   LDA $1FAD
02:E816   8   8   BEQ $02:E821      ; Stage zero returns with Z set immediately.
02:E818   8   8   CMP #$05
02:E81A   8   8   BNE $02:E821      ; Any nonzero stage other than five returns with Z clear.
02:E81C   8   8   LDA $1FB4
02:E81F   8   8   CMP #$06          ; For stage five, only checkpoint six returns with Z set.
02:E821   8   8   RTS
```

### 08:952D

Check the special player setup for stage 05.

```asm
; Source    M   X   Instruction       Interpretation
08:952D   8   8   LDA $1FAD
08:9530   8   8   CMP #$05
08:9532   8   8   BNE $08:954C      ; Other stages bypass these local checkpoint tests.
08:9534   8   8   LDA $1FB4
08:9537   8   8   CMP #$06
08:9539   8   8   BNE $08:953E      ; A value other than six continues to the check for five.
08:953B   8   8   JMP $BA86         ; Checkpoint 6 exits through the state $18 helper, bypassing the ordinary player initialization tail here.
```

### 08:953E

Recognize checkpoint 5 in the player setup path.

```asm
; Source    M   X   Instruction       Interpretation
08:953E   8   8   CMP #$05          ; A still contains the checkpoint byte loaded at $08:9534.
08:9540   8   8   BNE $08:954C      ; Only five runs both following requests on this stage.
08:9542   8   8   LDA #$60
08:9544   8   8   JSR $C664         ; Submit $60 to the state helper.
08:9547   8   8   LDA #$52
08:9549   8   8   JSR $C65A         ; Submit $52 to the second helper before rejoining the common tail.
```

### 08:BA86

Take the alternate player exit for checkpoint 6.

```asm
; Source    M   X   Instruction       Interpretation
08:BA86   8   8   SEP #$30          ; Force both widths to eight bits.
08:BA88   8   8   LDA #$18
08:BA8A   8   8   JSR $C664         ; Pass $18 to the player state helper, then return.
08:BA8D   8   8   RTS
```

### 2A:C07D

Mark shared defeat complete.

```asm
; Source    M   X   Instruction       Interpretation
2A:C07D   8   8   LDA #$FF
2A:C07F   8   8   STA $33           ; The common final countdown writes $FF to the flag tested by actor $67.
2A:C081   8   8   RTL
```

### 2A:D0D4

Select actor $5E's lifetime state.

```asm
; Source    M   X   Instruction       Interpretation
2A:D0D4   8   8   LDX $01
2A:D0D6   8   8   JSR ($D0DD,X)     ; Offset four reaches the phase table containing a verified writer of variant five.
2A:D0D9   8   8   JSR $DCC7
2A:D0DC   8   8   RTL
```

### 2A:D674

Select the terminal phases of actor $5E.

```asm
; Source    M   X   Instruction       Interpretation
2A:D674   8   8   LDA #$7F
2A:D676   8   8   STA $1F4F
2A:D679   8   8   LDX $02
2A:D67B   8   8   JSR ($D6A8,X)     ; Offsets $20 and $22 address consecutive words at $2A:D6C8 and $2A:D6CA.
```

### 2A:D8C9

Arm the actor's final countdown.

```asm
; Source    M   X   Instruction       Interpretation
2A:D8C9   8   8   LDA $0058
2A:D8CC   8   8   CMP #$04
2A:D8CE   8   8   BNE $2A:D8D8      ; Remain in the same phase while $0058 differs from four.
2A:D8D0   8   8   LDA #$3F
2A:D8D2   8   8   STA $39           ; Seed 63 calls in +$39.
2A:D8D4   8   8   INC $02
2A:D8D6   8   8   INC $02           ; The second increment advances the byte offset from $20 to $22.
2A:D8D8   8   8   RTS
```

### 2A:D8D9

Publish progression variant five on countdown expiry.

```asm
; Source    M   X   Instruction       Interpretation
2A:D8D9   8   8   DEC $39
2A:D8DB   8   8   BNE $2A:D8E9      ; A nonzero remainder bypasses the progression stores.
2A:D8DD   8   8   INC $1F36         ; Increment the shared completion byte first.
2A:D8E0   8   8   LDA #$05
2A:D8E2   8   8   STA $1FAE         ; Store five to $1FAE. The later comparison at $00:9A6A uses it to choose mode six, whose first setup writes checkpoint seven.
2A:D8E5   8   8   INC $02
2A:D8E7   8   8   INC $02           ; Advance the local phase a total of two bytes.
2A:D8E9   8   8   RTS
```

### 2A:DF28

Dispatch actor $67 by lifetime offset.

```asm
; Source    M   X   Instruction       Interpretation
2A:DF28   8   8   LDX $01
2A:DF2A   8   8   JMP ($DF2D,X)     ; Offsets zero, four and six lead to initialization, the defeat poll and the replacement sequence.
```

### 2A:DF35

Select actor $67's first action.

```asm
; Source    M   X   Instruction       Interpretation
2A:DF35   8   8   LDX $02
2A:DF37   8   8   JMP ($DF3A,X)     ; Offset zero reaches the selector change independently of a checkpoint load.
```

### 2A:DF44

Distinguish an object selector match from a checkpoint assignment.

```asm
; Source    M   X   Instruction       Interpretation
2A:DF44   8   8   LDA $03
2A:DF46   8   8   BNE $2A:DF57      ; A nonzero setup byte skips the initial selector request.
2A:DF48   8   8   JSL $08DCDD
2A:DF4C   8   8   LDA #$0F
2A:DF4E   8   8   STA $1F18         ; Write $0F to the object selector, the same value as record 4 byte zero. The destination is $1F18, not the checkpoint byte.
2A:DF51   8   8   INC $03
2A:DF53   8   8   JML $00AD18       ; Tail-call the object-loading service.
```

### 2A:E54E

Wait for the shared defeat completion flag.

```asm
; Source    M   X   Instruction       Interpretation
2A:E54E   8   8   LDA $33
2A:E550   8   8   BMI $2A:E556      ; Only a negative completion byte branches to the replacement sequence.
2A:E552   8   8   JML $2ABFCB       ; Otherwise continue the shared defeat service.
```

### 2A:E556

Prepare actor $67's replacement phase.

```asm
; Source    M   X   Instruction       Interpretation
2A:E556   8   8   STZ $1F1D
2A:E559   8   8   LDX #$20
2A:E55B   8   8   LDY #$1C
2A:E55D   8   8   JSL $018000
2A:E561   8   8   LDA #$06
2A:E563   8   8   STA $01           ; Select lifetime offset six after the shared completion flag becomes negative.
2A:E565   8   8   STZ $02           ; Reset the nested phase before the replacement request.
2A:E567   8   8   RTL
```

### 2A:E568

Request the incoming actor's object selector.

```asm
; Source    M   X   Instruction       Interpretation
2A:E568   8   8   LDA $02
2A:E56A   8   8   BNE $2A:E57B      ; The first visit issues the request. Subsequent visits test the outstanding load.
2A:E56C   8   8   JSL $08DCDD
2A:E570   8   8   LDA #$0E
2A:E572   8   8   STA $1F18         ; Set object selector $0E, again without writing the checkpoint byte.
2A:E575   8   8   INC $02           ; Mark the request as submitted before tail-calling the loader.
2A:E577   8   8   JML $00AD18
```

### 2A:E57B

Wait for the outstanding load before allocation.

```asm
; Source    M   X   Instruction       Interpretation
2A:E57B   8   8   LDA $0040
2A:E57E   8   8   BNE $2A:E567      ; A nonzero load flag returns immediately through $2A:E567.
2A:E580   8   8   JSL $00DAE5       ; Acquire a 64-byte actor slot. The result uses X16.
```

### 2A:E584

Replace actor $67 with $5E if allocation succeeds.

```asm
; Source    M   X   Instruction       Interpretation
2A:E584   8  16   BNE $2A:E59C      ; A failed search skips creation and still takes the retiring exit.
2A:E586   8  16   INC $0000,X
2A:E589   8  16   LDA #$5E
2A:E58B   8  16   STA $000A,X       ; Select event $5E in the activated slot.
2A:E58E   8  16   REP #$20
2A:E590  16  16   LDA #$0E80
2A:E593  16  16   STA $0005,X       ; Set integer X to $0E80, or 3712.
2A:E596  16  16   LDA #$0D80
2A:E599  16  16   STA $0008,X       ; Set integer Y to $0D80, or 3456.
2A:E59C  16  16   SEP #$30
2A:E59E   8   8   JML $00DB5C       ; Retire the producer on either outcome.
```

### 2A:F4CE

Prepare the opening's actor request.

```asm
; Source    M   X   Instruction       Interpretation
2A:F4CE   8   8   STA $0008         ; Save the caller's $0F parameter in absolute scratch.
2A:F4D1   8   8   LDA #$7F
2A:F4D3   8   8   STA $0000
2A:F4D6   8   8   LDA #$C4
2A:F4D8   8   8   STA $0002
2A:F4DB   8   8   LDA #$80
2A:F4DD   8   8   STA $0004         ; Pass $80 as one timing input.
2A:F4E0   8   8   LDA #$1C
2A:F4E2   8   8   STA $0006         ; Pass $1C as the second timing input.
2A:F4E5   8   8   JML $02E7CB       ; Tail-call the allocator wrapper.
```

### 2F:F887

Select the requested actor role.

```asm
; Source    M   X   Instruction       Interpretation
2F:F887   8   8   LDX $0B
2F:F889   8   8   JMP ($F88C,X)     ; The zero role supplied after checkpoint 7 selects the first bank-local word.
```

## Sources

- `docs/parity/native-checkpoints/README.md`
- `docs/parity/native-code/x2/x2-checkpoint-loader.md`
- `docs/parity/native-code/x2/x2-stage-select.md`
- `docs/parity/native-code/x2/x2-dynamic-trigger.md`
- `docs/parity/native-code/x2/x2-magna-centipede.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-stage-variants.md`
- `docs/bosses/review/X2-MagnaCentipede.md`
- `tools/parity/native_checkpoints.py`
- `XSharp.LevelSandbox/Assets/Levels/X2/05.xlevel`

## Open questions

- No confirmed stage 05 producer for checkpoint 4. The four immediate byte stores of 4 to $1FB4 at $00:89B3, $00:9BF9, $00:A220 and $00:A56F have stage 0, 3, 3 and 7 respectively. This search does not exclude copied or indirect state. No controlled observation of stage 05 with index 4 was made.
- The default 05.xlevel has one checkpoint list and no alternate list or variant layout file. Its 119 native placements include no type 2 event $02 or type 0 event $0D. The reviewed stage-select variant does not by itself prove that another checkpoint package exists.
- The actor path is conditional. Event $67 must be admitted and finish its defeat sequence, a slot must exist for $5E, and that actor must reach its terminal phases. Those conditions and the subsequent transition to the main dispatch were not replayed.
- The stored player coordinates for 4, 6 and 7 describe what the coordinate loader would read. Only the illustrated index 5 camera handoff explicitly calls it. The opening branch for 6 selects a different player state. Do not assume the ordinary teleport minimum-Y handoff runs in every script.
- Addresses use the low LoROM mirrors and DBR $06 as in the loader audit. Static decoding and package comparisons do not establish presentation, runtime timing, save and restore behavior or equivalent XSharp scene support.
