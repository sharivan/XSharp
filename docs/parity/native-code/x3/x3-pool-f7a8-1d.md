# X3 — Upgraded arm core, orbiters, fusion and delayed history readers

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Weapon $1D lives in the nine player weapon slots and has no direct stage family. Parameter zero is the core. It accelerates by eight subpixels per eligible update, then 64 starting on update sixteen. The clamp of five pixels applies to stored VX after movement. Three requested orbiters follow only the core integer X delta. Their sixteen one-tick motion records have zero VX and two opposed sets of eight Y steps. They begin at records zero, four and eight and restart when the duration at $06:BB97 is zero. A struck core can release two damaging parts. Fusion with a full buster instead retires all three, then requests four rays before a center. Programs use their own bank for word dispatch. Byte registers enter the normal calls via SEP. Word operations explicitly widen A or indexes. The history paths temporarily use DB=$7F and explicitly restore $06.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Current object direct page | +$0A | 1 | Player weapon table selector, independent of the same ID in stage-placement families. | `80:DBFF` |
| Current object direct page | +$00 | 1 | Occupied status. Positive and negative both qualify in the normal pass. The restricted pass only calls negative slots. | `80:DBA7`, `80:DBC9`, `01:C154` |
| Current object direct page | +$01 | 1 | Even routine offset: zero setup, two ordinary update, four and eight reactions, six recovery, ten release. Parent and child use different tables. | `01:C0EF`, `01:C108`, `01:C18B`, `01:C205`, `01:C252`, `01:C265`, `01:C301`, `01:C37F` |
| Current object direct page | +$02 | 1 | Parent mode zero permits fusion and one waits for the burst. Child mode zero follows the parent and two indicates independent motion. Reused as an initialization guard in retirement. | `01:C18F`, `01:C198`, `01:C306`, `01:C32C`, `01:C38E`, `01:C392` |
| Current object direct page | +$03 | 1 | Cross-shot allocation latch. Increments before the first attempt even if all requests fail. | `01:C20B`, `01:C20F` |
| Current object direct page | +$04 | 3 | 16.8 X coordinate. Spawning, splitting and fusion copy only the two integer bytes. | `01:C172`, `01:C2A4`, `01:C349`, `01:C473`, `02:D791`, `02:D795`, `02:D7A2` |
| Current object direct page | +$07 | 3 | 16.8 Y coordinate. Integer updates leave the fractional byte untouched. | `01:C177`, `01:C2B7`, `01:C34E`, `01:C478`, `02:D7A7`, `02:D7AB`, `02:D7BE` |
| Current object direct page | +$0B | 1 | Zero denotes the upgraded-arm core. It requests orbiters three, two and one in that order. | `01:C0E8`, `01:C15D`, `01:C273`, `01:C31D` |
| Current object direct page | +$0C | 2 | Orbiter link to core direct page. The follower validates status and ID before following. | `01:C16D`, `01:C3EC`, `01:C3FF` |
| Current object direct page | +$0E | 1 | Previous visibility with high bit removed. A zero result after this clearing can trigger disposal. | `80:DBFD`, `01:C1BC`, `01:C1FB`, `01:C2FB` |
| Current object direct page | +$0F | 1 | Sequence status. A negative value marks completion. A positive value triggers the fused burst once. | `01:C1FF`, `01:C22C`, `01:C379` |
| Current object direct page | +$11 | 1 | Inherited attribute bits. Bit six controls sign directly and through a word BIT at +$10. | `01:C122`, `01:C12D`, `01:C1D1`, `01:C282`, `01:C287` |
| Current object direct page | +$12 | 1 | Presentation index copied into each history record. | `01:C119`, `01:C19C`, `01:C3D2`, `01:C4E6` |
| Current object direct page | +$1A | 2 | Signed 8.8 X velocity. The core clamps stored magnitude to five pixels after integration. | `01:C134`, `01:C1E2`, `01:C1F3`, `01:C357`, `01:C3D9` |
| Current object direct page | +$1C | 2 | Signed 8.8 Y velocity. Positive moves upward. | `01:C136`, `01:C359`, `01:C3DE` |
| Current object direct page | +$1E | 2 | The low byte sets Y acceleration and the high byte X. Detached motion uses signed byte operands. | `01:C13B`, `01:C1CF`, `01:C33B`, `01:C340` |
| Current object direct page | +$20 | 2 | Collision descriptor in bank $06. Core and orbiters use adjacent records. | `01:C140`, `01:C2BC` |
| Current object direct page | +$22 | 2 | Prior whole-pixel X written on normal scheduling. An attached orbiter inherits only the change in parent integer X. | `80:DBF3`, `01:C3F2` |
| Current object direct page | +$30 | 1 | Contact inhibition. Set on orbiter startup or fusion. Detached variants two and three clear it. | `01:C111`, `01:C1A0`, `01:C271`, `01:C32E` |
| Current object direct page | +$31 | 2 | Initial value $DCF0 changes to $DD2D for fusion. | `01:C145`, `01:C1A8`, `01:C1AC`, `01:C2C1` |
| Current object direct page | +$37 | 1 | Byte offset into the six-byte motion records. Wraps at the zero duration. | `01:C278`, `01:C3C2`, `01:C3C9`, `01:C3E7` |
| Current object direct page | +$38 | 1 | Core timer sixteen, child motion duration during attachment, or thirty updates for history drain. | `01:C115`, `01:C1C9`, `01:C27C`, `01:C396`, `01:C3B0`, `01:C3BE` |
| Current object direct page | +$39 | 2 | Child parameter one, two or three chooses a fixed bank $7F page at $B800, $B900 or $BA00. | `01:C2CE`, `01:C3A3`, `01:C4DA`, `01:C51B`, `01:C534` |
| Current object direct page | +$3D | 1 | Next sample byte offset in a 256-byte page. Increment by eight even during drain. | `01:C2D8`, `01:C39E`, `01:C3AE`, `01:C4EF`, `01:8781` |
| Low WRAM | +$0A0D | 1 | Weapon count decremented by the core on cleanup. Children increment on setup and decrement after drain. | `01:C248`, `01:C26B`, `01:C3B4` |
| Low WRAM | +$0A55 | 1 | Shared count incremented by each initialized part. | `01:C10E`, `01:C24B`, `01:C26E`, `01:C3B7` |
| Low WRAM | +$0A82 | 1 | Count incremented when a history reader initializes and decremented on its end marker path. | `01:8767`, `01:879A` |
| Linked small effect | +$0C | 2 | Producer weapon direct page. The reader uses this to recover the circular write index. | `01:C518`, `01:877F` |
| Linked small effect | +$1A | 2 | History base copied from the producer. Sample offsets zero, two and four hold X, Y and the presentation byte. | `01:C51D`, `01:8790`, `01:87A5`, `01:87AD` |
| Bank $7F history record | +$00 | 8 | One of 32 samples per page. Words X and Y begin at zero and two, presentation byte at four. X=$FFFF ends the stream. | `01:C4DA`, `01:C4E0`, `01:C4E8`, `01:C3A3`, `01:8792` |
| Low WRAM | +$1F25 | 1 | Gate rechecked at each slot. A nonzero value continues restricted scanning. | `80:DBAE`, `80:DBDC` |
| Low WRAM | +$1F5F | 1 | Bit six can retire a history reader before any sample access. | `01:8756` |
| Player at $09D8 | +$B6 | 1 | Selector used in the table lookup and copied to the weapon parameter. | `04:9C89`, `04:9CCB`, `04:9CCD` |
| Player at $09D8 | +$8E | 1 | First stored request added to the doubled selector. | `04:9C8D`, `04:9C9A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7E2` | `85 F8` | `80` | `80:F885` | `80:DC03` | The program-bank word for weapon selector $1D at $F7A8 plus $3A. |
| `80:F886` | `E8 C0 01` | encoded | `01:C0E8` | `80:F885` | Weapon $1D parent and linked-part dispatcher. |
| `01:C0ED` | `52 C2` | `01` | `01:C252` | `01:C0EC` | Take the separate entry for every nonzero parameter. |
| `01:C0F4` | `00 C1` | `01` | `01:C100` | `01:C0F1` | Offset $00 selects parent initialization. |
| `01:C0F6` | `8F C1` | `01` | `01:C18F` | `01:C0F1` | Offset $02 selects parent update. |
| `01:C0F8` | `1C C2` | `01` | `01:C21C` | `01:C0F1` | Offset $04 selects termination sequence. |
| `01:C0FA` | `89 C1` | `01` | `01:C189` | `01:C0F1` | Offset $06 selects resume update. |
| `01:C0FC` | `1C C2` | `01` | `01:C21C` | `01:C0F1` | Offset $08 selects the same termination sequence. |
| `01:C0FE` | `48 C2` | `01` | `01:C248` | `01:C0F1` | Offset $0A selects parent cleanup. |
| `01:C103` | `56 A5 04` | encoded | `04:A556` | `01:C102` | Parent setup service. |
| `01:C125` | `99 8B 01` | encoded | `01:8B99` | `01:C124` | Weapon position service. |
| `01:C14F` | `C4 D8 02` | encoded | `02:D8C4` | `01:C14E` | Allocate a child from the nine weapon slots. |
| `01:C194` | `2F C4` | `01` | `01:C42F` | `01:C193` | Check whether to leave free travel. |
| `01:C1D6` | `F8 D6 02` | encoded | `02:D6F8` | `01:C1D5` | Leftward motion. |
| `01:C1E7` | `19 D7 02` | encoded | `02:D719` | `01:C1E6` | Rightward motion. |
| `01:C212` | `9D C4` | `01` | `01:C49D` | `01:C211` | Once-per-marker action. |
| `01:C24F` | `33 D9 02` | encoded | `02:D933` | `01:C24E` | Erase the parent after releasing its two counters. |
| `01:C257` | `63 C2` | `01` | `01:C263` | `01:C254` | Offset $00 selects child initialization. |
| `01:C259` | `FB C2` | `01` | `01:C2FB` | `01:C254` | Offset $02 selects child update. |
| `01:C25B` | `6D C3` | `01` | `01:C36D` | `01:C254` | Offset $04 selects termination sequence. |
| `01:C25D` | `F5 C2` | `01` | `01:C2F5` | `01:C254` | Offset $06 selects recovery. |
| `01:C25F` | `40 C2` | `01` | `01:C240` | `01:C254` | Offset $08 selects separate hit path. |
| `01:C261` | `8E C3` | `01` | `01:C38E` | `01:C254` | Offset $0A selects delayed cleanup. |
| `01:C312` | `16 C3` | `01` | `01:C316` | `01:C308` | Offset $00 selects linked motion. |
| `01:C314` | `68 C3` | `01` | `01:C368` | `01:C308` | Offset $02 selects second motion phase. |
| `01:C2D3` | `28 C5` | `01` | `01:C528` | `01:C2D2` | Initialize a private page for this parameter. |
| `01:C2D6` | `F2 C4` | `01` | `01:C4F2` | `01:C2D5` | Create linked history readers. |
| `01:C2DB` | `BE C3` | `01` | `01:C3BE` | `01:C2DA` | Load a motion record before first submission. |
| `01:C388` | `D0 C4` | `01` | `01:C4D0` | `01:C387` | Append a final sample even when clearing the local mode. |
| `01:C469` | `5C CC 04` | encoded | `04:CC5C` | `01:C468` | Candidate overlap test returning carry. |
| `01:C4A5` | `C4 D8 02` | encoded | `02:D8C4` | `01:C4A4` | Allocate a cross-shot component in the same pool. |
| `01:C4F8` | `59 D8 02` | encoded | `02:D859` | `01:C4F7` | Allocate an effect from the independent 32-byte pool. |
| `01:C3BB` | `33 D9 02` | encoded | `02:D933` | `01:C3BA` | Child cleanup after the drain interval. |
| `80:DBAC` | `EF DB` | `80` | `80:DBEF` | `80:DBAB` | Snapshot ordinary weapon motion before dispatch. |
| `80:DBD0` | `F9 DB` | `80` | `80:DBF9` | `80:DBCF` | Restricted path after the snapshot. |
| `01:C317` | `FD C3` | `01` | `01:C3FD` | `01:C316` | Return Z for attachment and nonzero with carry for split. |
| `01:C338` | `A4 8C 01` | encoded | `01:8CA4` | `01:C337` | Sign the acceleration byte using the shot direction. |
| `01:C354` | `A4 8C 01` | encoded | `01:8CA4` | `01:C353` | Sign the initial velocity word. |
| `01:C366` | `EA C3` | `01` | `01:C3EA` | `01:C365` | Add owner integer displacement. |
| `01:C369` | `C2 D7 02` | encoded | `02:D7C2` | `01:C368` | Integrate signed acceleration after release. |
| `01:C276` | `28 BB` | `06` | `06:BB28` | `01:C275` | One-based seed table. Indexes one through three select byte offsets $00,$18,$30 into the motion records. |
| `01:C285` | `2C BB` | `06` | `06:BB2C` | `01:C284` | Indexed attribute bits $00,$04,$06 for parameters one through three. |
| `01:C294` | `22 BB` | `06` | `06:BB22` | `01:C293` | Three signed X,Y pairs (+4,-6), (+8,0), (0,+7). No facing mirror. |
| `01:C33E` | `30 BB` | `06` | `06:BB30` | `01:C33D` | Signed vertical acceleration bytes $10 and $F0 for parts two and three. |
| `01:C4AE` | `32 BB` | `06` | `06:BB32` | `01:C4AD` | Indexed by parameter four down to zero. The four rays use ID $20. Only parameter zero uses ID $1F. |
| `01:C3C5` | `37 BB` | `06` | `06:BB37` | `01:C3C4` | Six-byte record directory. Duration, presentation index, signed VX word, signed VY word. Zero duration resets the byte cursor. |
| `01:C13E` | `1A BB` | `06` | `06:BB1A` | `01:C13D` | Parent collision record, bank $06. |
| `01:C2BA` | `1E BB` | `06` | `06:BB1E` | `01:C2B9` | Orbiter collision record, bank $06. |
| `80:F58B` | `9F F6` | `80` | `80:F69F` | `80:DB1B` | Reader ID $32 word at $F527+$64, selected by the small-slot dispatcher. |
| `80:F6A0` | `56 87 01` | encoded | `01:8756` | `80:F69F` | Delayed history reader. |
| `01:879E` | `28 D9 02` | encoded | `02:D928` | `01:879D` | Clear the effect slot without following the link as a stage reservation. |
| `01:C245` | `57 D7 04` | encoded | `04:D757` | `01:C244` | Immediate impact effect for a child in routine eight. |
| `01:8786` | `DE B7` | `06` | `06:B7DE` | `01:8785` | Word offsets -16 and -24 bytes from the next producer position for reader parameters zero and one. The sum wraps at 256. |
| `04:9453` | `86 9C` | `04` | `04:9C86` | `04:9452` | First arm shot setup. |
| `04:99A6` | `86 9C` | `04` | `04:9C86` | `04:99A5` | Alternative arm shot setup. |
| `04:9C91` | `F4 B3` | `06` | `06:B3F4` | `04:9C90` | First shot lookup indexed by two times player +$B6 plus +$8E. Index one with selector zero chooses the core. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DBFF

Dispatch a player weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
80:DBFF   8   8   LDA $0A           ; Read the local weapon ID.
80:DC01   8   8   ASL A             ; Double $1D to obtain word offset $3A.
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; Use the program bank with $F7A8 plus the doubled index.
```

### 80:F885

Bridge to weapon $1D.

```asm
; Source    M   X   Instruction       Interpretation
80:F885   8   8   JSL $01C0E8       ; Long call with D still addressing the weapon slot.
80:F889   8   8   RTS               ; Return to the weapon loop.
```

### 01:C0E8

Split the parent and linked parts.

```asm
; Source    M   X   Instruction       Interpretation
01:C0E8   8   8   LDA $0B           ; Test the whole parameter byte.
01:C0EA   8   8   BEQ $01:C0EF      ; Only zero is the parent.
01:C0EC   8   8   JMP $C252         ; Any nonzero parameter selects the secondary handler.
```

### 01:C0EF

Choose the parent phase.

```asm
; Source    M   X   Instruction       Interpretation
01:C0EF   8   8   LDX $01           ; Load the raw even offset with byte indexes.
01:C0F1   8   8   JMP ($C0F4,X)     ; Use the program-bank table of six words.
```

### 01:C100

Initialize a parent and request linked parts.

```asm
; Source    M   X   Instruction       Interpretation
01:C100   8   8   LDA #$00
01:C102   8   8   JSL $04A556       ; Call the shared weapon setup with zero.
01:C106   8   8   LDA #$02
01:C108   8   8   STA $01           ; Select routine two.
01:C10A   8   8   LDA #$FF
01:C10C   8   8   STA $10           ; Set $10 to $FF.
01:C10E   8   8   INC $0A55         ; Increment the parent count once.
01:C111   8   8   STZ $30           ; Clear contact inhibition.
01:C113   8   8   LDA #$10
01:C115   8   8   STA $38           ; Seed sixteen updates.
01:C117   8   8   LDA #$0C
01:C119   8   8   STA $12
01:C11B   8   8   LDA $09E9
01:C11E   8   8   AND #$70          ; Preserve player attribute bits four through six.
01:C120   8   8   ORA #$06
01:C122   8   8   STA $11           ; Force low bits one and two.
01:C124   8   8   JSL $018B99       ; Position the shot.
01:C128   8   8   REP #$20
01:C12A  16   8   LDA #$0080
01:C12D  16   8   BIT $10           ; Word BIT reads direction from bit six of +$11.
01:C12F  16   8   BVS $01:C134
01:C131  16   8   LDA #$FF80        ; Use -128 when clear, +128 otherwise.
01:C134  16   8   STA $1A
01:C136  16   8   STZ $1C           ; Clear vertical velocity.
01:C138  16   8   LDA #$0800
01:C13B  16   8   STA $1E           ; Initialize the two adjacent motion bytes to zero and eight.
01:C13D  16   8   LDA #$BB1A
01:C140  16   8   STA $20           ; Install $BB1A.
01:C142  16   8   LDA #$DCF0
01:C145  16   8   STA $31           ; Install $DCF0.
01:C147  16   8   SEP #$20
01:C149   8   8   REP #$10
01:C14B   8  16   LDY #$0003        ; First request is parameter three.
01:C14E   8  16   JSL $02D8C4       ; Request one more slot from the same weapon pool.
01:C152   8  16   BNE $01:C17F      ; On failure keep any prior children and leave the loop.
01:C154   8  16   INC $0000,X       ; Mark this child active.
01:C157   8  16   LDA #$1D
01:C159   8  16   STA $000A,X       ; Assign the same ID $1D.
01:C15C   8  16   TYA
01:C15D   8  16   STA $000B,X       ; Set child parameter from the decreasing index.
01:C160   8  16   LDA $11
01:C162   8  16   STA $0011,X       ; Copy parent attributes.
01:C165   8  16   LDA $18
01:C167   8  16   STA $0018,X
01:C16A   8  16   REP #$20
01:C16C  16  16   TDC
01:C16D  16  16   STA $000C,X       ; Link the child back to the parent via TDC.
01:C170  16  16   LDA $05
01:C172  16  16   STA $0005,X       ; Copy integer X.
01:C175  16  16   LDA $08
01:C177  16  16   STA $0008,X       ; Copy integer Y.
01:C17A  16  16   SEP #$20
01:C17C   8  16   DEY
01:C17D   8  16   BNE $01:C14E      ; Repeat for parameters two then one.
01:C17F   8  16   SEP #$10          ; Both failure and success restore byte indexes.
01:C181   8   8   LDA #$3A
01:C183   8   8   STA $16
01:C185   8   8   JML $02D636       ; Submit the parent without a flight step.
```

### 01:C189

Recover into the normal parent update.

```asm
; Source    M   X   Instruction       Interpretation
01:C189   8   8   LDA #$02
01:C18B   8   8   STA $01           ; Restore routine two.
01:C18D   8   8   STZ $30           ; Clear contact inhibition and fall through.
```

### 01:C18F

Test for a transition before testing visibility or moving.

```asm
; Source    M   X   Instruction       Interpretation
01:C18F   8   8   LDA $02
01:C191   8   8   BNE $01:C1FB      ; Any nonzero local mode selects the second path.
01:C193   8   8   JSR $C42F         ; Perform the transition check.
01:C196   8   8   BCC $01:C1BC      ; Carry clear continues ordinary travel.
01:C198   8   8   INC $02           ; Mark the mode change.
01:C19A   8   8   LDA #$02
01:C19C   8   8   STA $12           ; Set presentation index two.
01:C19E   8   8   STZ $18
01:C1A0   8   8   INC $30           ; Inhibit contact.
01:C1A2   8   8   LDA #$54
01:C1A4   8   8   STA $16           ; Switch sequence family to $54.
01:C1A6   8   8   LDA #$2D
01:C1A8   8   8   STA $31           ; Write low byte of $DD2D.
01:C1AA   8   8   LDA #$DD
01:C1AC   8   8   STA $32           ; Complete the new word.
01:C1AE   8   8   LDA #$00
01:C1B0   8   8   JSL $04B967       ; Start sequence zero.
01:C1B4   8   8   JSL $04BCA2       ; Run the common update.
01:C1B8   8   8   JML $02D636       ; Submit without another travel step.
```

### 01:C1BC

Stop flight when the residual visibility byte vanishes.

```asm
; Source    M   X   Instruction       Interpretation
01:C1BC   8   8   LDA $0E
01:C1BE   8   8   BNE $01:C1C5      ; Continue on any nonzero value.
01:C1C0   8   8   LDA #$0A
01:C1C2   8   8   STA $01           ; Queue routine ten. Cleanup runs on a later dispatch.
01:C1C4   8   8   RTL
```

### 01:C1C5

Count eligible flight calls and process leftward motion.

```asm
; Source    M   X   Instruction       Interpretation
01:C1C5   8   8   LDA $38
01:C1C7   8   8   BEQ $01:C1D1      ; Zero does not wrap.
01:C1C9   8   8   DEC $38           ; Count only visible, untransitioned updates.
01:C1CB   8   8   BNE $01:C1D1
01:C1CD   8   8   LDA #$40
01:C1CF   8   8   STA $1F           ; On the sixteenth decrement change the high motion byte from eight to 64.
01:C1D1   8   8   BIT $11
01:C1D3   8   8   BVS $01:C1E6      ; Direction bit six chooses the other branch.
01:C1D5   8   8   JSL $02D6F8       ; Apply leftward motion.
01:C1D9   8   8   REP #$20
01:C1DB  16   8   LDA #$FB00
01:C1DE  16   8   CMP $1A           ; Compare -1280 against the updated velocity.
01:C1E0  16   8   BMI $01:C1F5
01:C1E2  16   8   STA $1A           ; Clamp to -1280 if needed.
01:C1E4  16   8   BRA $01:C1F5
```

### 01:C1E6

Process rightward motion.

```asm
; Source    M   X   Instruction       Interpretation
01:C1E6   8   8   JSL $02D719       ; Apply rightward motion.
01:C1EA   8   8   REP #$20
01:C1EC  16   8   LDA #$0500
01:C1EF  16   8   CMP $1A           ; Compare +1280 against the updated velocity.
01:C1F1  16   8   BPL $01:C1F5
01:C1F3  16   8   STA $1A           ; Clamp on excess positive velocity.
```

### 01:C1F5

Finish flight.

```asm
; Source    M   X   Instruction       Interpretation
01:C1F5  16   8   SEP #$20          ; Restore byte A.
01:C1F7   8   8   JML $02D636       ; Submit after the velocity clamp.
```

### 01:C1FB

Handle the parent's changed mode.

```asm
; Source    M   X   Instruction       Interpretation
01:C1FB   8   8   LDA $0E
01:C1FD   8   8   BEQ $01:C203      ; Zero visibility requests retirement.
01:C1FF   8   8   LDA $0F
01:C201   8   8   BPL $01:C209      ; A nonnegative marker can still advance.
01:C203   8   8   LDA #$0A
01:C205   8   8   STA $01           ; Set routine ten on either terminal condition.
01:C207   8   8   BRA $01:C218      ; Still submit on this path.
```

### 01:C209

Test the first positive marker.

```asm
; Source    M   X   Instruction       Interpretation
01:C209   8   8   BEQ $01:C214      ; Zero advances without the extra call.
01:C20B   8   8   LDA $03
01:C20D   8   8   BNE $01:C214      ; Skip the call if already made.
01:C20F   8   8   INC $03           ; Latch before calling the helper.
01:C211   8   8   JSR $C49D         ; Attempt the one-time action.
01:C214   8   8   JSL $04B94A       ; Advance the sequence.
01:C218   8   8   JML $02D636       ; Submit the current state.
```

### 01:C21C

Handle both offsets four and eight.

```asm
; Source    M   X   Instruction       Interpretation
01:C21C   8   8   LDX $02
01:C21E   8   8   BNE $01:C22C      ; A nonzero mode skips sequence setup.
01:C220   8   8   INC $02           ; Mark initialization done.
01:C222   8   8   LDA #$02
01:C224   8   8   STA $12
01:C226   8   8   LDA #$02
01:C228   8   8   JSL $04B967       ; Select sequence two on fresh entry.
01:C22C   8   8   LDA $0F
01:C22E   8   8   BPL $01:C234      ; Nonnegative marker keeps the routine.
01:C230   8   8   LDA #$0A
01:C232   8   8   STA $01           ; Queue final disposal when negative.
01:C234   8   8   JSL $04B94A       ; Advance even on the update that queued disposal.
01:C238   8   8   JSL $04BCA2
01:C23C   8   8   JML $02D636       ; Return through visibility.
```

### 01:C248

Release the parent.

```asm
; Source    M   X   Instruction       Interpretation
01:C248   8   8   DEC $0A0D         ; Decrement one shared weapon count.
01:C24B   8   8   DEC $0A55         ; Decrement the count raised at $01:C10E.
01:C24E   8   8   JML $02D933       ; Tail-call slot cleanup.
```

### 01:C252

Select the child lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
01:C252   8   8   LDX $01           ; Read the local even routine offset.
01:C254   8   8   JMP ($C257,X)     ; Same six offsets as the parent, separate target table.
```

### 02:D8C4

Search for a free weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8  16   REP #$30
02:D8C6  16  16   LDX #$10D8        ; Begin at $10D8.
02:D8C9  16  16   LDA $0000,X       ; Check the combined active and routine word.
02:D8CC  16  16   BEQ $02:D8C1      ; Zero returns the current address in X with Z set.
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040        ; Advance by 64 bytes.
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318        ; Stop just before $1318.
02:D8D7  16  16   BCC $02:D8C9
02:D8D9  16  16   SEP #$20
02:D8DB   8  16   LDA #$01          ; A full nine-slot pool returns one instead.
02:D8DD   8  16   RTL
```

### 02:D8C1

Report a successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set Z and switch to byte A while retaining the full X address.
02:D8C3   8  16   RTL
```

### 01:C240

Process a child sent to offset eight.

```asm
; Source    M   X   Instruction       Interpretation
01:C240   8   8   LDA #$0A
01:C242   8   8   STA $01           ; Queue routine ten.
01:C244   8   8   JML $04D757       ; Tail-call the separate hit service without a local mode clear.
```

### 01:C263

Initialize an orbiting part.

```asm
; Source    M   X   Instruction       Interpretation
01:C263   8   8   LDA #$02
01:C265   8   8   STA $01           ; Select routine two.
01:C267   8   8   LDA #$FF
01:C269   8   8   STA $10
01:C26B   8   8   INC $0A0D         ; Increment the first count only when this child actually initializes.
01:C26E   8   8   INC $0A55         ; Increment the second count too.
01:C271   8   8   INC $30           ; Begin with contact inhibited.
01:C273   8   8   LDX $0B
01:C275   8   8   LDA $BB28,X       ; Parameter directly indexes the initial motion offset.
01:C278   8   8   STA $37
01:C27A   8   8   LDA #$01
01:C27C   8   8   STA $38           ; One forces a load on the first call.
01:C27E   8   8   LDX $0B
01:C280   8   8   LDA #$0E
01:C282   8   8   TRB $11           ; Clear bits one through three of the inherited attributes.
01:C284   8   8   LDA $BB2C,X
01:C287   8   8   TSB $11           ; Merge the part-specific bits.
01:C289   8   8   REP #$20
01:C28B  16   8   LDA $0B
01:C28D  16   8   AND #$00FF
01:C290  16   8   DEC A             ; Convert parameters one through three to zero-based pairs.
01:C291  16   8   ASL A
01:C292  16   8   TAX
01:C293  16   8   LDA $BB22,X       ; Read horizontal displacement.
01:C296  16   8   AND #$00FF
01:C299  16   8   BIT #$0080
01:C29C  16   8   BEQ $01:C2A1
01:C29E  16   8   ORA #$FF00        ; Extend a negative byte through the high byte.
01:C2A1  16   8   CLC
01:C2A2  16   8   ADC $05
01:C2A4  16   8   STA $05           ; Add the signed offset to inherited integer X.
01:C2A6  16   8   LDA $BB23,X       ; Read the paired Y displacement.
01:C2A9  16   8   AND #$00FF
01:C2AC  16   8   BIT #$0080
01:C2AF  16   8   BEQ $01:C2B4
01:C2B1  16   8   ORA #$FF00
01:C2B4  16   8   CLC
01:C2B5  16   8   ADC $08
01:C2B7  16   8   STA $08           ; Add the signed value to inherited integer Y.
01:C2B9  16   8   LDA #$BB1E
01:C2BC  16   8   STA $20           ; Install $BB1E.
01:C2BE  16   8   LDA #$DCF0
01:C2C1  16   8   STA $31           ; Use $DCF0 initially.
01:C2C3  16   8   LDA $0B
01:C2C5  16   8   AND #$00FF
01:C2C8  16   8   DEC A
01:C2C9  16   8   XBA               ; Move the zero-based part into the high byte.
01:C2CA  16   8   CLC
01:C2CB  16   8   ADC #$B800
01:C2CE  16   8   STA $39           ; Select one of $B800,$B900,$BA00.
01:C2D0  16   8   SEP #$20
01:C2D2   8   8   JSR $C528         ; Reset the selected bank $7F history page.
01:C2D5   8   8   JSR $C4F2         ; Attempt two history readers.
01:C2D8   8   8   STZ $3D           ; Reset the producer cursor.
01:C2DA   8   8   JSR $C3BE         ; Load the first motion record immediately.
01:C2DD   8   8   LDA #$3A
01:C2DF   8   8   STA $16
01:C2E1   8   8   LDA #$03
01:C2E3   8   8   JSL $04B967       ; Start sequence three.
01:C2E7   8   8   LDA $0B
01:C2E9   8   8   CMP #$01
01:C2EB   8   8   BNE $01:C2F1      ; Only parameter one uses the additional service here.
01:C2ED   8   8   JSL $04BCA2
01:C2F1   8   8   JML $02D636       ; Submit without writing a history sample yet.
```

### 01:C2F5

Resume ordinary child handling.

```asm
; Source    M   X   Instruction       Interpretation
01:C2F5   8   8   LDA #$02
01:C2F7   8   8   STA $01           ; Restore routine two.
01:C2F9   8   8   STZ $30           ; Clear contact inhibition.
```

### 01:C2FB

Test residual visibility before child motion.

```asm
; Source    M   X   Instruction       Interpretation
01:C2FB   8   8   LDA $0E
01:C2FD   8   8   BNE $01:C306      ; Continue if nonzero.
01:C2FF   8   8   LDA #$0A
01:C301   8   8   STA $01           ; Queue routine ten.
01:C303   8   8   STZ $02           ; Clear local mode so the history marker will be written.
01:C305   8   8   RTL
```

### 01:C306

Select child motion and publish a sample.

```asm
; Source    M   X   Instruction       Interpretation
01:C306   8   8   LDX $02
01:C308   8   8   JSR ($C312,X)     ; Index a two-word table using local mode.
01:C30B   8   8   JSR $C4D0         ; Save the sample after returning from motion.
01:C30E   8   8   JML $02D636       ; Submit after publication.
```

### 01:C36D

Process a child in routine four.

```asm
; Source    M   X   Instruction       Interpretation
01:C36D   8   8   LDX $02
01:C36F   8   8   BNE $01:C379      ; Nonzero mode skips setup.
01:C371   8   8   INC $02
01:C373   8   8   LDA #$05
01:C375   8   8   JSL $04B967       ; Start sequence five once on mode zero.
01:C379   8   8   LDA $0F
01:C37B   8   8   BPL $01:C383      ; Negative marker requests release.
01:C37D   8   8   LDA #$0A
01:C37F   8   8   STA $01           ; Set routine ten.
01:C381   8   8   STZ $02           ; Clear mode on transition.
01:C383   8   8   JSL $04B94A       ; Advance the sequence even on a negative marker.
01:C387   8   8   JSR $C4D0         ; Still append a history record.
01:C38A   8   8   JML $02D636
```

### 01:C38E

Start a delayed child release.

```asm
; Source    M   X   Instruction       Interpretation
01:C38E   8   8   LDX $02
01:C390   8   8   BNE $01:C3A9      ; A nonzero mode enters the countdown directly.
01:C392   8   8   INC $02           ; Mark initialization complete.
01:C394   8   8   LDA #$1E
01:C396   8   8   STA $38           ; Load thirty ticks.
01:C398   8   8   REP #$20
01:C39A  16   8   PEA $067F         ; Push $06 and $7F for two successive bank pulls.
01:C39D  16   8   PLB               ; Select DB=$7F.
01:C39E  16   8   LDY $3D           ; Use the current history offset.
01:C3A0  16   8   LDA #$FFFF
01:C3A3  16   8   STA ($39),Y       ; Write the $FFFF sentinel in the next X word.
01:C3A5  16   8   PLB               ; Restore DB=$06.
01:C3A6  16   8   SEP #$20
01:C3A8   8   8   RTL               ; Return before the first decrement.
```

### 01:C3A9

Drain the history period.

```asm
; Source    M   X   Instruction       Interpretation
01:C3A9   8   8   LDA $3D
01:C3AB   8   8   CLC
01:C3AC   8   8   ADC #$08          ; Advance the byte cursor by eight with wraparound.
01:C3AE   8   8   STA $3D
01:C3B0   8   8   DEC $38           ; Decrement once per dispatch.
01:C3B2   8   8   BNE $01:C3A8      ; Return without new samples while positive.
01:C3B4   8   8   DEC $0A0D         ; Release the first count.
01:C3B7   8   8   DEC $0A55         ; Release the second count.
01:C3BA   8   8   JML $02D933       ; Clear this weapon slot.
```

### 01:C3BE

Advance a motion countdown.

```asm
; Source    M   X   Instruction       Interpretation
01:C3BE   8   8   DEC $38
01:C3C0   8   8   BNE $01:C3E9      ; Return with the current parameters unless the count reaches zero.
01:C3C2   8   8   LDX $37
01:C3C4   8   8   LDA $BB37,X       ; Read a duration byte at the current offset.
01:C3C7   8   8   BNE $01:C3CD      ; Nonzero accepts the record.
01:C3C9   8   8   STZ $37           ; Zero resets the offset.
01:C3CB   8   8   BRA $01:C3C2      ; Retry from the first record on this same update.
```

### 01:C3CD

Load motion parameters.

```asm
; Source    M   X   Instruction       Interpretation
01:C3CD   8   8   STA $38           ; Install duration.
01:C3CF   8   8   LDA $BB38,X
01:C3D2   8   8   STA $12           ; Set the presentation index.
01:C3D4   8   8   REP #$20
01:C3D6  16   8   LDA $BB39,X
01:C3D9  16   8   STA $1A           ; Set horizontal velocity.
01:C3DB  16   8   LDA $BB3B,X
01:C3DE  16   8   STA $1C           ; Set vertical velocity.
01:C3E0  16   8   SEP #$20
01:C3E2   8   8   LDA $37
01:C3E4   8   8   CLC
01:C3E5   8   8   ADC #$06          ; Skip six bytes to the next record.
01:C3E7   8   8   STA $37           ; Save the new offset.
01:C3E9   8   8   RTS
```

### 01:C42F

Search for the first active weapon with ID three.

```asm
; Source    M   X   Instruction       Interpretation
01:C42F   8   8   REP #$30
01:C431  16  16   LDX #$10D8        ; Start at $10D8.
01:C434  16  16   LDA $0000,X
01:C437  16  16   AND #$00FF        ; Keep only the low status byte.
01:C43A  16  16   BEQ $01:C447      ; Empty slots skip the ID test.
01:C43C  16  16   LDA $000A,X
01:C43F  16  16   AND #$00FF
01:C442  16  16   CMP #$0003        ; Compare only the low ID byte.
01:C445  16  16   BEQ $01:C454      ; The first match ends the scan before eligibility checks.
01:C447  16  16   TXA
01:C448  16  16   CLC
01:C449  16  16   ADC #$0040        ; Advance by 64.
01:C44C  16  16   CMP #$1318
01:C44F  16  16   BPL $01:C499      ; Exhaustion returns clear carry.
01:C451  16  16   TAX
01:C452  16  16   BRA $01:C434
```

### 01:C454

Qualify the candidate and absorb its coordinates.

```asm
; Source    M   X   Instruction       Interpretation
01:C454  16  16   SEP #$20
01:C456   8  16   LDA $0001,X
01:C459   8  16   CMP #$02          ; Accept routine two or six.
01:C45B   8  16   BEQ $01:C461
01:C45D   8  16   CMP #$06
01:C45F   8  16   BNE $01:C499      ; An unsuitable first match ends the entire search.
01:C461   8  16   LDA $0002,X
01:C464   8  16   CMP #$02
01:C466   8  16   BNE $01:C499      ; Require substate two.
01:C468   8  16   JSL $04CC5C       ; Call the shared overlap test.
01:C46C   8  16   BCC $01:C499      ; Carry clear means no transition.
01:C46E   8  16   REP #$20
01:C470  16  16   LDA $0005,X
01:C473  16  16   STA $05           ; Copy candidate X.
01:C475  16  16   LDA $0008,X
01:C478  16  16   STA $08           ; Copy candidate Y.
01:C47A  16  16   BIT $0010,X       ; Word BIT selects candidate direction from bit six at offset $11.
01:C47D  16  16   BVC $01:C48B      ; Clear takes the right-side displacement.
01:C47F  16  16   LDA $1E5D
01:C482  16  16   SEC
01:C483  16  16   SBC #$0080
01:C486  16  16   STA $0005,X       ; Set the target slot X to camera X minus 128.
01:C489  16  16   BRA $01:C495
```

### 01:C48B

Move a left-facing candidate off the other side.

```asm
; Source    M   X   Instruction       Interpretation
01:C48B  16  16   LDA $1E5D
01:C48E  16  16   CLC
01:C48F  16  16   ADC #$0180        ; Add 384 to camera X.
01:C492  16  16   STA $0005,X       ; Change candidate X without clearing the slot.
01:C495  16  16   SEP #$30          ; Restore byte registers for both directions.
01:C497   8   8   SEC               ; Report success.
01:C498   8   8   RTS
```

### 01:C499

Decline fusion.

```asm
; Source    M   X   Instruction       Interpretation
01:C499  16  16   SEP #$30          ; Restore both widths on every rejection.
01:C49B   8   8   CLC               ; Return clear carry.
01:C49C   8   8   RTS
```

### 01:C49D

Create the fused burst.

```asm
; Source    M   X   Instruction       Interpretation
01:C49D   8   8   SEP #$20
01:C49F   8   8   REP #$10
01:C4A1   8  16   LDY #$0004        ; Start at parameter four.
01:C4A4   8  16   JSL $02D8C4       ; Allocate another weapon.
01:C4A8   8  16   BNE $01:C4CD      ; Abort remaining requests on the first failure.
01:C4AA   8  16   INC $0000,X
01:C4AD   8  16   LDA $BB32,Y       ; Look up the ID at index Y.
01:C4B0   8  16   STA $000A,X
01:C4B3   8  16   TYA
01:C4B4   8  16   STA $000B,X       ; Assign the current descending parameter.
01:C4B7   8  16   LDA $11
01:C4B9   8  16   STA $0011,X       ; Inherit attributes.
01:C4BC   8  16   REP #$20
01:C4BE  16  16   LDA $05
01:C4C0  16  16   STA $0005,X       ; Copy parent X.
01:C4C3  16  16   LDA $08
01:C4C5  16  16   STA $0008,X       ; Copy parent Y.
01:C4C8  16  16   SEP #$20
01:C4CA   8  16   DEY
01:C4CB   8  16   BPL $01:C4A4      ; Include parameter zero on the final successful iteration.
01:C4CD   8  16   SEP #$10
01:C4CF   8   8   RTS
```

### 01:C4D0

Write the current history record.

```asm
; Source    M   X   Instruction       Interpretation
01:C4D0   8   8   REP #$20
01:C4D2  16   8   PEA $067F
01:C4D5  16   8   PLB               ; Select DB=$7F.
01:C4D6  16   8   LDY $3D           ; Use the byte ring offset.
01:C4D8  16   8   LDA $05
01:C4DA  16   8   STA ($39),Y       ; Write X at offset zero.
01:C4DC  16   8   INY
01:C4DD  16   8   INY
01:C4DE  16   8   LDA $08
01:C4E0  16   8   STA ($39),Y       ; Write Y at offset two.
01:C4E2  16   8   INY
01:C4E3  16   8   INY
01:C4E4  16   8   SEP #$20
01:C4E6   8   8   LDA $12
01:C4E8   8   8   STA ($39),Y       ; Write presentation index at offset four.
01:C4EA   8   8   PLB               ; Reinstall DB=$06.
01:C4EB   8   8   TYA
01:C4EC   8   8   CLC
01:C4ED   8   8   ADC #$04          ; Add four to Y, which already advanced by four.
01:C4EF   8   8   STA $3D           ; Publish the next offset modulo 256.
01:C4F1   8   8   RTS
```

### 01:C4F2

Create history readers in the smaller object pool.

```asm
; Source    M   X   Instruction       Interpretation
01:C4F2   8   8   REP #$10
01:C4F4   8  16   LDY #$0001        ; Begin at parameter one.
01:C4F7   8  16   JSL $02D859       ; Try a small slot.
01:C4FB   8  16   BNE $01:C525      ; Exhaustion ends the requests without aborting the orb.
01:C4FD   8  16   LDA #$88
01:C4FF   8  16   STA $0000,X       ; Publish status $88.
01:C502   8  16   LDA #$32
01:C504   8  16   STA $000A,X       ; Assign small-object ID $32.
01:C507   8  16   LDA $11
01:C509   8  16   STA $0011,X
01:C50C   8  16   TYA
01:C50D   8  16   STA $000B,X       ; Use parameter one then zero.
01:C510   8  16   LDA $18
01:C512   8  16   STA $0018,X
01:C515   8  16   REP #$20
01:C517  16  16   TDC
01:C518  16  16   STA $000C,X       ; Link the orbiter direct page.
01:C51B  16  16   LDA $39
01:C51D  16  16   STA $001A,X       ; Copy its history base.
01:C520  16  16   SEP #$20
01:C522   8  16   DEY
01:C523   8  16   BPL $01:C4F7      ; Repeat through zero.
01:C525   8  16   SEP #$10
01:C527   8   8   RTS
```

### 01:C528

Initialize the history page.

```asm
; Source    M   X   Instruction       Interpretation
01:C528   8   8   REP #$30
01:C52A  16  16   PEA $067F
01:C52D  16  16   PLB               ; Select DB=$7F.
01:C52E  16  16   LDY #$00FE        ; Begin at offset $FE with word indexes.
01:C531  16  16   LDA #$0000
01:C534  16  16   STA ($39),Y       ; Clear the final two words in each eight-byte record.
01:C536  16  16   DEY
01:C537  16  16   DEY
01:C538  16  16   STA ($39),Y
01:C53A  16  16   DEY
01:C53B  16  16   DEY
01:C53C  16  16   LDA #$7F00        ; Use $7F00 as an initial far coordinate.
01:C53F  16  16   STA ($39),Y       ; Store it into the Y and X words.
01:C541  16  16   DEY
01:C542  16  16   DEY
01:C543  16  16   STA ($39),Y
01:C545  16  16   DEY
01:C546  16  16   DEY
01:C547  16  16   BPL $01:C531      ; Process all 32 records.
01:C549  16  16   PLB               ; Reinstall DB=$06.
01:C54A  16  16   SEP #$30
01:C54C   8   8   RTS
```

### 02:D933

Clear a retired weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear status and phase.
02:D937  16   8   STZ $02           ; Clear local mode and latch.
02:D939  16   8   STZ $0E           ; Reset visibility and sequence marker.
02:D93B  16   8   STZ $2C           ; Clear contact state.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 80:DB9F

Run a normal weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20
80:DBA1  16   8   LDA #$10D8        ; Begin at $10D8.
80:DBA4  16   8   TCD
80:DBA5  16   8   SEP #$30          ; Narrow both widths before checking the active flag.
80:DBA7   8   8   LDA $00
80:DBA9   8   8   BEQ $80:DBAE      ; Skip unoccupied slots.
80:DBAB   8   8   JSR $DBEF         ; Normal dispatch first saves coordinates.
80:DBAE   8   8   LDA $1F25
80:DBB1   8   8   BNE $80:DBDC      ; A changed gate can switch the increment path.
80:DBB3   8   8   REP #$21
80:DBB5  16   8   TDC
80:DBB6  16   8   ADC #$0040        ; Advance one 64-byte slot.
80:DBB9  16   8   CMP #$1318
80:DBBC  16   8   BCC $80:DBA4      ; Continue below $1318.
80:DBBE  16   8   SEP #$30
80:DBC0   8   8   RTS
```

### 80:DBC1

Run a restricted weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC1   8   8   REP #$20
80:DBC3  16   8   LDA #$10D8
80:DBC6  16   8   TCD
80:DBC7  16   8   SEP #$30          ; Restore byte widths.
80:DBC9   8   8   LDA $00
80:DBCB   8   8   BEQ $80:DBDC
80:DBCD   8   8   BPL $80:DBD4      ; A positive flag bypasses weapon logic.
80:DBCF   8   8   JSR $DBF9         ; A negative flag enters after the position snapshot.
80:DBD2   8   8   BRA $80:DBDC
```

### 80:DBD4

Refresh visibility and advance.

```asm
; Source    M   X   Instruction       Interpretation
80:DBD4   8   8   LDA $0E
80:DBD6   8   8   BPL $80:DBDC      ; Bit seven clear skips the refresh.
80:DBD8   8   8   JSL $02D636
80:DBDC   8   8   LDA $1F25
80:DBDF   8   8   BEQ $80:DBAE      ; A clear gate returns to normal traversal.
80:DBE1   8   8   REP #$21
80:DBE3  16   8   TDC
80:DBE4  16   8   ADC #$0040        ; Advance one slot.
80:DBE7  16   8   CMP #$1318
80:DBEA  16   8   BCC $80:DBC6
80:DBEC  16   8   SEP #$30
80:DBEE   8   8   RTS
```

### 80:DBEF

Prepare dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22           ; Preserve previous integer X.
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24           ; Preserve previous integer Y.
80:DBF9  16   8   SEP #$20          ; Restricted calls enter here.
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Clear the previous visibility high bit.
```

### 01:C316

Resolve owner state before orbital movement.

```asm
; Source    M   X   Instruction       Interpretation
01:C316   8   8   JSR $C3FD         ; Inspect the linked parent.
01:C319   8   8   BEQ $01:C35E      ; Zero keeps the orbiter attached.
01:C31B   8   8   BCC $01:C323      ; Nonzero with clear carry retires every variant.
01:C31D   8   8   LDA $0B
01:C31F   8   8   CMP #$01
01:C321   8   8   BNE $01:C32A      ; A struck parent can detach only variants two and three.
01:C323   8   8   LDA #$0A
01:C325   8   8   STA $01           ; Queue delayed retirement for variant one or a lost owner.
01:C327   8   8   STZ $02           ; Clear the mode to ensure the marker is written.
01:C329   8   8   RTS
```

### 01:C32A

Detach the two outer orbiters.

```asm
; Source    M   X   Instruction       Interpretation
01:C32A   8   8   LDA #$02
01:C32C   8   8   STA $02           ; Select independent motion.
01:C32E   8   8   STZ $30           ; Remove contact inhibition.
01:C330   8   8   LDA $0B
01:C332   8   8   DEC A
01:C333   8   8   DEC A
01:C334   8   8   TAX               ; Use parameter minus two as a byte index.
01:C335   8   8   LDA #$20
01:C337   8   8   JSL $018CA4       ; Apply the direction helper to 32.
01:C33B   8   8   STA $1F           ; Store signed horizontal acceleration.
01:C33D   8   8   LDA $BB30,X       ; Choose +16 or -16 by variant.
01:C340   8   8   STA $1E
01:C342   8   8   REP #$30
01:C344  16  16   LDX $0C           ; Follow the owner pointer.
01:C346  16  16   LDA $0005,X
01:C349  16  16   STA $05           ; Snap integer X while retaining the fraction.
01:C34B  16  16   LDA $0008,X
01:C34E  16  16   STA $08           ; Snap integer Y likewise.
01:C350  16  16   LDA #$0200
01:C353  16  16   JSL $018CA4       ; Apply the direction helper to 512 as a word.
01:C357  16  16   STA $1A           ; Store initial horizontal velocity.
01:C359  16  16   STZ $1C           ; Begin with zero vertical velocity.
01:C35B  16  16   SEP #$30
01:C35D   8   8   RTS
```

### 01:C35E

Continue attached movement.

```asm
; Source    M   X   Instruction       Interpretation
01:C35E   8   8   JSR $C3BE         ; Advance the pattern timer first.
01:C361   8   8   JSL $02D78E       ; Integrate the current velocities.
01:C365   8   8   JMP $C3EA         ; Tail-call the helper adding the parent displacement.
```

### 01:C368

Update detached motion.

```asm
; Source    M   X   Instruction       Interpretation
01:C368   8   8   JSL $02D7C2       ; Use the independent acceleration service.
01:C36C   8   8   RTS
```

### 01:C3EA

Inherit only the horizontal movement of the owner.

```asm
; Source    M   X   Instruction       Interpretation
01:C3EA   8   8   REP #$30
01:C3EC  16  16   LDX $0C
01:C3EE  16  16   LDA $0005,X       ; Read current integer X.
01:C3F1  16  16   SEC
01:C3F2  16  16   SBC $0022,X       ; Subtract the saved integer X.
01:C3F5  16  16   CLC
01:C3F6  16  16   ADC $05           ; Add the difference to the child after its own movement.
01:C3F8  16  16   STA $05           ; Preserve the child fractional byte.
01:C3FA  16  16   SEP #$30
01:C3FC   8   8   RTS
```

### 01:C3FD

Decide whether to keep following.

```asm
; Source    M   X   Instruction       Interpretation
01:C3FD   8   8   REP #$10
01:C3FF   8  16   LDX $0C           ; Follow the link at offset twelve.
01:C401   8  16   LDA $0000,X
01:C404   8  16   BEQ $01:C429      ; A zero status invalidates the parent.
01:C406   8  16   LDA $000A,X
01:C409   8  16   CMP $0A
01:C40B   8  16   BNE $01:C429      ; Different IDs invalidate the link.
01:C40D   8  16   LDA $0001,X
01:C410   8  16   CMP #$04
01:C412   8  16   BEQ $01:C423      ; Parent routine four requests a split.
01:C414   8  16   CMP #$08
01:C416   8  16   BEQ $01:C423      ; So does routine eight, before testing the mode.
01:C418   8  16   LDA $0002,X
01:C41B   8  16   BNE $01:C429      ; Any remaining parent with nonzero mode ends attachment.
01:C41D   8  16   SEP #$10
01:C41F   8   8   LDA #$00          ; A live matching parent with zero mode returns zero.
01:C421   8   8   CLC               ; Carry clear.
01:C422   8   8   RTS
```

### 01:C423

Report the two split cases.

```asm
; Source    M   X   Instruction       Interpretation
01:C423   8  16   SEP #$10
01:C425   8   8   LDA #$01
01:C427   8   8   SEC               ; Carry set and A equal to one.
01:C428   8   8   RTS
```

### 01:C429

Report loss or fusion.

```asm
; Source    M   X   Instruction       Interpretation
01:C429   8  16   SEP #$10
01:C42B   8   8   LDA #$01
01:C42D   8   8   CLC               ; Carry clear and A equal to one.
01:C42E   8   8   RTS
```

### 80:DB17

Resolve the independent history-reader family.

```asm
; Source    M   X   Instruction       Interpretation
80:DB17   8   8   LDA $0A
80:DB19   8   8   ASL A             ; Double $32 for the small-object table.
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; Select word at $F58B, separate from the player weapon directory.
```

### 80:F69F

Bridge to the small-object reader.

```asm
; Source    M   X   Instruction       Interpretation
80:F69F   8   8   JSL $018756       ; Call with D pointing to the small slot.
80:F6A3   8   8   RTS
```

### 01:8756

Test the reader's global abort.

```asm
; Source    M   X   Instruction       Interpretation
01:8756   8   8   BIT $1F5F
01:8759   8   8   BVC $01:875F      ; Clear bit six continues.
01:875B   8   8   JML $02D928       ; Set bit six enters immediate disposal without a local counter decrement.
```

### 01:875F

Initialize or fetch one delayed position.

```asm
; Source    M   X   Instruction       Interpretation
01:875F   8   8   LDX $01
01:8761   8   8   BNE $01:8776      ; Skip setup once initialized.
01:8763   8   8   LDA #$88
01:8765   8   8   STA $00           ; Set the active byte to $88.
01:8767   8   8   INC $0A82         ; Count the reader.
01:876A   8   8   INC $01
01:876C   8   8   LDA #$3A
01:876E   8   8   STA $16
01:8770   8   8   LDA #$04
01:8772   8   8   JSL $04B967       ; Select sequence four.
01:8776   8   8   REP #$30
01:8778  16  16   LDA $0B
01:877A  16  16   AND #$00FF        ; Mask the reader parameter.
01:877D  16  16   ASL A             ; Index word offsets.
01:877E  16  16   TAY
01:877F  16  16   LDX $0C           ; Follow the weapon slot link.
01:8781  16  16   LDA $003D,X       ; Read the producer write offset and the adjacent byte.
01:8784  16  16   CLC
01:8785  16  16   ADC $B7DE,Y       ; Add the parameter-specific lag.
01:8788  16  16   AND #$00FF        ; Wrap into a single page.
01:878B  16  16   TAY
01:878C  16  16   PEA $067F
01:878F  16  16   PLB               ; Switch DB to $7F.
01:8790  16  16   LDA ($1A),Y       ; Read a word X coordinate from the history.
01:8792  16  16   CMP #$FFFF        ; Compare with the end sentinel.
01:8795  16  16   BNE $01:87A1
01:8797  16  16   PLB               ; Restore DB to $06 on end.
01:8798  16  16   SEP #$20
01:879A   8  16   DEC $0A82         ; Release one reader count.
01:879D   8  16   JML $02D928       ; Clear the small slot.
```

### 01:87A1

Consume a valid sample.

```asm
; Source    M   X   Instruction       Interpretation
01:87A1  16  16   STA $05           ; Copy integer X.
01:87A3  16  16   INY
01:87A4  16  16   INY
01:87A5  16  16   LDA ($1A),Y       ; Read Y at plus two.
01:87A7  16  16   STA $08
01:87A9  16  16   INY
01:87AA  16  16   INY
01:87AB  16  16   SEP #$20
01:87AD   8  16   LDA ($1A),Y       ; Read presentation byte at plus four.
01:87AF   8  16   STA $12
01:87B1   8  16   PLB               ; Restore DB to $06.
01:87B2   8  16   SEP #$10
01:87B4   8   8   JML $02D636       ; Submit the delayed effect.
```

### 02:D6F8

Accelerate before moving left.

```asm
; Source    M   X   Instruction       Interpretation
02:D6F8   8   8   PHP
02:D6F9   8   8   REP #$20
02:D6FB  16   8   SEC
02:D6FC  16   8   LDA $1E
02:D6FE  16   8   AND #$00FF        ; Mask one acceleration byte.
02:D701  16   8   SBC $1C
02:D703  16   8   EOR #$FFFF
02:D706  16   8   INC A
02:D707  16   8   STA $1C           ; Subtract it from the Y velocity.
02:D709  16   8   SEC
02:D70A  16   8   LDA $1F
02:D70C  16   8   AND #$00FF        ; Mask the other acceleration byte.
02:D70F  16   8   SBC $1A
02:D711  16   8   EOR #$FFFF
02:D714  16   8   INC A
02:D715  16   8   STA $1A           ; Subtract it from the X velocity.
02:D717  16   8   BRA $02:D78F      ; Continue to integration.
```

### 02:D719

Accelerate before moving right.

```asm
; Source    M   X   Instruction       Interpretation
02:D719   8   8   PHP
02:D71A   8   8   REP #$20
02:D71C  16   8   SEC
02:D71D  16   8   LDA $1E
02:D71F  16   8   AND #$00FF
02:D722  16   8   SBC $1C
02:D724  16   8   EOR #$FFFF
02:D727  16   8   INC A
02:D728  16   8   STA $1C           ; Update Y with the same sign convention.
02:D72A  16   8   CLC
02:D72B  16   8   LDA $1F
02:D72D  16   8   AND #$00FF
02:D730  16   8   ADC $1A
02:D732  16   8   STA $1A           ; Add the horizontal acceleration.
02:D734  16   8   BRA $02:D78F      ; Integrate before the caller clamps velocity.
```

### 02:D78E

Integrate both signed velocities.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP               ; Direct movement entry saves flags. Acceleration routines enter one byte later.
02:D78F   8   8   REP #$21
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A           ; Add signed X velocity to the low position word including fraction.
02:D795  16   8   STA $04
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06           ; Propagate sign and carry.
02:D7A2   8   8   STA $06
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract upward-positive Y velocity.
02:D7AB  16   8   STA $07
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Propagate sign and borrow.
02:D7BE   8   8   STA $09
02:D7C0   8   8   PLP               ; Restore caller flags and widths.
```

### 02:D7C1

Return after integration.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; End the long call.
```

### 01:8CA4

Apply the direction sign.

```asm
; Source    M   X   Instruction       Interpretation
01:8CA4  16  16   PHP
01:8CA5  16  16   REP #$20
01:8CA7  16  16   BIT $10           ; Use bit six of +$11.
01:8CA9  16  16   BVC $01:8CB1      ; When clear return the original value.
01:8CAB  16  16   EOR #$FFFF        ; Otherwise negate the low word, with byte callers keeping the low byte.
01:8CAE  16  16   INC A
01:8CAF  16  16   PLP               ; Restore incoming widths.
```

### 01:8CB0

Return the negated result.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB0  16  16   RTL               ; Width-independent return.
```

### 01:8CB1

Restore flags when no sign change is required.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB1  16  16   PLP               ; Preserve incoming widths.
```

### 01:8CB2

Return the unchanged operand.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB2  16  16   RTL               ; Long return to the caller.
```

### 04:D757

Attempt an impact effect.

```asm
; Source    M   X   Instruction       Interpretation
04:D757   8   8   PHP
04:D758   8   8   SEP #$20
04:D75A   8   8   REP #$10
04:D75C   8  16   JSL $02D859       ; Allocate from the small pool.
04:D760   8  16   BNE $04:D77F      ; Full pool skips the effect.
04:D762   8  16   INC $0000,X
04:D765   8  16   LDA #$09
04:D767   8  16   STA $000A,X       ; Use effect $09.
04:D76A   8  16   LDA #$01
04:D76C   8  16   STA $000B,X       ; Parameter one.
04:D76F   8  16   REP #$20
04:D771  16  16   LDA $33
04:D773  16  16   STA $0005,X       ; Copy the stored contact X.
04:D776  16  16   LDA $35
04:D778  16  16   STA $0008,X       ; Copy the stored contact Y.
04:D77B  16  16   TDC
04:D77C  16  16   STA $001A,X       ; Link to the weapon.
04:D77F  16  16   PLP               ; Restore caller widths.
```

### 04:D780

Return from the hit service.

```asm
; Source    M   X   Instruction       Interpretation
04:D780   8   8   RTL               ; The orbiter is already queued for retirement.
```

### 04:944C

Request a weapon for the first arm action.

```asm
; Source    M   X   Instruction       Interpretation
04:944C   8   8   JSL $02D8C4       ; The allocator returns a word slot address in X.
```

### 04:9450

Accept an allocated weapon.

```asm
; Source    M   X   Instruction       Interpretation
04:9450   8  16   BNE $04:945F      ; Failure skips setup.
04:9452   8  16   JSR $9C86         ; Initialize the weapon in X.
04:9455   8  16   LDA #$60
04:9457   8  16   STA $003C,X       ; Write $60 on this path.
04:945A   8  16   STA $1F44
04:945D   8  16   SEP #$10          ; Restore byte indexes.
```

### 04:999F

Request a weapon on the alternative arm path.

```asm
; Source    M   X   Instruction       Interpretation
04:999F   8   8   JSL $02D8C4       ; Use the same weapon pool.
```

### 04:99A3

Accept this allocation.

```asm
; Source    M   X   Instruction       Interpretation
04:99A3   8  16   BNE $04:99B6      ; Exhaustion bypasses creation.
04:99A5   8  16   JSR $9C86         ; Use the same initializer.
04:99A8   8  16   LDA #$02
04:99AA   8  16   TSB $A5
04:99AC   8  16   LDA #$86
04:99AE   8  16   STA $003C,X       ; Write $86 instead.
04:99B1   8  16   STA $1F44
04:99B4   8  16   SEP #$10
```

### 04:9C86

Select the first arm weapon.

```asm
; Source    M   X   Instruction       Interpretation
04:9C86   8  16   LDA #$00
04:9C88   8  16   XBA               ; Clear hidden accumulator high byte.
04:9C89   8  16   LDA $B6
04:9C8B   8  16   ASL A
04:9C8C   8  16   CLC
04:9C8D   8  16   ADC $8E           ; Combine twice the player selector with the first stored request.
04:9C8F   8  16   TAY
04:9C90   8  16   LDA $B3F4,Y       ; Offsets one and two return $1D.
04:9C93   8  16   STA $000A,X       ; Write the resulting weapon ID.
04:9C96   8  16   INC A
04:9C97   8  16   STA $1F1E
04:9C9A   8  16   STZ $8E           ; Clear the stored request.
04:9C9C   8  16   LDA #$08
04:9C9E   8  16   STA $0018,X
04:9CA1   8  16   STZ $0012,X
04:9CA4   8  16   BRA $04:9CCB      ; Join the common parameter setup.
```

### 04:9CCB

Claim and count the shot.

```asm
; Source    M   X   Instruction       Interpretation
04:9CCB   8  16   LDA $B6
04:9CCD   8  16   STA $000B,X       ; Player selector zero gives parent parameter zero.
04:9CD0   8  16   LDA #$05
04:9CD2   8  16   JSL $01802B
04:9CD6   8  16   INC $0000,X       ; Activate the slot.
04:9CD9   8  16   INC $35           ; Increment player count.
04:9CDB   8  16   RTS
```

### 02:D7C2

Apply signed acceleration to a detached orbiter.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C2   8   8   PHP
02:D7C3   8   8   REP #$20
02:D7C5  16   8   SEC
02:D7C6  16   8   LDA $1E
02:D7C8  16   8   AND #$00FF
02:D7CB  16   8   BIT #$0080
02:D7CE  16   8   BEQ $02:D7D3
02:D7D0  16   8   ORA #$FF00        ; Sign extend Y acceleration.
02:D7D3  16   8   SBC $1C
02:D7D5  16   8   EOR #$FFFF
02:D7D8  16   8   INC A
02:D7D9  16   8   STA $1C           ; Store old Y speed minus acceleration.
02:D7DB  16   8   SEC
02:D7DC  16   8   LDA $1F
02:D7DE  16   8   AND #$00FF
02:D7E1  16   8   BIT #$0080
02:D7E4  16   8   BEQ $02:D7E9
02:D7E6  16   8   ORA #$FF00        ; Sign extend X acceleration.
02:D7E9  16   8   SBC $1A
02:D7EB  16   8   EOR #$FFFF
02:D7EE  16   8   INC A
02:D7EF  16   8   STA $1A           ; Store old X speed minus acceleration.
02:D7F1  16   8   BRA $02:D78F      ; Continue to position integration.
```

## Sources

- `XSharp/Engine/Players/X3ArmOrbControl.cs`
- `XSharp/Engine/Players/X3CrossShotControl.cs`
- `XSharp/Engine/Entities/Weapons/X3ArmOrbWeapon.cs`
- `XSharp.Tests/X3ArmOrbTests.cs`
- `XSharp.Tests/Fixtures/Armor/x3-arm-orbs-capture.json`
- `XSharp.Tests/Fixtures/Armor/x3-arm-orbs.csv`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `docs/parity/native-code/x3/x3-triad-thunder.md`
- `docs/parity/native-code/x3/x3-service-04d757.md`

## Open questions

- The existing pinned CSV is evidence for a limited set of equipped-arm cases. In first, the core changes from velocity 248 with one tick remaining at step 173 to 312 at step 174. In cross, step 239 changes the core mode to one and puts all three orbiters in routine ten. On step 257 parameters four through one occupy slots four through seven and parameter zero occupies slot eight. No new emulation or build was run.
- X3ArmOrbWeapon.OnThink filters for the first eligible overlapping full shot. The native scan first stops at the lowest occupied ID three, then rejects wrong phase, substate or contact without trying a later candidate. A difference would require simultaneous candidates. Their reachability is unresolved.
- X3ArmOrbControl.StepOrbiter groups routines four and eight. The original child offset eight immediately queues release and attempts effect $09. Offset four runs a sequence. The managed lifetime timer does not by itself model the two independent history readers. Pool pressure, early abort and frame-level presentation remain untested.
- The archived capture hash matches its manifest. All 654 non-core $1D rows reference $10D8 and the expected history page. The 645 adjacent orbiter pairs agree with +8 modulo 256 except when advancement is intentionally skipped by the visibility exit or first marker write. Those skipped pairs were checked for zero change. The capture lacks the actual bank $7F pages and reader records.
