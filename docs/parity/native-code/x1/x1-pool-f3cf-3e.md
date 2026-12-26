# X1 — Sigma-linked effect $3E follows the owner until a scripted release

In 1,147 default X1 stage rows, none use type 1 ID $3E. The related type 3 ID $65 row is [12,1,3,101,0,128,176] at $85:A576. BaseEngine maps this selector to JediSigma. Its controller requests a 32-byte effect, installs reciprocal slot links and later writes phase 4 through the saved pointer. Until then the effect tracks integer owner coordinates even across failed presentation. Once released it shifts 32 pixels right, moves right and up by half a pixel each update, and tests for retirement on odd ticks only. The XSharp cape is the closest source counterpart. JediSigmaCape.OnSpawn uses facing-dependent placement, Y offset -1, horizontal speed magnitude 1 and Y speed -0.25. JediSigma explicitly kills the cape at counter 110. These are concrete implementation differences for a future trace.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Effect slot | +$00 | 1 | Status 1 on creation. The restricted pass only runs negative statuses and may resubmit positive ones. | `88:C451`, `80:D363`, `80:D388`, `82:839A` |
| Effect slot | +$01 | 1 | Even phase offset. Initial 0 becomes 2 locally. The owner writes 4 indirectly. | `88:EB44`, `88:EB51`, `88:C643`, `82:839A` |
| Effect slot | +$02 | 1 | Nonzero prevents repeated departure setup. Cleared by retirement. | `88:EB78`, `88:EB7C`, `82:839C` |
| Effect slot | +$04 | 3 | X fraction followed by the integer word at +$05. The owner copy skips the fraction. | `88:EB6D`, `88:EB98`, `82:820D`, `82:8211`, `82:821E` |
| Effect slot | +$07 | 3 | Y fraction followed by the integer word at +$08. Departure preserves the previous Y until integration. | `88:EB72`, `82:8223`, `82:8227`, `82:823A` |
| Effect slot | +$0A | 1 | Small-effect selector $3E in directory $80:F3CF. | `88:C456`, `80:D36B`, `80:D392` |
| Effect slot | +$0C | 2 | Owner low-memory address. Loaded in word X with no slot validation. | `88:C45E`, `88:EB68`, `88:EB6A`, `88:EB6F` |
| Effect slot | +$0E | 1 | Presentation status. Accepted $81, rejected zero. The normal pass clears bit 7 before dispatch. | `80:D369`, `82:80D6`, `82:80DD`, `88:EBB1` |
| Effect slot | +$11 | 1 | Flags change from $2B to $2A. | `88:EB59`, `88:EB84` |
| Effect slot | +$12 | 1 | Presentation table byte offset 2, retained on departure. | `88:EB53`, `82:80E1` |
| Effect slot | +$16 | 1 | Local selection family changes from $A1 to $A2. | `88:EB5D`, `88:EB88` |
| Effect slot | +$18 | 1 | Placement byte switches from zero to $40. | `88:EB55`, `88:EB80` |
| Effect slot | +$1A | 2 | Signed horizontal 8.8 velocity $0080, added. | `88:EB9D`, `82:820F` |
| Effect slot | +$1C | 2 | Signed upward 8.8 velocity $0080, subtracted. | `88:EB9F`, `82:8225` |
| Owner slot | +$01 | 1 | Parent phase offset. Creation at 2, shared wait at 6, release in 8. | `88:C3B2`, `88:C3D9`, `88:C47D`, `88:C55F`, `88:C587` |
| Owner slot | +$02 | 1 | Secondary byte indexes different word tables in phases 2, 4 and 8. | `88:C3F7`, `88:C48B`, `88:C58C`, `88:C647` |
| Owner slot | +$05 | 2 | Integer X = 208 overrides the placement X before following starts. | `88:C469`, `88:EB6A` |
| Owner slot | +$08 | 2 | Integer Y copied by the effect, modified by both descent sequences. | `88:C464`, `88:C4B9`, `88:C4EC`, `88:C5C6`, `88:C5F5`, `88:EB6F` |
| Owner slot | +$0C | 2 | Small-effect address. The only write through this link in the reviewed owner path selects child phase 4. | `88:C459`, `88:C63F`, `88:C641`, `88:C643` |
| Owner slot | +$1C | 2 | Vertical velocity. $F000 descends by 16 and $1000 ascends by 16. | `88:C4C0`, `88:C549`, `88:C5CD`, `82:8263` |
| Owner slot | +$20 | 2 | Address of the separate $40-byte enemy $26. | `88:C4B4`, `88:C4EE`, `88:C52A` |
| Owner slot | +$33 | 1 | Delay byte decremented before testing for zero. A failed effect allocation reloads 1. | `88:C40F`, `88:C425`, `88:C438`, `88:C447`, `88:C488`, `88:C542`, `88:C583`, `88:C5B0` |
| Owner slot | +$37 | 1 | Initial interval length 12. Count down through 1 on both descents. | `88:C4C6`, `88:C4DA`, `88:C5D3`, `88:C5E1` |
| Owner slot | +$38 | 1 | Remaining steps in the present interval. Zero selects rewind or completion. | `88:C4C8`, `88:C522`, `88:C5D5`, `88:C5D8`, `88:C622` |
| WRAM | $0B9C | 1 | Bit 0 controls departure presentation and the owner count. | `88:EBA7`, `88:C667` |
| WRAM | $0BB0 | 2 | Player integer Y gate to start the owner sequence. | `88:C3CD` |
| WRAM | $1E4D | 2 | Horizontal camera origin for presentation. | `82:80B9` |
| WRAM | $1E50 | 2 | Vertical camera origin for presentation and initial zero check. | `88:C406`, `82:80C8` |
| WRAM | $1F0E | 2 | Owner address published just before requesting detachment. | `88:C639`, `88:C63A` |
| WRAM | $1F2C | 1 | Sign bit holds each owner window gate closed. | `88:C53B`, `88:C62C` |
| WRAM | $1F3F | 1 | Owner sets 1 and waits for zero. Enemy $26 sees nonzero as the trigger. | `88:C565`, `88:C570`, `82:C89A`, `82:D0DF` |
| WRAM | $00E9 | 1 | Count for the 32 effect-group words at $09A0. | `82:8120`, `82:812C`, `82:8131` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F44B` | `81 F5` | `80` | `80:F581` | `80:D36F` | The $F3CF directory word at displacement $7C selects the bridge used by both passes. |
| `88:EB49` | `4F EB` | `88` | `88:EB4F` | `88:EB46` | Offset $00 initializes the attached configuration. |
| `88:EB4B` | `66 EB` | `88` | `88:EB66` | `88:EB46` | Offset $02 copies the owner position. |
| `88:EB4D` | `78 EB` | `88` | `88:EB78` | `88:EB46` | Offset $04 performs one-time separation and independent movement. |
| `80:F9BD` | `C0 FB` | `80` | `80:FBC0` | `80:D55A` | Enemy ID $65 has its own bank $80 bridge. |
| `88:C3B7` | `CB C3` | `88` | `88:C3CB` | `88:C3B4` | Offset $00 waits for player Y. |
| `88:C3B9` | `F7 C3` | `88` | `88:C3F7` | `88:C3B4` | Offset $02 gates creation on camera and timers. |
| `88:C3BB` | `8B C4` | `88` | `88:C48B` | `88:C3B4` | Offset $04 coordinates a second enemy and the linked effect. |
| `88:C3BD` | `70 C5` | `88` | `88:C570` | `88:C3B4` | Offset $06 waits for the shared sequence flag to clear. |
| `88:C3BF` | `8C C5` | `88` | `88:C58C` | `88:C3B4` | Offset $08 continues the scripted sequence. |
| `88:C3C1` | `C0 C6` | `88` | `88:C6C0` | `88:C3B4` | Offset $0A selects a later parent phase. |
| `88:C3C3` | `36 CA` | `88` | `88:CA36` | `88:C3B4` | Offset $0C selects a later parent phase. |
| `88:C3C5` | `D1 CA` | `88` | `88:CAD1` | `88:C3B4` | Offset $0E selects a later parent phase. |
| `88:C3C7` | `C6 CB` | `88` | `88:CBC6` | `88:C3B4` | Offset $10 selects a later parent phase. |
| `88:C3C9` | `30 CD` | `88` | `88:CD30` | `88:C3B4` | Offset $12 selects a later parent phase. |
| `88:C3FC` | `04 C4` | `88` | `88:C404` | `88:C3F9` | Offset $00 waits for a zero camera word. |
| `88:C3FE` | `19 C4` | `88` | `88:C419` | `88:C3F9` | Offset $02 delays the first service request. |
| `88:C400` | `2C C4` | `88` | `88:C42C` | `88:C3F9` | Offset $04 delays the second service request. |
| `88:C402` | `47 C4` | `88` | `88:C447` | `88:C3F9` | Offset $06 waits for allocation. |
| `88:C591` | `9F C5` | `88` | `88:C59F` | `88:C58E` | Offset $00 waits 120 parent updates. |
| `88:C593` | `B9 C5` | `88` | `88:C5B9` | `88:C58E` | Offset $02 waits 20 more, then sets the vertical sequence. |
| `88:C595` | `D8 C5` | `88` | `88:C5D8` | `88:C58E` | Offset $04 steps through decreasing intervals. |
| `88:C597` | `2C C6` | `88` | `88:C62C` | `88:C58E` | Offset $06 requests separation when the global gate opens. |
| `88:C599` | `4D C6` | `88` | `88:C64D` | `88:C58E` | Offset $08 advances the owner independently. |
| `88:C59B` | `67 C6` | `88` | `88:C667` | `88:C58E` | Offset $0A gates the owner counter on tick parity. |
| `88:C59D` | `8E C6` | `88` | `88:C68E` | `88:C58E` | Offset $0C delays transition to parent phase $0A. |
| `88:C490` | `98 C4` | `88` | `88:C498` | `88:C48D` | Offset $00 allocates a different enemy. |
| `88:C492` | `CF C4` | `88` | `88:C4CF` | `88:C48D` | Offset $02 moves the pair. |
| `88:C494` | `3B C5` | `88` | `88:C53B` | `88:C48D` | Offset $04 waits for the first window. |
| `88:C496` | `55 C5` | `88` | `88:C555` | `88:C48D` | Offset $06 raises the owner. |
| `80:F93F` | `85 FA` | `80` | `80:FA85` | `80:D55A` | Enemy $26 uses displacement $4C in the enemy directory. |
| `82:C838` | `40 C8` | `82` | `82:C840` | `82:C835` | Offset $00 starts a delayed setup. |
| `82:C83A` | `8B C8` | `82` | `82:C88B` | `82:C835` | Offset $02 handles the shared signal. |
| `82:C83C` | `0C C9` | `82` | `82:C90C` | `82:C835` | Offset $04 selects a later enemy phase. |
| `82:C83E` | `36 D0` | `82` | `82:D036` | `82:C835` | Offset $06 selects a later enemy phase. |
| `82:C894` | `9A C8` | `82` | `82:C89A` | `82:C88D` | Offset $00 listens for the shared signal. |
| `82:C896` | `B4 C8` | `82` | `82:C8B4` | `82:C88D` | Offset $02 selects the second subroutine. |
| `82:C898` | `D4 C8` | `82` | `82:C8D4` | `82:C88D` | Offset $04 selects the third subroutine. |
| `82:80EC` | `20 81` | `82` | `82:8120` | `82:80E7` | Group 2 appends to $09A0. |
| `82:80EE` | `35 81` | `82` | `82:8135` | `82:80E7` | Group 4 appends to $09E0. |
| `82:D043` | `47 D0` | `82` | `82:D047` | `82:D038` | Offset $00 waits before the final movement. |
| `82:D045` | `6D D0` | `82` | `82:D06D` | `82:D038` | Offset $02 eventually releases the owner wait. |
| `80:D3A0` | `B4 80 82` | encoded | `82:80B4` | `80:D39F` | Resubmit the saved position without advancing the state machine. |
| `80:F582` | `44 EB 88` | encoded | `88:EB44` | `80:F581` | Long-call the bank $88 controller. D stays at the small-effect slot. The RTS is width independent. |
| `88:EB62` | `07 8F 84` | encoded | `84:8F07` | `88:EB61` | Initialize selection 1 and return. No parent read or motion occurs in phase zero. |
| `88:EB75` | `B4 80 82` | encoded | `82:80B4` | `88:EB74` | Tail-call presentation. No check of the submission result occurs here, so a missed viewport test does not release the attachment. |
| `88:EB8D` | `07 8F 84` | encoded | `84:8F07` | `88:EB8C` | Initialize selection 0. |
| `88:EBA4` | `0A 82 82` | encoded | `82:820A` | `88:EBA3` | Integrate immediately and on every subsequent visit. X gains half a pixel, Y loses half a pixel. No gravity update is called. |
| `88:EBAE` | `B4 80 82` | encoded | `82:80B4` | `88:EBAD` | Submit on odd ticks. |
| `88:EBB6` | `98 83 82` | encoded | `82:8398` | `88:EBB5` | Release directly on failed viewport test. Queue capacity does not control this branch. |
| `88:C44C` | `D3 82 82` | encoded | `82:82D3` | `88:C44B` | The shared allocator searches the $1928 pool in $20-byte steps. Z set means success. The result address is in word X. |
| `88:C46E` | `7D 82 82` | encoded | `82:827D` | `88:C46D` | Run shared enemy setup after installing the links. |
| `88:C478` | `07 8F 84` | encoded | `84:8F07` | `88:C477` | Initialize the parent selection. |
| `88:C484` | `A2 87 80` | encoded | `80:87A2` | `88:C483` | Submit the shared command, then return. |
| `80:FBC1` | `B2 C3 88` | encoded | `88:C3B2` | `80:FBC0` | Long-call the parent with D at the enemy record. The outer near return consumes the original dispatcher return address. |
| `88:C3DC` | `85 9F 84` | encoded | `84:9F85` | `88:C3DB` | Invoke scene setup before clearing two global words. |
| `88:C3EE` | `7F 88 80` | encoded | `80:887F` | `88:C3ED` | Issue the shared $F6 request with Y = 3. |
| `88:C420` | `00 80 84` | encoded | `84:8000` | `88:C41F` | Call with A = 0. |
| `88:C433` | `00 80 84` | encoded | `84:8000` | `88:C432` | Call with A = 1. |
| `88:C43F` | `AD 9F 84` | encoded | `84:9FAD` | `88:C43E` | Invoke shared scene preparation. |
| `88:C443` | `41 A0 84` | encoded | `84:A041` | `88:C442` | Complete preparation before returning. |
| `88:C5AB` | `87 B0 80` | encoded | `80:B087` | `88:C5AA` | Call the shared sequence service. |
| `88:C5B5` | `A2 87 80` | encoded | `80:87A2` | `88:C5B4` | Issue command $23. |
| `88:C5FA` | `B4 80 82` | encoded | `82:80B4` | `88:C5F9` | Submit the parent without another motion step. |
| `88:C617` | `4A F7 83` | encoded | `83:F74A` | `88:C616` | Invoke the shared window service. |
| `88:C61F` | `B4 80 82` | encoded | `82:80B4` | `88:C61E` | Tail-submit the owner. |
| `88:C625` | `5D 82 82` | encoded | `82:825D` | `88:C624` | Advance parent Y by 16. Across all intervals the rewinds remove 66 steps, so integer Y goes from -18 to 174. |
| `88:C629` | `B4 80 82` | encoded | `82:80B4` | `88:C628` | Submit the owner. |
| `88:C634` | `07 8F 84` | encoded | `84:8F07` | `88:C633` | Select parent sequence 2 before the child write. |
| `88:C64A` | `B4 80 82` | encoded | `82:80B4` | `88:C649` | Submit the owner regardless of the gate. |
| `88:C64E` | `EA 8E 84` | encoded | `84:8EEA` | `88:C64D` | Advance the owner selection. |
| `88:C65A` | `CD 88 80` | encoded | `80:88CD` | `88:C659` | Other positive values invoke the shared $A2 request. |
| `88:C664` | `B4 80 82` | encoded | `82:80B4` | `88:C663` | The owner does not consult child status. |
| `88:C670` | `CD 88 80` | encoded | `80:88CD` | `88:C66F` | Issue the $0C request. |
| `88:C68B` | `B4 80 82` | encoded | `82:80B4` | `88:C68A` | Submit the owner. |
| `88:C695` | `A2 87 80` | encoded | `80:87A2` | `88:C694` | Issue command $2A. |
| `88:C69B` | `07 8F 84` | encoded | `84:8F07` | `88:C69A` | Choose parent selection 3. |
| `88:C6B9` | `FE 9F 84` | encoded | `84:9FFE` | `88:C6B8` | Invoke the shared transition. |
| `88:C6BD` | `B4 80 82` | encoded | `82:80B4` | `88:C6BC` | Return via owner submission. |
| `88:C499` | `21 83 82` | encoded | `82:8321` | `88:C498` | Search the $40-byte enemy pool and return a word index. |
| `88:C4FA` | `B4 80 82` | encoded | `82:80B4` | `88:C4F9` | Submit the owner. |
| `88:C51B` | `4A F7 83` | encoded | `83:F74A` | `88:C51A` | Invoke the shared window service. |
| `88:C51F` | `B4 80 82` | encoded | `82:80B4` | `88:C51E` | Submit the owner. |
| `88:C525` | `5D 82 82` | encoded | `82:825D` | `88:C524` | Subtract signed vertical velocity. |
| `88:C538` | `B4 80 82` | encoded | `82:80B4` | `88:C537` | Submit the owner. |
| `88:C552` | `B4 80 82` | encoded | `82:80B4` | `88:C551` | Submit the owner. |
| `88:C556` | `5D 82 82` | encoded | `82:825D` | `88:C555` | Each of 14 steps reduces integer Y by 16, from 174 to -50. |
| `88:C569` | `FE 9F 84` | encoded | `84:9FFE` | `88:C568` | Invoke the shared transition. |
| `88:C56D` | `B4 80 82` | encoded | `82:80B4` | `88:C56C` | Submit the owner. |
| `88:C57A` | `7F 88 80` | encoded | `80:887F` | `88:C579` | Issue the same $F6 request as on entry. |
| `88:C57E` | `41 A0 84` | encoded | `84:A041` | `88:C57D` | Repeat setup. |
| `80:FA86` | `33 C8 82` | encoded | `82:C833` | `80:FA85` | Call the controller of the slot at owner +$20. |
| `82:C891` | `B4 80` | `82` | `82:80B4` | `82:C890` | Return through presentation. |
| `82:C8A0` | `E6 9F 84` | encoded | `84:9FE6` | `82:C89F` | Invoke scene control. |
| `82:C8AA` | `07 8F 84` | encoded | `84:8F07` | `82:C8A9` | Initialize selection 5. |
| `82:C8B0` | `A2 88 80` | encoded | `80:88A2` | `82:C8AF` | Issue the $7E request. |
| `82:C850` | `7D 82 82` | encoded | `82:827D` | `82:C84F` | Shared setup selects phase 2. |
| `82:C887` | `07 8F 84` | encoded | `84:8F07` | `82:C886` | Initialize selection zero. |
| `82:D040` | `B4 80` | `82` | `82:80B4` | `82:D03F` | Trace enemy $26 phase 6. |
| `82:D052` | `6C D0` | `82` | `82:D06C` | `82:D051` | Test the delay before decrementing. |
| `82:D060` | `07 8F 84` | encoded | `84:8F07` | `82:D05F` | Select index 7. |
| `82:D064` | `88 D1` | `82` | `82:D188` | `82:D063` | Invoke local setup. |
| `82:D06E` | `EA 8E 84` | encoded | `84:8EEA` | `82:D06D` | Wait for a contact bit. |
| `82:D076` | `E8 81 82` | encoded | `82:81E8` | `82:D075` | Wait for a contact bit. |
| `82:D07A` | `BE 91 84` | encoded | `84:91BE` | `82:D079` | Wait for a contact bit. |
| `82:D093` | `9E D0` | `82` | `82:D09E` | `82:D092` | Wait for a contact bit. |
| `82:D0A5` | `51 D1` | `82` | `82:D151` | `82:D0A4` | Trace the concrete write that releases the parent. |
| `82:D0CC` | `C6 A4 84` | encoded | `84:A4C6` | `82:D0CB` | Call the shared service with signed bounds. |
| `82:D0DA` | `FE 9F 84` | encoded | `84:9FFE` | `82:D0D9` | Trace the concrete write that releases the parent. |
| `82:D0E3` | `98 83 82` | encoded | `82:8398` | `82:D0E2` | Release enemy $26. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D35B

Traverse the normal small-effect pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20          ; REP and SEP establish the operand widths before the record tests.
80:D35D  16   8   LDA #$1928
80:D360  16   8   TCD               ; First direct-page record is $1928.
80:D361  16   8   SEP #$30
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip status zero.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear the previous presentation bit.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Multiply ID $3E by two for byte offset $7C.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Call the bridge through a bank $80 directory word.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Use a 32-byte stride.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; The last of 31 records begins at $1CE8.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Select handlers for the restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Skip status zero.
80:D38C   8   8   BPL $80:D39B      ; Status 1 takes the presentation-only path. A negative status invokes the controller.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear bit 7 before the alternate call site.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Index the same directory by the local ID.
80:D399   8   8   BRA $80:D3A3      ; Advance to the next slot.
```

### 80:D39B

Allow resubmission during restricted processing.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Skip a nonnegative presentation flag.
80:D39F   8   8   JSL $8280B4       ; Resubmit the saved position without advancing the state machine.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Continue in ascending slot order.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F581

Enter effect $3E.

```asm
; Source    M   X   Instruction       Interpretation
80:F581   8   8   JSL $88EB44       ; Long-call the bank $88 controller. D stays at the small-effect slot. The RTS is width independent.
80:F585   8   8   RTS
```

### 88:EB44

Dispatch by the effect phase.

```asm
; Source    M   X   Instruction       Interpretation
88:EB44   8   8   LDX $01           ; Read an even offset using byte indexes.
88:EB46   8   8   JMP ($EB49,X)     ; Jump through three little-endian words in program bank $88. There is no local range check.
```

### 88:EB4F

Initialize the attachment without moving or submitting.

```asm
; Source    M   X   Instruction       Interpretation
88:EB4F   8   8   LDA #$02
88:EB51   8   8   STA $01           ; Switch to phase 2.
88:EB53   8   8   STA $12           ; Set the presentation group to 2.
88:EB55   8   8   STZ $18           ; Clear the placement byte.
88:EB57   8   8   LDA #$2B
88:EB59   8   8   STA $11           ; Set local flags to $2B.
88:EB5B   8   8   LDA #$A1
88:EB5D   8   8   STA $16           ; Select local family $A1.
88:EB5F   8   8   LDA #$01
88:EB61   8   8   JSL $848F07       ; Initialize selection 1 and return. No parent read or motion occurs in phase zero.
88:EB65   8   8   RTL
```

### 88:EB66

Track the linked enemy at integer precision.

```asm
; Source    M   X   Instruction       Interpretation
88:EB66   8   8   REP #$30
88:EB68  16  16   LDX $0C           ; Use the reciprocal owner address as a 16-bit slot pointer. No identity check is present.
88:EB6A  16  16   LDA $0005,X
88:EB6D  16  16   STA $05           ; Copy the current parent integer X.
88:EB6F  16  16   LDA $0008,X
88:EB72  16  16   STA $08           ; Copy the current parent integer Y. Neither low fractional byte is changed.
88:EB74  16  16   JML $8280B4       ; Tail-call presentation. No check of the submission result occurs here, so a missed viewport test does not release the attachment.
```

### 88:EB78

Separate once, move every update and retire on eligible odd ticks.

```asm
; Source    M   X   Instruction       Interpretation
88:EB78   8   8   LDA $02
88:EB7A   8   8   BNE $88:EBA3      ; If the local entry byte is already nonzero skip all initial offset and velocity writes.
88:EB7C   8   8   INC $02           ; Mark the departure initialized.
88:EB7E   8   8   LDA #$40
88:EB80   8   8   STA $18           ; Set placement byte $40.
88:EB82   8   8   LDA #$2A
88:EB84   8   8   STA $11           ; Use flags $2A.
88:EB86   8   8   LDA #$A2
88:EB88   8   8   STA $16           ; Switch to local family $A2.
88:EB8A   8   8   LDA #$00
88:EB8C   8   8   JSL $848F07       ; Initialize selection 0.
88:EB90   8   8   REP #$20
88:EB92  16   8   LDA $05
88:EB94  16   8   CLC
88:EB95  16   8   ADC #$0020
88:EB98  16   8   STA $05           ; Add 32 pixels to the last copied X once, without dereferencing the owner again.
88:EB9A  16   8   LDA #$0080
88:EB9D  16   8   STA $1A           ; Set X velocity to +128 in signed 8.8 units.
88:EB9F  16   8   STA $1C           ; Set upward velocity to +128.
88:EBA1  16   8   SEP #$20
88:EBA3   8   8   JSL $82820A       ; Integrate immediately and on every subsequent visit. X gains half a pixel, Y loses half a pixel. No gravity update is called.
88:EBA7   8   8   LDA $0B9C
88:EBAA   8   8   LSR A
88:EBAB   8   8   BCC $88:EBB9      ; Even simulation ticks skip both presentation and retirement after motion.
88:EBAD   8   8   JSL $8280B4       ; Submit on odd ticks.
88:EBB1   8   8   LDA $0E
88:EBB3   8   8   BNE $88:EBB9      ; A nonzero submission status retains the moving effect.
88:EBB5   8   8   JML $828398       ; Release directly on failed viewport test. Queue capacity does not control this branch.
```

### 88:EBB9

Return after an even tick or successful submission.

```asm
; Source    M   X   Instruction       Interpretation
88:EBB9   8   8   RTL               ; Remain in phase 4 with the one-time entry flag set.
```

### 88:C447

Wait for the parent timer and request a small-effect slot.

```asm
; Source    M   X   Instruction       Interpretation
88:C447   8   8   DEC $33
88:C449   8   8   BNE $88:C487      ; An unexpired countdown returns without allocating.
88:C44B   8   8   JSL $8282D3       ; The shared allocator searches the $1928 pool in $20-byte steps. Z set means success. The result address is in word X.
```

### 88:C44F

Create reciprocal links and initialize the owner.

```asm
; Source    M   X   Instruction       Interpretation
88:C44F   8  16   BNE $88:C488      ; Failure retries after restoring the timer.
88:C451   8  16   INC $0000,X       ; Change a vacant effect header to status 1.
88:C454   8  16   LDA #$3E
88:C456   8  16   STA $000A,X       ; Store small-effect ID $3E.
88:C459   8  16   STX $0C           ; Write the allocated child address as a word to parent +$0C.
88:C45B   8  16   REP #$20
88:C45D  16  16   TDC
88:C45E  16  16   STA $000C,X       ; Copy the parent direct-page base to child +$0C.
88:C461  16  16   LDA #$FFE0
88:C464  16  16   STA $08           ; Set parent integer Y to -32.
88:C466  16  16   LDA #$00D0
88:C469  16  16   STA $05           ; Set parent integer X to 208. The child uses these coordinates only when it enters follow mode.
88:C46B  16  16   SEP #$30
88:C46D   8   8   JSL $82827D       ; Run shared enemy setup after installing the links.
88:C471   8   8   LDA #$04
88:C473   8   8   STA $12           ; Use parent presentation group 4.
88:C475   8   8   LDA #$00
88:C477   8   8   JSL $848F07       ; Initialize the parent selection.
88:C47B   8   8   LDA #$04
88:C47D   8   8   STA $01           ; Enter parent phase 4.
88:C47F   8   8   STZ $02           ; Reset the parent substate.
88:C481   8   8   LDA #$2E
88:C483   8   8   JSL $8087A2       ; Submit the shared command, then return.
88:C487   8   8   RTL
```

### 88:C488

Retry after pool exhaustion.

```asm
; Source    M   X   Instruction       Interpretation
88:C488   8  16   INC $33           ; The failed allocation leaves byte A and word X. Raise the expired byte from zero to one so the next dispatch retries.
88:C48A   8  16   RTL
```

### 80:D556

Follow the independent enemy route to the effect creator.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Enemy ID $65 and effect ID $3E use separate directories.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; The stage 12 enemy record selects directory displacement $CA.
```

### 80:FBC0

Call the stage 12 enemy from its bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FBC0   8   8   JSL $88C3B2       ; Long-call the parent with D at the enemy record. The outer near return consumes the original dispatcher return address.
80:FBC4   8   8   RTS
```

### 88:C3B2

Choose the parent phase.

```asm
; Source    M   X   Instruction       Interpretation
88:C3B2   8   8   LDX $01
88:C3B4   8   8   JMP ($C3B7,X)     ; Review of this controller follows the routes to child creation and separation.
```

### 88:C3CB

Start the scripted sequence once player Y is below 192 numerically.

```asm
; Source    M   X   Instruction       Interpretation
88:C3CB   8   8   REP #$20
88:C3CD  16   8   LDA $0BB0
88:C3D0  16   8   CMP #$00C0
88:C3D3  16   8   SEP #$20
88:C3D5   8   8   BCS $88:C3F4      ; Unsigned Y values of 192 and above skip the transition.
88:C3D7   8   8   LDA #$02
88:C3D9   8   8   STA $01           ; Choose phase 2.
88:C3DB   8   8   JSL $849F85       ; Invoke scene setup before clearing two global words.
88:C3DF   8   8   REP #$20
88:C3E1  16   8   STZ $1E6E
88:C3E4  16   8   STZ $1E68
88:C3E7  16   8   SEP #$20
88:C3E9   8   8   LDA #$F6
88:C3EB   8   8   LDY #$03
88:C3ED   8   8   JSL $80887F       ; Issue the shared $F6 request with Y = 3.
88:C3F1   8   8   INC $1F49         ; Raise the scene flag while waiting for the camera.
88:C3F4   8   8   STZ $27           ; Clear parent +$27 even when the gate stays closed.
88:C3F6   8   8   RTL
```

### 88:C3F7

Select the creation substate.

```asm
; Source    M   X   Instruction       Interpretation
88:C3F7   8   8   LDX $02
88:C3F9   8   8   JMP ($C3FC,X)     ; Use the parent secondary byte as a word-table offset.
```

### 88:C404

Arm the first delay.

```asm
; Source    M   X   Instruction       Interpretation
88:C404   8   8   REP #$20
88:C406  16   8   LDA $1E50
88:C409  16   8   SEP #$20
88:C40B   8   8   BNE $88:C418      ; Wait for the full $1E50 word to reach zero.
88:C40D   8   8   LDA #$1E
88:C40F   8   8   STA $33           ; Set 30 parent updates.
88:C411   8   8   LDA #$02
88:C413   8   8   STA $02
88:C415   8   8   STZ $1F49         ; Clear the scene flag.
88:C418   8   8   RTL
```

### 88:C419

Request the first preparation step.

```asm
; Source    M   X   Instruction       Interpretation
88:C419   8   8   DEC $33
88:C41B   8   8   BNE $88:C42B      ; Return until the 30th subsequent update.
88:C41D   8   8   LDA #$00
88:C41F   8   8   JSL $848000       ; Call with A = 0.
88:C423   8   8   LDA #$10
88:C425   8   8   STA $33           ; Wait 16 more updates in substate 4.
88:C427   8   8   LDA #$04
88:C429   8   8   STA $02
88:C42B   8   8   RTL
```

### 88:C42C

Set the final delay before creating effect $3E.

```asm
; Source    M   X   Instruction       Interpretation
88:C42C   8   8   DEC $33
88:C42E   8   8   BNE $88:C446
88:C430   8   8   LDA #$01
88:C432   8   8   JSL $848000       ; Call with A = 1.
88:C436   8   8   LDA #$3C
88:C438   8   8   STA $33           ; Use 60 further updates, for 106 countdown steps before the first allocation attempt.
88:C43A   8   8   LDA #$06
88:C43C   8   8   STA $02           ; Select the allocator substate.
88:C43E   8   8   JSL $849FAD       ; Invoke shared scene preparation.
88:C442   8   8   JSL $84A041       ; Complete preparation before returning.
88:C446   8   8   RTL
```

### 88:C58C

Select a parent phase 8 substate.

```asm
; Source    M   X   Instruction       Interpretation
88:C58C   8   8   LDX $02
88:C58E   8   8   JMP ($C591,X)     ; The fourth word is the writer of the linked effect phase.
```

### 88:C59F

Count down to an owner scene request.

```asm
; Source    M   X   Instruction       Interpretation
88:C59F   8   8   DEC $33
88:C5A1   8   8   BNE $88:C5B8      ; A nonzero result returns immediately.
88:C5A3   8   8   LDA #$02
88:C5A5   8   8   STA $02
88:C5A7   8   8   INC $1F08         ; Raise global $1F08.
88:C5AA   8   8   JSL $80B087       ; Call the shared sequence service.
88:C5AE   8   8   LDA #$14
88:C5B0   8   8   STA $33           ; Reload 20 and select substate 2.
88:C5B2   8   8   LDA #$23
88:C5B4   8   8   JSL $8087A2       ; Issue command $23.
88:C5B8   8   8   RTL
```

### 88:C5B9

Prepare the second descent.

```asm
; Source    M   X   Instruction       Interpretation
88:C5B9   8   8   DEC $33
88:C5BB   8   8   BNE $88:C5D7      ; Use the twentieth subsequent update.
88:C5BD   8   8   LDA #$04
88:C5BF   8   8   STA $02
88:C5C1   8   8   REP #$20
88:C5C3  16   8   LDA #$FFEE
88:C5C6  16   8   STA $08           ; Reset integer Y to -18.
88:C5C8  16   8   STA $35
88:C5CA  16   8   LDA #$F000
88:C5CD  16   8   STA $1C           ; Set the upward-positive velocity to -16 pixels per update.
88:C5CF  16   8   SEP #$20
88:C5D1   8   8   LDA #$0C
88:C5D3   8   8   STA $37
88:C5D5   8   8   STA $38           ; Both interval and remaining count start at 12.
88:C5D7   8   8   RTL
```

### 88:C5D8

Rewind most of the preceding interval.

```asm
; Source    M   X   Instruction       Interpretation
88:C5D8   8   8   LDA $38
88:C5DA   8   8   BNE $88:C622      ; Only perform a rewind check when the inner count was zero on entry.
88:C5DC   8   8   LDA $37
88:C5DE   8   8   DEC A
88:C5DF   8   8   BEQ $88:C5FD      ; When the previous interval was 1, finish the sequence.
88:C5E1   8   8   STA $37
88:C5E3   8   8   STA $38           ; Reload both bytes with the next interval length.
88:C5E5   8   8   REP #$20
88:C5E7  16   8   AND #$00FF
88:C5EA  16   8   ASL A
88:C5EB  16   8   ASL A
88:C5EC  16   8   ASL A
88:C5ED  16   8   ASL A
88:C5EE  16   8   EOR #$FFFF
88:C5F1  16   8   INC A
88:C5F2  16   8   CLC
88:C5F3  16   8   ADC $08
88:C5F5  16   8   STA $08           ; Subtract 16 times the new interval length from the current integer Y.
88:C5F7  16   8   SEP #$20
88:C5F9   8   8   JML $8280B4       ; Submit the parent without another motion step.
```

### 88:C5FD

Open the second window.

```asm
; Source    M   X   Instruction       Interpretation
88:C5FD   8   8   LDA #$80
88:C5FF   8   8   STA $0000         ; Set five absolute scratch bytes to $80, $50, $58, $30 and $13 in two-byte steps.
88:C602   8   8   LDA #$50
88:C604   8   8   STA $0002
88:C607   8   8   LDA #$58
88:C609   8   8   STA $0004
88:C60C   8   8   LDA #$30
88:C60E   8   8   STA $0006
88:C611   8   8   LDA #$13
88:C613   8   8   STA $0008
88:C616   8   8   JSL $83F74A       ; Invoke the shared window service.
88:C61A   8   8   LDA #$06
88:C61C   8   8   STA $02           ; Choose the gate that writes the effect phase.
88:C61E   8   8   JML $8280B4       ; Tail-submit the owner.
```

### 88:C622

Advance one descent step.

```asm
; Source    M   X   Instruction       Interpretation
88:C622   8   8   DEC $38           ; Twelve intervals from 12 down to 1 sum to 78 movement updates. Each interval has one additional zero-count dispatch.
88:C624   8   8   JSL $82825D       ; Advance parent Y by 16. Across all intervals the rewinds remove 66 steps, so integer Y goes from -18 to 174.
88:C628   8   8   JML $8280B4       ; Submit the owner.
```

### 88:C62C

Request detachment through the saved effect address.

```asm
; Source    M   X   Instruction       Interpretation
88:C62C   8   8   LDA $1F2C
88:C62F   8   8   BMI $88:C649      ; Bit 7 set skips all writes and retains substate 6.
88:C631   8   8   LDA #$02
88:C633   8   8   JSL $848F07       ; Select parent sequence 2 before the child write.
88:C637   8   8   REP #$20
88:C639  16   8   TDC
88:C63A  16   8   STA $1F0E         ; Publish the owner direct-page address as a word.
88:C63D  16   8   SEP #$20
88:C63F   8   8   LDY #$01          ; Index the child phase byte, not its status.
88:C641   8   8   LDA #$04          ; Request phase 4.
88:C643   8   8   STA ($0C),Y       ; Store to the address saved at $88:C459 plus one. This is the external transition out of the indefinite phase 2 loop. The owner neither checks the child ID nor resets its entry byte.
88:C645   8   8   LDA #$08
88:C647   8   8   STA $02           ; Advance to substate 8, avoiding a repeated request.
88:C649   8   8   JML $8280B4       ; Submit the owner regardless of the gate.
```

### 88:C64D

Continue owner animation after separation.

```asm
; Source    M   X   Instruction       Interpretation
88:C64D   8   8   JSL $848EEA       ; Advance the owner selection.
88:C651   8   8   LDA $0F
88:C653   8   8   BEQ $88:C663      ; Zero keeps waiting.
88:C655   8   8   BMI $88:C65F      ; A negative animation byte advances to substate $0A.
88:C657   8   8   LDA #$A2
88:C659   8   8   JSL $8088CD       ; Other positive values invoke the shared $A2 request.
88:C65D   8   8   BRA $88:C663
```

### 88:C65F

Switch the parent to its parity loop.

```asm
; Source    M   X   Instruction       Interpretation
88:C65F   8   8   LDA #$0A
88:C661   8   8   STA $02           ; Select substate $0A.
```

### 88:C663

Submit the owner after animation processing.

```asm
; Source    M   X   Instruction       Interpretation
88:C663   8   8   JML $8280B4       ; The owner does not consult child status.
```

### 88:C667

Raise the parent counter every odd tick.

```asm
; Source    M   X   Instruction       Interpretation
88:C667   8   8   LDA $0B9C
88:C66A   8   8   LSR A
88:C66B   8   8   BCC $88:C686      ; Even ticks skip the increment.
88:C66D   8   8   LDA #$0C
88:C66F   8   8   JSL $8088CD       ; Issue the $0C request.
88:C673   8   8   LDA $27
88:C675   8   8   AND #$7F          ; Count without bit 7.
88:C677   8   8   INC A
88:C678   8   8   STA $27
88:C67A   8   8   CMP #$20
88:C67C   8   8   BCC $88:C686      ; Advance at 32 or greater.
88:C67E   8   8   LDA #$0C
88:C680   8   8   STA $02
88:C682   8   8   LDA #$1E
88:C684   8   8   STA $33           ; Set 30 updates before the next phase.
88:C686   8   8   LDA #$80
88:C688   8   8   TSB $27           ; Raise bit 7 even on intervening ticks.
88:C68A   8   8   JML $8280B4       ; Submit the owner.
```

### 88:C68E

Finish the reviewed owner sequence.

```asm
; Source    M   X   Instruction       Interpretation
88:C68E   8   8   DEC $33
88:C690   8   8   BNE $88:C6BC      ; Wait for countdown zero.
88:C692   8   8   LDA #$2A
88:C694   8   8   JSL $8087A2       ; Issue command $2A.
88:C698   8   8   LDA #$03
88:C69A   8   8   JSL $848F07       ; Choose parent selection 3.
88:C69E   8   8   LDA #$0A
88:C6A0   8   8   STA $01           ; Enter parent phase $0A. The subsequent owner routines fall outside the creation and detachment path.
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
88:C6B8   8   8   JSL $849FFE       ; Invoke the shared transition.
88:C6BC   8   8   JML $8280B4       ; Return via owner submission.
```

### 88:C48B

Select the first parent descent substate.

```asm
; Source    M   X   Instruction       Interpretation
88:C48B   8   8   LDX $02
88:C48D   8   8   JMP ($C490,X)     ; Phase 4 has its own secondary table. This is still before effect separation.
```

### 88:C498

Allocate the other enemy.

```asm
; Source    M   X   Instruction       Interpretation
88:C498   8   8   JSL $828321       ; Search the $40-byte enemy pool and return a word index.
```

### 88:C49C

Keep a separate pointer for enemy $26.

```asm
; Source    M   X   Instruction       Interpretation
88:C49C   8  16   BNE $88:C4CE      ; If no slot is free, return without advancing. This retry needs no timer.
88:C49E   8  16   INC $0000,X
88:C4A1   8  16   LDA #$26
88:C4A3   8  16   STA $000A,X       ; Enemy $26 has a distinct ID, slot and directory from effect $3E.
88:C4A6   8  16   REP #$20
88:C4A8  16  16   LDA #$00C0
88:C4AB  16  16   STA $0005,X       ; Start the second enemy at integer X = 192.
88:C4AE  16  16   LDA #$FFFF
88:C4B1  16  16   STA $0008,X       ; Start its integer Y at -1.
88:C4B4  16  16   STX $20           ; Keep the other enemy slot in +$20. The effect link in +$0C is unchanged.
88:C4B6  16  16   LDA #$FFEE
88:C4B9  16  16   STA $08           ; Set owner Y to -18, 17 pixels higher.
88:C4BB  16  16   STA $35
88:C4BD  16  16   LDA #$F000
88:C4C0  16  16   STA $1C           ; Use downward motion of 16 pixels per step.
88:C4C2  16  16   SEP #$20
88:C4C4   8  16   LDA #$0C
88:C4C6   8  16   STA $37
88:C4C8   8  16   STA $38           ; Both countdown bytes start at 12.
88:C4CA   8  16   LDA #$02
88:C4CC   8  16   STA $02           ; Select substate 2.
88:C4CE   8  16   RTL
```

### 88:C4CF

Rewind the first descent after each interval.

```asm
; Source    M   X   Instruction       Interpretation
88:C4CF   8   8   LDA $38
88:C4D1   8   8   BNE $88:C522      ; When the inner count is positive, move the pair.
88:C4D3   8   8   LDA $37
88:C4D5   8   8   DEC A
88:C4D6   8   8   BEQ $88:C4FD      ; When decrement of the interval reaches zero, request the first window.
88:C4D8   8   8   STA $38
88:C4DA   8   8   STA $37           ; Reload both bytes with one fewer step.
88:C4DC   8   8   REP #$30
88:C4DE  16  16   AND #$00FF
88:C4E1  16  16   ASL A
88:C4E2  16  16   ASL A
88:C4E3  16  16   ASL A
88:C4E4  16  16   ASL A
88:C4E5  16  16   EOR #$FFFF
88:C4E8  16  16   INC A
88:C4E9  16  16   CLC
88:C4EA  16  16   ADC $08
88:C4EC  16  16   STA $08           ; Rewind Y by the new count times 16.
88:C4EE  16  16   LDX $20           ; Use the other enemy pointer.
88:C4F0  16  16   CLC
88:C4F1  16  16   ADC #$0011
88:C4F4  16  16   STA $0008,X       ; Update that Y to owner Y + 17. The effect reads owner Y separately.
88:C4F7  16  16   SEP #$30
88:C4F9   8   8   JML $8280B4       ; Submit the owner.
```

### 88:C4FD

Open the first window.

```asm
; Source    M   X   Instruction       Interpretation
88:C4FD   8   8   LDA #$04
88:C4FF   8   8   STA $02           ; Choose the first gate in substate 4.
88:C501   8   8   LDA #$80
88:C503   8   8   STA $0000
88:C506   8   8   LDA #$50
88:C508   8   8   STA $0002
88:C50B   8   8   LDA #$58
88:C50D   8   8   STA $0004
88:C510   8   8   LDA #$30
88:C512   8   8   STA $0006
88:C515   8   8   LDA #$12
88:C517   8   8   STA $0008         ; Select $12 in the last argument, where the second request uses $13.
88:C51A   8   8   JSL $83F74A       ; Invoke the shared window service.
88:C51E   8   8   JML $8280B4       ; Submit the owner.
```

### 88:C522

Move both enemy slots down.

```asm
; Source    M   X   Instruction       Interpretation
88:C522   8   8   DEC $38
88:C524   8   8   JSL $82825D       ; Subtract signed vertical velocity.
88:C528   8   8   REP #$30
88:C52A  16  16   LDX $20           ; Read the other enemy slot.
88:C52C  16  16   LDA $08
88:C52E  16  16   CLC
88:C52F  16  16   ADC #$0011
88:C532  16  16   STA $0008,X       ; Maintain the 17-pixel separation.
88:C535  16  16   SEP #$30
88:C537   8   8   JML $8280B4       ; Submit the owner.
```

### 88:C53B

Prepare the upward leg when the window gate allows.

```asm
; Source    M   X   Instruction       Interpretation
88:C53B   8   8   LDA $1F2C
88:C53E   8   8   BMI $88:C551      ; Bit 7 set defers the transition.
88:C540   8   8   LDA #$0E
88:C542   8   8   STA $33           ; Set 14 updates.
88:C544   8   8   REP #$20
88:C546  16   8   LDA #$1000
88:C549  16   8   STA $1C           ; Use upward velocity 16.
88:C54B  16   8   SEP #$20
88:C54D   8   8   LDA #$06
88:C54F   8   8   STA $02           ; Select substate 6.
88:C551   8   8   JML $8280B4       ; Submit the owner.
```

### 88:C555

Raise the owner before pausing.

```asm
; Source    M   X   Instruction       Interpretation
88:C555   8   8   JSL $82825D       ; Each of 14 steps reduces integer Y by 16, from 174 to -50.
88:C559   8   8   DEC $33
88:C55B   8   8   BNE $88:C56C      ; Decrement follows movement.
88:C55D   8   8   LDA #$06
88:C55F   8   8   STA $01           ; Choose phase 6 and clear the substate.
88:C561   8   8   STZ $02
88:C563   8   8   LDA #$01
88:C565   8   8   STA $1F3F         ; Set the shared wait byte to 1.
88:C568   8   8   JSL $849FFE       ; Invoke the shared transition.
88:C56C   8   8   JML $8280B4       ; Submit the owner.
```

### 88:C570

Wait for the shared signal to return to zero.

```asm
; Source    M   X   Instruction       Interpretation
88:C570   8   8   LDA $1F3F
88:C573   8   8   BNE $88:C58B      ; A nonzero value defers phase 8 indefinitely here.
88:C575   8   8   LDA #$F6
88:C577   8   8   LDY #$03
88:C579   8   8   JSL $80887F       ; Issue the same $F6 request as on entry.
88:C57D   8   8   JSL $84A041       ; Repeat setup.
88:C581   8   8   LDA #$78
88:C583   8   8   STA $33           ; Prepare the 120-update countdown.
88:C585   8   8   LDA #$08
88:C587   8   8   STA $01           ; Select phase 8.
88:C589   8   8   STZ $02
88:C58B   8   8   RTL
```

### 82:820A

Integrate both signed 8.8 velocities with byte fractions.

```asm
; Source    M   X   Instruction       Interpretation
82:820A   8   8   PHP
82:820B   8   8   REP #$21          ; Clear carry and widen A.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04           ; Update the X fraction and low integer byte.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B           ; Select $FF for a negative velocity high byte, zero otherwise.
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06           ; Propagate carry into the high coordinate byte.
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C
82:8227  16   8   STA $07           ; Y subtracts its signed velocity.
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000         ; Prepare sign extension for the high-byte subtraction.
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000
82:823A   8   8   STA $09           ; Retain borrow from the low word.
82:823C   8   8   PLP               ; Restore caller widths.
```

### 82:823D

Return to the effect.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; The departure call used byte A and indexes.
```

### 82:8398

Vacate the effect header.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Zero both status and phase.
82:839C  16   8   STZ $02           ; Reset the entry byte and its neighbor.
82:839E  16   8   STZ $0E           ; Clear submission and animation status. The position fractions and reciprocal addresses are not cleared here.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 82:82D3

Find the first unoccupied small-effect header.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928        ; Start at $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; Both status and phase must be zero.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Entries are 32 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; Use the exclusive limit $1D08.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; No match returns 1 in byte A with 16-bit indexes.
82:82EC   8  16   RTL
```

### 82:80B4

Check visibility using unsigned biased camera deltas.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Reject if unsigned X minus camera X plus 32 is at least 320.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Accept only if unsigned Y minus camera Y plus 16 is below 256 as well.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; A rejection sets the slot presentation byte to zero. Only the odd-tick departure path uses this value to retire.
82:80D8   8   8   RTL
```

### 82:8321

Search a fixed enemy pool independently of the effect allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30
82:8323  16  16   LDX #$0E68        ; Start at $0E68.
82:8326  16  16   LDA $0000,X
82:8329  16  16   BEQ $82:833B      ; A zero header selects the same success return as the small-effect allocator.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; The enemy record is twice the size of a small effect.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228        ; The fifteenth and final slot starts at $11E8.
82:8334  16  16   BCC $82:8326
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01
82:833A   8  16   RTL
```

### 82:833B

Report a free slot.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z, keeping X at word width. The caller can test BNE and store the pointer with STX.
82:833D   8  16   RTL
```

### 82:80D9

Mark accepted positions and choose a submission group.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Write $81.
82:80DF   8   8   SEP #$30          ; Normalize both operands to byte width. The follower entered with word indexes, the departing effect with byte indexes.
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Use the local group byte as a word-table displacement.
```

### 82:827D

Inspect the shared owner initialization after the two link stores.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Default phase 2 is overwritten by the creator.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A
82:8288   8   8   ASL A
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; Select a descriptor using twice the preceding ID.
82:828D   8   8   STA $16
82:828F   8   8   LDA $A5E5,X
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18           ; Read the mapped placement byte.
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11
82:829F   8   8   STZ $30
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Clear velocity and acceleration words but preserve the owner link and position.
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 82:825D

Move the parent vertically.

```asm
; Source    M   X   Instruction       Interpretation
82:825D   8   8   PHP
82:825E   8   8   REP #$20
82:8260  16   8   LDA $07
82:8262  16   8   SEC
82:8263  16   8   SBC $1C           ; Subtract the upward-positive velocity from the fraction and integer low byte.
82:8265  16   8   STA $07
82:8267  16   8   SEP #$20
82:8269   8   8   BIT $1D
82:826B   8   8   BMI $82:8275      ; Select the high-byte sign extension without losing borrow.
82:826D   8   8   LDA $09
82:826F   8   8   SBC #$00
82:8271   8   8   STA $09
82:8273   8   8   PLP
```

### 82:8274

Return after nonnegative velocity.

```asm
; Source    M   X   Instruction       Interpretation
82:8274   8   8   RTL               ; The parent callers use byte widths.
```

### 82:8275

Propagate a negative velocity into high Y.

```asm
; Source    M   X   Instruction       Interpretation
82:8275   8   8   LDA $09
82:8277   8   8   SBC #$FF          ; Subtract the sign byte and any outstanding borrow.
82:8279   8   8   STA $09
82:827B   8   8   PLP
```

### 82:827C

Return after negative velocity.

```asm
; Source    M   X   Instruction       Interpretation
82:827C   8   8   RTL               ; The saved caller flags have been restored.
```

### 80:FA85

Follow the independently allocated enemy.

```asm
; Source    M   X   Instruction       Interpretation
80:FA85   8   8   JSL $82C833       ; Call the controller of the slot at owner +$20.
80:FA89   8   8   RTS
```

### 82:C833

Choose the other enemy phase.

```asm
; Source    M   X   Instruction       Interpretation
82:C833   8   8   LDX $01
82:C835   8   8   JMP ($C838,X)     ; This controller uses its own word offsets.
```

### 82:C840

Delay enemy $26 setup.

```asm
; Source    M   X   Instruction       Interpretation
82:C840   8   8   LDA $02
82:C842   8   8   BNE $82:C84A
82:C844   8   8   INC $02
82:C846   8   8   LDA #$10
82:C848   8   8   STA $35           ; Set 16 once.
82:C84A   8   8   DEC $35           ; Count the first dispatch toward the delay.
82:C84C   8   8   BEQ $82:C84F
82:C84E   8   8   RTL
```

### 82:C88B

Dispatch the shared-signal reader.

```asm
; Source    M   X   Instruction       Interpretation
82:C88B   8   8   LDX $02
82:C88D   8   8   JSR ($C894,X)     ; Call a subroutine indexed by the secondary phase.
82:C890   8   8   JMP $80B4         ; Return through presentation.
```

### 82:C89A

Read the same wait flag as the owner.

```asm
; Source    M   X   Instruction       Interpretation
82:C89A   8   8   LDA $1F3F
82:C89D   8   8   BEQ $82:C8B3      ; Zero returns without entering the next step.
82:C89F   8   8   JSL $849FE6       ; Invoke scene control.
82:C8A3   8   8   LDA #$02
82:C8A5   8   8   STA $02           ; Advance to secondary phase 2.
82:C8A7   8   8   LDA #$05
82:C8A9   8   8   JSL $848F07       ; Initialize selection 5.
82:C8AD   8   8   LDA #$7E
82:C8AF   8   8   JSL $8088A2       ; Issue the $7E request.
82:C8B3   8   8   RTS
```

### 82:C84F

Prepare the enemy $26 signal reader.

```asm
; Source    M   X   Instruction       Interpretation
82:C84F   8   8   JSL $82827D       ; Shared setup selects phase 2.
82:C853   8   8   LDA $11
82:C855   8   8   AND #$0E
82:C857   8   8   STA $34
82:C859   8   8   LDA #$02
82:C85B   8   8   STA $12           ; Choose submission group 2.
82:C85D   8   8   LDA #$06
82:C85F   8   8   STA $26
82:C861   8   8   LDA #$20
82:C863   8   8   STA $27
82:C865   8   8   STZ $02           ; Clear the substate so the first routine reads the signal.
82:C867   8   8   LDA #$40
82:C869   8   8   STA $1E
82:C86B   8   8   LDA #$FF
82:C86D   8   8   STA $2F
82:C86F   8   8   REP #$20
82:C871  16   8   LDA #$CD11
82:C874  16   8   STA $20
82:C876  16   8   STZ $36
82:C878  16   8   SEP #$20
82:C87A   8   8   STZ $39
82:C87C   8   8   STZ $3A
82:C87E   8   8   STZ $3B
82:C880   8   8   STZ $3C
82:C882   8   8   STZ $3D
82:C884   8   8   LDA #$00
82:C886   8   8   JSL $848F07       ; Initialize selection zero.
82:C88A   8   8   RTL
```

### 82:8120

Queue an accepted effect if room remains.

```asm
; Source    M   X   Instruction       Interpretation
82:8120   8   8   LDA $00E9
82:8123   8   8   CMP #$20
82:8125   8   8   BCS $82:8134      ; At 32 entries the record stays marked $81 even though the queue skips it. Queue saturation cannot by itself trigger retirement.
82:8127   8   8   ASL A
82:8128   8   8   TAX
82:8129   8   8   REP #$20
82:812B  16   8   TDC
82:812C  16   8   STA $09A0,X       ; Store the direct-page address as a word.
82:812F  16   8   SEP #$20
82:8131   8   8   INC $00E9         ; Increment the group count.
82:8134   8   8   RTL
```

### 82:8135

Queue the owner separately.

```asm
; Source    M   X   Instruction       Interpretation
82:8135   8   8   LDA $00EA
82:8138   8   8   CMP #$20
82:813A   8   8   BCS $82:8149      ; Same 32-entry cap.
82:813C   8   8   ASL A
82:813D   8   8   TAX
82:813E   8   8   REP #$20
82:8140  16   8   TDC
82:8141  16   8   STA $09E0,X       ; Store the slot address, then increase the count.
82:8144  16   8   SEP #$20
82:8146   8   8   INC $00EA
82:8149   8   8   RTL
```

### 82:D036

Trace enemy $26 phase 6.

```asm
; Source    M   X   Instruction       Interpretation
82:D036   8   8   LDX $02
82:D038   8   8   JSR ($D043,X)     ; Select a termination step.
82:D03B   8   8   LDA $3B
82:D03D   8   8   BNE $82:D042      ; A nonzero byte suppresses submission.
82:D03F   8   8   JMP $80B4
```

### 82:D042

Return without submitting.

```asm
; Source    M   X   Instruction       Interpretation
82:D042   8   8   RTL               ; Return to the bank $80 bridge when enemy $26 has disabled submission.
```

### 82:D047

Test the delay before decrementing.

```asm
; Source    M   X   Instruction       Interpretation
82:D047   8   8   LDA $34
82:D049   8   8   TSB $11
82:D04B   8   8   LDA $35
82:D04D   8   8   BEQ $82:D054      ; Zero starts setup on this visit.
82:D04F   8   8   DEC $35
82:D051   8   8   JMP $D06C
```

### 82:D054

Set up the termination sequence.

```asm
; Source    M   X   Instruction       Interpretation
82:D054   8   8   STZ $1F13
82:D057   8   8   STZ $1F14
82:D05A   8   8   STZ $1F17
82:D05D   8   8   LDA #$07
82:D05F   8   8   JSL $848F07       ; Select index 7.
82:D063   8   8   JSR $D188         ; Invoke local setup.
82:D066   8   8   LDA #$02
82:D068   8   8   STA $02           ; Choose the movement substate.
82:D06A   8   8   STZ $35
82:D06C   8   8   RTS
```

### 82:D06D

Wait for a contact bit.

```asm
; Source    M   X   Instruction       Interpretation
82:D06D   8   8   JSL $848EEA
82:D071   8   8   LDA $35
82:D073   8   8   BNE $82:D0AF      ; An active timer skips movement.
82:D075   8   8   JSL $8281E8
82:D079   8   8   JSL $8491BE
82:D07D   8   8   LDA $2B
82:D07F   8   8   AND #$01
82:D081   8   8   BNE $82:D095
82:D083   8   8   LDA $2B
82:D085   8   8   AND #$02
82:D087   8   8   BEQ $82:D09E
82:D089   8   8   REP #$20
82:D08B  16   8   LDA #$0100
82:D08E  16   8   STA $1A           ; Bit 1 without bit 0 sets +1 horizontal speed.
82:D090  16   8   SEP #$20
82:D092   8   8   JMP $D09E
```

### 82:D095

Trace the concrete write that releases the parent.

```asm
; Source    M   X   Instruction       Interpretation
82:D095   8   8   REP #$20
82:D097  16   8   LDA #$FF00
82:D09A  16   8   STA $1A           ; Bit 0 sets -1 horizontal speed.
82:D09C  16   8   SEP #$20
82:D09E   8   8   LDA $2B
82:D0A0   8   8   AND #$04
82:D0A2   8   8   BEQ $82:D0E6      ; Without bit 2 no timer starts.
82:D0A4   8   8   JSR $D151
82:D0A7   8   8   LDA #$01
82:D0A9   8   8   STA $3B           ; Suppress submission.
82:D0AB   8   8   LDA #$50
82:D0AD   8   8   STA $35           ; Start at 80 and count this update.
82:D0AF   8   8   REP #$20
82:D0B1  16   8   LDA #$FFE1
82:D0B4  16   8   STA $0000
82:D0B7  16   8   STA $0002
82:D0BA  16   8   LDA #$001F
82:D0BD  16   8   STA $0004
82:D0C0  16   8   STA $0006
82:D0C3  16   8   LDA #$0003
82:D0C6  16   8   STA $0008
82:D0C9  16   8   SEP #$20
82:D0CB   8   8   JSL $84A4C6       ; Call the shared service with signed bounds.
82:D0CF   8   8   DEC $35
82:D0D1   8   8   BNE $82:D0E6
82:D0D3   8   8   STZ $0BD8
82:D0D6   8   8   STZ $1F0C
82:D0D9   8   8   JSL $849FFE
82:D0DD   8   8   LDA #$00
82:D0DF   8   8   STA $1F3F         ; Clear $1F3F at timer expiration, allowing parent phase 6 to end.
82:D0E2   8   8   JSL $828398       ; Release enemy $26.
82:D0E6   8   8   RTS
```

## Sources

- `docs/parity/native-dispatch/x1.md`
- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `docs/bosses/X1.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigma.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigmaCape.cs`

## Open questions

- Static review of X1 USA 1.0 SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. No emulator, rendering or gameplay test. The observed control and pointer relationships do not establish the identity of the displayed artwork.
- The connection to the cape relies on the selector, linked introduction, offset and movement. No graphic match was tested. The source comparison concerns the declared values and explicit calls, without assuming identical origin conventions or update order.
- This review follows the primary owner through phase 8 and selected enemy $26 links. Later combat behavior and every possible external write to the shared flags are outside its scope. Countdown totals refer to executed controller updates, not guaranteed elapsed frames.
- The allocator checks only the header. The follow code leaves position fractions unchanged and follows an unchecked address. Slot reuse, initial fractions and stale owner links warrant runtime tracing. No observed stage row directly instantiates the effect, which does not rule out other dynamic callers.
- Enemy $26 has a confirmed reader and clearing path for $1F3F. The route through its intervening combat phase was not reconstructed here.
