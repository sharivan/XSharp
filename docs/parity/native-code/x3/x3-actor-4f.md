# X3 — Actor $4F spawned by the stage 01 room controller

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. No direct type 3 ID $4F appears in the placement inventory. Stage 01 row 41 at $3C:D293 is ID $2C, parameter zero at (2720,1408), identified as Genjibo in the room review. Its action six attempts $4F on the thirtieth decrement from 120. The child inherits integer X and integer Y plus 32, then adjusts the low Y byte by minus eight. No explicit parent address is stored. The child releases the player after its opening, controls a global BG3 record, traverses the room, reacts to health changes and selects an eight-jump cycle strictly below half HP. The end path clears the shared bit set by $2C. These instructions establish a runtime relationship without relying on a second direct placement or assuming a separate name.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Current slot at D | +$00 | 1 | Allocation increments the free status byte. Enemy slots are 64 bytes apart. | `05:BAED`, `02:D8AC` |
| Current slot at D | +$01 | 1 | Primary dispatch offsets 0, 2, 4, 6, 8 and 10. Four starts the terminal sequence. | `3C:BECE`, `3C:BFC4`, `3C:BFEF` |
| Current slot at D | +$02 | 1 | Secondary selector. During entry it has four phases. Active offsets zero through eight index five handlers. | `3C:BF04`, `3C:BFCB`, `3C:BFCD`, `3C:C059`, `3C:C0A4`, `3C:C1C3`, `3C:C167` |
| Current slot at D | +$03 | 1 | Even byte offset within the active handler. Each table has its own length. | `3C:C011`, `3C:C05F`, `3C:C0AE`, `3C:C16A`, `3C:C23A` |
| Current slot at D | +$05 | 2 | Integer X copied from the parent. The rectangular path changes only the low byte, but camera gating reads the full word. | `05:BAF9`, `3C:BF32`, `3C:C11D`, `3C:C145`, `02:DAF0` |
| Current slot at D | +$08 | 2 | Integer Y set to parent Y plus 32. The ground gate subtracts eight from the low byte only. | `05:BB02`, `3C:BF3C`, `3C:C131`, `3C:C159` |
| Current slot at D | +$0A | 1 | Type 3 ID $4F in the child. The parent dispatches independently as $2C. | `05:BAF2`, `80:DD20` |
| Current slot at D | +$1A | 2 | Signed X velocity in 1/256 pixel units. Initial travel uses minus four pixels, later jumps start at minus two. | `3C:C17D`, `3C:C17F`, `3C:C235`, `3C:C2BA`, `3C:C2BC` |
| Current slot at D | +$1C | 2 | Positive-up Y velocity. The reaction uses six pixels regardless of the three difference branches. The jump table supplies high bytes. | `3C:C1E3`, `3C:C1E5`, `3C:C2CF`, `3C:C2D1` |
| Current slot at D | +$1E | 1 | Vertical acceleration set to 64 subpixels during hops and zeroed after the ground reaction. | `3C:C1E9`, `3C:C21A`, `3C:C2D5` |
| Current slot at D | +$20 | 2 | Little-endian descriptor $CDE3 under normal DBR $06. Two five-byte records with centered 24-pixel half-extents precede the jump table. | `3C:BF2C`, `3C:BF30` |
| Current slot at D | +$26 | 3 | One byte each for contact damage, HP and receiver. This initializer supplies three, eighteen and $18 directly. | `3C:BF5B`, `3C:BF50`, `3C:BF5F`, `3C:BFE4`, `3C:C432` |
| Current slot at D | +$2B | 1 | Terrain feedback. Low two bits indicate side contact, bit two floor. Simultaneous floor suppresses the airborne reflection. | `3C:C198`, `3C:C19A`, `3C:C1AA`, `3C:C209`, `3C:C2EE` |
| Current slot at D | +$30 | 1 | Suppression byte decremented only when nonzero on the normal active path. | `3C:BF4C`, `3C:BFD0`, `3C:BFD4`, `3C:C055` |
| Current slot at D | +$3A | 1 | Countdown reused for the sixty-visit resource delay and 120-visit release delay. | `3C:BFA9`, `3C:BFB0`, `3C:C04A`, `3C:C04D` |
| Current slot at D | +$3D | 3 | Three wrapping accumulator bytes published after consuming their respective pending steps. | `3C:BF9B`, `3C:BF9D`, `3C:BF9F`, `3C:C3A6`, `3C:C3B6`, `3C:C3C6`, `3C:C3D0`, `3C:C3D5`, `3C:C3DA` |
| Low WRAM | $0880 | 40 | Global per-encounter workspace cleared in twenty aligned word stores. First byte grows to 48 during the opening. | `3C:BF15`, `3C:C033` |
| Low WRAM | $0884 | 1 | Half the initial HP, nine. A current low-five-bit HP of nine still chooses the ordinary cycle. | `3C:BF56`, `3C:C274`, `3C:C276`, `3C:C279` |
| Low WRAM | $0888 | 3 | Pending step counts. Each nonzero byte consumes one step per active dispatch. | `3C:C39D`, `3C:C3AD`, `3C:C3BD` |
| Low WRAM | $088B | 3 | Signed additive steps applied modulo 256. Reflection reverses the third byte alongside X velocity. | `3C:C3A3`, `3C:C3B3`, `3C:C3C3`, `3C:C22A` |
| Low WRAM | $088E | 1 | Step increment. Initially plus or minus one according to bit six of the local flags. | `3C:C077`, `3C:C092`, `3C:C0DB`, `3C:C289` |
| Low WRAM | $088F | 1 | Recovery timer decremented after the weapon scan. A new hit starts at sixty and reaches 59 on that same active update. | `3C:BFE8`, `3C:C404`, `3C:C409`, `3C:C432` |
| Low WRAM | $0890 | 1 | Terminal countdown. Starts at $F0 and decrements on primary-four visits only. | `3C:BFF3`, `3C:C37B` |
| Low WRAM | $0892 | 1 | Cadence byte reused across ramps. Some phases test it before decrement while others decrement first. | `3C:C081`, `3C:C089`, `3C:C0CA`, `3C:C0CF`, `3C:C299` |
| Low WRAM | $0898 | 1 | Reflection count. Reset on exactly eight in the ground traversal. Other calls to the same reflection helper increment it too. | `3C:C1B5`, `3C:C1BC`, `3C:C221`, `3C:C2F2` |
| Low WRAM | $089F | 1 | Zero-based launch index. The eighth floor contact exits before a ninth speed read. | `3C:C2B5`, `3C:C2C9`, `3C:C2FB`, `3C:C301` |
| Low WRAM | $08A1 | 1 | Previous HP sample. The ground reaction tests raw inequality before masking the current HP. | `3C:BF52`, `3C:C18D`, `3C:C1A3`, `3C:C1EF` |
| Low WRAM | $1E28 | 8 | Eight-byte publication record. First byte eight, followed by three accumulators, two size bytes, sixteen and the value from $0883. | `3C:C3CB`, `3C:C3D0`, `3C:C3D5`, `3C:C3DA`, `3C:C3E0`, `3C:C3E6`, `3C:C3EB`, `3C:C3F1` |
| Low WRAM | $1F5F | 1 | Bit zero is set by the placed actor and cleared by the terminal path of the dynamically created actor. | `05:B9DB`, `3C:C38D` |
| ROM bank $06 | $CDED | 8 | One-byte launch speeds 3, 4, 5, 6, 5, 4, 3 and 2 in upward pixels per step. | `3C:C2C9`, `3C:C2CC`, `3C:C2CF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `3C:BED3` | `04 BF` | `3C` | `3C:BF04` | `3C:BED0` | Initialize in four phases. |
| `3C:BED5` | `CB BF` | `3C` | `3C:BFCB` | `3C:BED0` | Run an active action and shared tail. |
| `3C:BED7` | `44 C3` | `3C` | `3C:C344` | `3C:BED0` | Run the terminal sequence. |
| `3C:BED9` | `DF BE` | `3C` | `3C:BEDF` | `3C:BED0` | Check a timed status. |
| `3C:BEDB` | `EB BE` | `3C` | `3C:BEEB` | `3C:BED0` | Force action two. |
| `3C:BEDD` | `F1 BE` | `3C` | `3C:BEF1` | `3C:BED0` | Process the alternate status path. |
| `3C:BEE8` | `3F DB 02` | encoded | `02:DB3F` | `3C:BEE7` | Tail transfer to the shared status service. |
| `3C:BEF2` | `FE DD 02` | encoded | `02:DDFE` | `3C:BEF1` | Invoke the common status response. |
| `3C:BEFC` | `ED BF` | `3C` | `3C:BFED` | `3C:BEFB` | Jump to the terminal handoff. |
| `3C:BEFF` | `CB BF` | `3C` | `3C:BFCB` | `3C:BEFE` | Jump to the action dispatcher. |
| `3C:BF09` | `11 BF` | `3C` | `3C:BF11` | `3C:BF06` | Reset scratch. |
| `3C:BF0B` | `23 BF` | `3C` | `3C:BF23` | `3C:BF06` | Wait for the player. |
| `3C:BF0D` | `B0 BF` | `3C` | `3C:BFB0` | `3C:BF06` | Count down. |
| `3C:BF0F` | `BF BF` | `3C` | `3C:BFBF` | `3C:BF06` | Publish initial state. |
| `3C:BF89` | `2F 87 00` | encoded | `00:872F` | `3C:BF88` | Request the first transfer through the shared selector service. |
| `3C:BFB7` | `2F 87 00` | encoded | `00:872F` | `3C:BFB6` | Submit a second transfer at zero. |
| `3C:BFC0` | `C9 C3` | `3C` | `3C:C3C9` | `3C:BFBF` | Publish the initial eight-byte record. |
| `3C:BFDB` | `74 CB 04` | encoded | `04:CB74` | `3C:BFDA` | Test incoming weapon contact. |
| `3C:C007` | `11 C0` | `3C` | `3C:C011` | `3C:BFCD` | Initial ramp and release. |
| `3C:C009` | `5F C0` | `3C` | `3C:C05F` | `3C:BFCD` | Signed step ramp. |
| `3C:C00B` | `AE C0` | `3C` | `3C:C0AE` | `3C:BFCD` | Rate changes and rectangular motion. |
| `3C:C00D` | `6A C1` | `3C` | `3C:C16A` | `3C:BFCD` | Ground travel and hit reaction. |
| `3C:C00F` | `3A C2` | `3C` | `3C:C23A` | `3C:BFCD` | Health gate and eight-jump sequence. |
| `3C:BFF7` | `31 CB 04` | encoded | `04:CB31` | `3C:BFF6` | Resolve player contact. |
| `3C:BFFB` | `04 C4` | `3C` | `3C:C404` | `3C:BFFA` | Update feedback or restore the normal receiver. |
| `3C:BFFE` | `98 C3` | `3C` | `3C:C398` | `3C:BFFD` | Apply requested accumulator steps. |
| `3C:C001` | `C9 C3` | `3C` | `3C:C3C9` | `3C:C000` | Publish the new eight-byte work record. |
| `3C:C004` | `35 C4` | `3C` | `3C:C435` | `3C:C003` | Apply the final display gate. |
| `3C:C016` | `1C C0` | `3C` | `3C:C01C` | `3C:C013` | Reach size 48. |
| `3C:C018` | `37 C0` | `3C` | `3C:C037` | `3C:C013` | Complete the cycle. |
| `3C:C01A` | `4D C0` | `3C` | `3C:C04D` | `3C:C013` | Release delay. |
| `3C:C052` | `EF D1 04` | encoded | `04:D1EF` | `3C:C051` | Undo the lock established by the spawning actor. |
| `3C:C064` | `68 C0` | `3C` | `3C:C068` | `3C:C061` | Choose sign. |
| `3C:C066` | `89 C0` | `3C` | `3C:C089` | `3C:C061` | Step every twenty visits. |
| `3C:C0B9` | `C5 C0` | `3C` | `3C:C0C5` | `3C:C0B0` | Subtract toward one. |
| `3C:C0BB` | `F1 C0` | `3C` | `3C:C0F1` | `3C:C0B0` | Add toward eight. |
| `3C:C0BD` | `18 C1` | `3C` | `3C:C118` | `3C:C0B0` | Move left. |
| `3C:C0BF` | `2C C1` | `3C` | `3C:C12C` | `3C:C0B0` | Move up. |
| `3C:C0C1` | `40 C1` | `3C` | `3C:C140` | `3C:C0B0` | Move right. |
| `3C:C0C3` | `54 C1` | `3C` | `3C:C154` | `3C:C0B0` | Move down. |
| `3C:C175` | `7B C1` | `3C` | `3C:C17B` | `3C:C16C` | Launch ground travel. |
| `3C:C177` | `90 C1` | `3C` | `3C:C190` | `3C:C16C` | Check walls and health. |
| `3C:C179` | `FB C1` | `3C` | `3C:C1FB` | `3C:C16C` | Resolve airborne motion. |
| `3C:C191` | `F8 D6 02` | encoded | `02:D6F8` | `3C:C190` | Integrate motion. |
| `3C:C195` | `F7 C0 04` | encoded | `04:C0F7` | `3C:C194` | Sweep terrain. |
| `3C:C19F` | `21 C2` | `3C` | `3C:C221` | `3C:C19E` | Negate the horizontal word and third-axis step. |
| `3C:C1FC` | `F8 D6 02` | encoded | `02:D6F8` | `3C:C1FB` | Integrate. |
| `3C:C200` | `F7 C0 04` | encoded | `04:C0F7` | `3C:C1FF` | Sweep terrain. |
| `3C:C20E` | `21 C2` | `3C` | `3C:C221` | `3C:C20D` | Reflect a wall-only hit. |
| `3C:C23F` | `49 C2` | `3C` | `3C:C249` | `3C:C23C` | Test HP after alignment. |
| `3C:C241` | `99 C2` | `3C` | `3C:C299` | `3C:C23C` | Ramp the second step. |
| `3C:C243` | `C4 C2` | `3C` | `3C:C2C4` | `3C:C23C` | Launch an indexed jump. |
| `3C:C245` | `DB C2` | `3C` | `3C:C2DB` | `3C:C23C` | Move and count landings. |
| `3C:C247` | `0F C3` | `3C` | `3C:C30F` | `3C:C23C` | Restore the second step. |
| `3C:C2E1` | `F8 D6 02` | encoded | `02:D6F8` | `3C:C2E0` | Integrate even on the launch pass. |
| `3C:C2E5` | `F7 C0 04` | encoded | `04:C0F7` | `3C:C2E4` | Resolve terrain. |
| `3C:C2F3` | `21 C2` | `3C` | `3C:C221` | `3C:C2F2` | Reflect a wall-only hit. |
| `3C:C345` | `E7 DA 02` | encoded | `02:DAE7` | `3C:C344` | Update screen offsets and mask from camera distance. |
| `3C:C378` | `FB D6 04` | encoded | `04:D6FB` | `3C:C377` | Request the shared terminal effect. |
| `3C:C388` | `E5 D5 04` | encoded | `04:D5E5` | `3C:C387` | Request the common completion service with one. |
| `3C:C394` | `28 D9 02` | encoded | `02:D928` | `3C:C393` | Release without rearming the stage marker. |
| `3C:C43A` | `E7 DA 02` | encoded | `02:DAE7` | `3C:C439` | Run the camera-relative BG3 offset service. |
| `80:FA87` | `E3 FB` | `80` | `80:FBE3` | `80:DD24` | The placed ID $2C uses this separate bridge, establishing the parent link. |
| `80:FBE4` | `CA B9 05` | encoded | `05:B9CA` | `80:FBE3` | Enter the ID $2C controller. |
| `05:B9CF` | `D5 B9` | `05` | `05:B9D5` | `05:B9CC` | Start the encounter. |
| `05:B9D1` | `19 BA` | `05` | `05:BA19` | `05:B9CC` | Run an action. |
| `05:B9D3` | `E1 BA` | `05` | `05:BAE1` | `05:B9CC` | Release the parent. |
| `05:B9D6` | `CA D1 04` | encoded | `04:D1CA` | `05:B9D5` | Lock player control. |
| `05:B9DF` | `5C E1 02` | encoded | `02:E15C` | `05:B9DE` | Initialize the ordinary properties of ID $2C. |
| `05:BA16` | `67 B9 04` | encoded | `04:B967` | `05:BA15` | Start the first animation. |
| `05:BA1F` | `36 D6 02` | encoded | `02:D636` | `05:BA1E` | Refresh range indication. |
| `05:BA23` | `4A B9 04` | encoded | `04:B94A` | `05:BA22` | Advance animation. |
| `05:BA26` | `32 BA` | `05` | `05:BA32` | `05:BA1B` | Delay. |
| `05:BA28` | `3B BA` | `05` | `05:BA3B` | `05:BA1B` | Descend. |
| `05:BA2A` | `58 BA` | `05` | `05:BA58` | `05:BA1B` | Decelerate. |
| `05:BA2C` | `7B BA` | `05` | `05:BA7B` | `05:BA1B` | Schedule child. |
| `05:BA2E` | `B4 BA` | `05` | `05:BAB4` | `05:BA1B` | Accelerate upward. |
| `05:BA30` | `D4 BA` | `05` | `05:BAD4` | `05:BA1B` | Exit. |
| `05:BA3C` | `12 D8 02` | encoded | `02:D812` | `05:BA3B` | Integrate vertical velocity. |
| `05:BA54` | `67 B9 04` | encoded | `04:B967` | `05:BA53` | Start script one. |
| `05:BA59` | `12 D8 02` | encoded | `02:D812` | `05:BA58` | Integrate first. |
| `05:BA77` | `67 B9 04` | encoded | `04:B967` | `05:BA76` | Start script two. |
| `05:BA8D` | `67 B9 04` | encoded | `04:B967` | `05:BA8C` | Start script three. |
| `05:BAA5` | `E5 BA` | `05` | `05:BAE5` | `05:BAA4` | Tail jump to the allocator. A failed attempt does not restore this count. |
| `05:BAAA` | `67 B9 04` | encoded | `04:B967` | `05:BAA9` | Restore script two. |
| `05:BAB5` | `12 D8 02` | encoded | `02:D812` | `05:BAB4` | Integrate Y. |
| `05:BAD0` | `67 B9 04` | encoded | `04:B967` | `05:BACF` | Select script four. |
| `05:BAD5` | `12 D8 02` | encoded | `02:D812` | `05:BAD4` | Move upward. |
| `05:BAE2` | `28 D9 02` | encoded | `02:D928` | `05:BAE1` | Retire without rearming the marker. |
| `05:BAE8` | `A7 D8 02` | encoded | `02:D8A7` | `05:BAE7` | Scan the common enemy pool. |
| `80:FACD` | `92 FC` | `80` | `80:FC92` | `80:DD24` | Selector $4F uses byte offset $9E from $FA2F in the current program bank. |
| `80:FC93` | `CE BE 3C` | encoded | `3C:BECE` | `80:FC92` | Enter the controller in bank $3C. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD10

Enemy dispatch with the current 64-byte slot in D.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save previous integer X.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Save previous integer Y.
80:DD1A  16   8   SEP #$20          ; Return to byte A, retaining byte indexes from the pool scan.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear range bit seven.
80:DD20   8   8   LDA $0A           ; Load the type 3 ID.
80:DD22   8   8   ASL A             ; Double $4F to $9E.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Select the same-bank bridge from the word directory.
```

### 3C:BECE

Primary dispatch by an even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
3C:BECE   8   8   LDX $01           ; Read offset one.
3C:BED0   8   8   JMP ($BED3,X)     ; Jump through six bank-$3C words. No index scaling occurs here.
```

### 3C:BEDF

Status timer path.

```asm
; Source    M   X   Instruction       Interpretation
3C:BEDF   8   8   LDA $33
3C:BEE1   8   8   BMI $3C:BEE7      ; Negative status bypasses decrement.
3C:BEE3   8   8   DEC $30           ; Consume one count.
3C:BEE5   8   8   BNE $3C:BEFE      ; Nonzero enters the active path.
3C:BEE7   8   8   JML $02DB3F       ; Tail transfer to the shared status service.
```

### 3C:BEEB

Force the ramp action.

```asm
; Source    M   X   Instruction       Interpretation
3C:BEEB   8   8   LDA #$02
3C:BEED   8   8   STA $02           ; Store two in the secondary byte, not the primary byte.
3C:BEEF   8   8   BRA $3C:BEFE      ; Resume active processing.
```

### 3C:BEF1

Check a shared status result for death.

```asm
; Source    M   X   Instruction       Interpretation
3C:BEF1   8   8   JSL $02DDFE       ; Invoke the common status response.
3C:BEF5   8   8   LDA $01
3C:BEF7   8   8   CMP #$04
3C:BEF9   8   8   BNE $3C:BEFE      ; Resume ordinary processing unless primary is four.
3C:BEFB   8   8   JMP $BFED         ; Jump to the terminal handoff.
```

### 3C:BEFE

Resume the active chain.

```asm
; Source    M   X   Instruction       Interpretation
3C:BEFE   8   8   JMP $BFCB         ; Jump to the action dispatcher.
```

### 3C:BF04

Initialize using four phases.

```asm
; Source    M   X   Instruction       Interpretation
3C:BF04   8   8   LDX $02
3C:BF06   8   8   JMP ($BF09,X)     ; Use the secondary offset as a bank-local word displacement.
```

### 3C:BF11

Clear a global forty-byte work area.

```asm
; Source    M   X   Instruction       Interpretation
3C:BF11   8   8   REP #$20
3C:BF13  16   8   LDX #$26          ; Start at offset $26 using byte X.
3C:BF15  16   8   STZ $0880,X       ; Clear two bytes at $0880 plus X.
3C:BF18  16   8   DEX
3C:BF19  16   8   DEX
3C:BF1A  16   8   BPL $3C:BF15      ; Step down by two until X underflows.
3C:BF1C  16   8   SEP #$20
3C:BF1E   8   8   LDA #$02
3C:BF20   8   8   STA $02           ; Advance to the ground gate.
3C:BF22   8   8   RTL
```

### 3C:BF23

Wait for ground contact and replace the ordinary property defaults.

```asm
; Source    M   X   Instruction       Interpretation
3C:BF23   8   8   LDA $0A03
3C:BF26   8   8   BIT #$04
3C:BF28   8   8   BEQ $3C:BF22      ; Wait while player bit two is clear.
3C:BF2A   8   8   LDA #$E3
3C:BF2C   8   8   STA $20           ; Install descriptor low byte.
3C:BF2E   8   8   LDA #$CD
3C:BF30   8   8   STA $21           ; Complete $06:CDE3.
3C:BF32   8   8   LDA $05
3C:BF34   8   8   STA $08A2         ; Save the low integer X byte only.
3C:BF37   8   8   LDA $08
3C:BF39   8   8   SEC
3C:BF3A   8   8   SBC #$08
3C:BF3C   8   8   STA $08           ; Subtract eight from the low integer Y byte without propagating a borrow.
3C:BF3E   8   8   STA $08A3         ; Save the adjusted byte.
3C:BF41   8   8   LDA #$13
3C:BF43   8   8   STA $00C1         ; Select screen mask $13.
3C:BF46   8   8   LDA #$01
3C:BF48   8   8   STA $0E           ; Write range byte one.
3C:BF4A   8   8   STZ $11           ; Clear flags.
3C:BF4C   8   8   STZ $30           ; Reset the suppression timer.
3C:BF4E   8   8   LDA #$12
3C:BF50   8   8   STA $27           ; Start with 18 HP.
3C:BF52   8   8   STA $08A1         ; Save the HP snapshot.
3C:BF55   8   8   LSR A
3C:BF56   8   8   STA $0884         ; Store nine for the half-health test.
3C:BF59   8   8   LDA #$03
3C:BF5B   8   8   STA $26           ; Set contact damage three.
3C:BF5D   8   8   LDA #$18
3C:BF5F   8   8   STA $28           ; Install receiver $18.
3C:BF61   8   8   REP #$20
3C:BF63  16   8   LDA $CDF5
3C:BF66  16   8   STA $0302         ; Update three consecutive working words from bank six.
3C:BF69  16   8   LDA $CDF7
3C:BF6C  16   8   STA $0304
3C:BF6F  16   8   LDA $CDF9
3C:BF72  16   8   STA $0306
3C:BF75  16   8   SEP #$20
3C:BF77   8   8   LDA #$FF
3C:BF79   8   8   STA $1F60         ; Set the additional-resource byte to $FF.
3C:BF7C   8   8   LDA $08E00A
3C:BF80   8   8   STA $0882         ; Copy a source byte into two scratch positions.
3C:BF83   8   8   STA $0883
3C:BF86   8   8   LDY #$A2
3C:BF88   8   8   JSL $00872F       ; Request the first transfer through the shared selector service.
3C:BF8C   8   8   LDA #$09
3C:BF8E   8   8   STA $00CF         ; Set the mode shadow.
3C:BF91   8   8   LDA #$09
3C:BF93   8   8   STA $00CE         ; Set the associated background shadow.
3C:BF96   8   8   LDA #$13
3C:BF98   8   8   STA $00C1         ; Reinstate the screen mask.
3C:BF9B   8   8   STZ $3D           ; Reset three local accumulators.
3C:BF9D   8   8   STZ $3E
3C:BF9F   8   8   STZ $3F
3C:BFA1   8   8   STZ $12           ; Clear byte $12.
3C:BFA3   8   8   LDA #$01
3C:BFA5   8   8   STA $3C           ; Set the mode tested by the shared tail.
3C:BFA7   8   8   LDA #$3C
3C:BFA9   8   8   STA $3A           ; Initialize a sixty-count wait.
3C:BFAB   8   8   LDA #$04
3C:BFAD   8   8   STA $02           ; Advance to phase four.
3C:BFAF   8   8   RTL
```

### 3C:BFB0

Count sixty visits.

```asm
; Source    M   X   Instruction       Interpretation
3C:BFB0   8   8   DEC $3A           ; Decrement first.
3C:BFB2   8   8   BNE $3C:BFBE      ; A nonzero result returns.
3C:BFB4   8   8   LDY #$A4
3C:BFB6   8   8   JSL $00872F       ; Submit a second transfer at zero.
3C:BFBA   8   8   LDA #$06
3C:BFBC   8   8   STA $02           ; Select phase six.
3C:BFBE   8   8   RTL
```

### 3C:BFBF

Start active processing on the following dispatch.

```asm
; Source    M   X   Instruction       Interpretation
3C:BFBF   8   8   JSR $C3C9         ; Publish the initial eight-byte record.
3C:BFC2   8   8   LDA #$02
3C:BFC4   8   8   STA $01           ; Select primary two.
3C:BFC6   8   8   STZ $02           ; Reset action.
3C:BFC8   8   8   STZ $03           ; Reset its phase.
3C:BFCA   8   8   RTL
```

### 3C:BFCB

Run one action, then update health and receiver state.

```asm
; Source    M   X   Instruction       Interpretation
3C:BFCB   8   8   LDX $02
3C:BFCD   8   8   JSR ($C007,X)     ; Call one of five active actions.
3C:BFD0   8   8   LDA $30
3C:BFD2   8   8   BEQ $3C:BFD6      ; Skip decrement at zero.
3C:BFD4   8   8   DEC $30           ; Decrement the suppression byte before scanning.
3C:BFD6   8   8   LDA $27
3C:BFD8   8   8   BEQ $3C:BFED      ; Zero HP skips the weapon scan.
3C:BFDA   8   8   JSL $04CB74       ; Test incoming weapon contact.
3C:BFDE   8   8   BMI $3C:BFED      ; A negative result selects death.
3C:BFE0   8   8   BEQ $3C:BFF6      ; Zero leaves the receiver unchanged.
3C:BFE2   8   8   LDA #$01
3C:BFE4   8   8   STA $28           ; Select recovery receiver one.
3C:BFE6   8   8   LDA #$3C
3C:BFE8   8   8   STA $088F         ; Start sixty ticks of feedback.
3C:BFEB   8   8   BRA $3C:BFF6      ; Continue to the common tail.
```

### 3C:BFED

Even the lethal update runs the shared tail.

```asm
; Source    M   X   Instruction       Interpretation
3C:BFED   8   8   LDA #$04
3C:BFEF   8   8   STA $01           ; Schedule the terminal primary state.
3C:BFF1   8   8   LDA #$F0
3C:BFF3   8   8   STA $0890         ; Load 240 into the terminal timer.
3C:BFF6   8   8   JSL $04CB31       ; Resolve player contact.
3C:BFFA   8   8   JSR $C404         ; Update feedback or restore the normal receiver.
3C:BFFD   8   8   JSR $C398         ; Apply requested accumulator steps.
3C:C000   8   8   JSR $C3C9         ; Publish the new eight-byte work record.
3C:C003   8   8   JSR $C435         ; Apply the final display gate.
3C:C006   8   8   RTL
```

### 3C:C011

Opening ramp.

```asm
; Source    M   X   Instruction       Interpretation
3C:C011   8   8   LDX $03
3C:C013   8   8   JMP ($C016,X)     ; Dispatch three phases by an even offset.
```

### 3C:C01C

First 48 visits from a cleared workspace.

```asm
; Source    M   X   Instruction       Interpretation
3C:C01C   8   8   LDA $3F
3C:C01E   8   8   CLC
3C:C01F   8   8   ADC #$03
3C:C021   8   8   AND #$7F
3C:C023   8   8   STA $3F           ; Advance the third accumulator by three modulo 128.
3C:C025   8   8   LDA $0880
3C:C028   8   8   INC A
3C:C029   8   8   CMP #$30
3C:C02B   8   8   BCC $3C:C033      ; Unsigned values below 48 retain the current phase.
3C:C02D   8   8   LDA #$02
3C:C02F   8   8   STA $03           ; Select phase two.
3C:C031   8   8   LDA #$30
3C:C033   8   8   STA $0880         ; Store the size capped at 48.
3C:C036   8   8   RTS
```

### 3C:C037

Run the accumulator to the next half-turn.

```asm
; Source    M   X   Instruction       Interpretation
3C:C037   8   8   LDA $3F
3C:C039   8   8   CLC
3C:C03A   8   8   ADC #$03
3C:C03C   8   8   STA $3F           ; Add three without masking.
3C:C03E   8   8   CMP #$80
3C:C040   8   8   BCC $3C:C04C      ; Wait below 128.
3C:C042   8   8   STZ $3F           ; Clear on reaching or passing 128.
3C:C044   8   8   LDA #$04
3C:C046   8   8   STA $03           ; Select phase four.
3C:C048   8   8   LDA #$78
3C:C04A   8   8   STA $3A           ; Set a 120-visit delay.
3C:C04C   8   8   RTS
```

### 3C:C04D

Release the player after the delay.

```asm
; Source    M   X   Instruction       Interpretation
3C:C04D   8   8   DEC $3A           ; Decrement before testing.
3C:C04F   8   8   BNE $3C:C05E      ; Wait until zero.
3C:C051   8   8   JSL $04D1EF       ; Undo the lock established by the spawning actor.
3C:C055   8   8   STZ $30           ; Clear suppression.
3C:C057   8   8   LDA #$02
3C:C059   8   8   STA $02           ; Begin action two.
3C:C05B   8   8   STZ $03           ; Reset phase.
3C:C05D   8   8   RTS
```

### 3C:C05E

Waiting return.

```asm
; Source    M   X   Instruction       Interpretation
3C:C05E   8   8   RTS               ; Return to the weapon scan.
```

### 3C:C05F

Signed step ramp.

```asm
; Source    M   X   Instruction       Interpretation
3C:C05F   8   8   LDX $03
3C:C061   8   8   JMP ($C064,X)     ; Select initialization or acceleration.
```

### 3C:C068

Choose the negative increment when facing bit six is set.

```asm
; Source    M   X   Instruction       Interpretation
3C:C068   8   8   LDA $11
3C:C06A   8   8   BIT #$40
3C:C06C   8   8   BEQ $3C:C072      ; Bit clear selects plus one.
3C:C06E   8   8   LDA #$FF
3C:C070   8   8   BRA $3C:C074      ; Join with $FF.
```

### 3C:C072

Prepare three changes of the same sign.

```asm
; Source    M   X   Instruction       Interpretation
3C:C072   8   8   LDA #$01
3C:C074   8   8   STA $088D         ; Set current step.
3C:C077   8   8   STA $088E         ; Save step increment.
3C:C07A   8   8   LDA #$03
3C:C07C   8   8   STA $0891         ; Count three changes.
3C:C07F   8   8   LDA #$14
3C:C081   8   8   STA $0892         ; Initial interval twenty.
3C:C084   8   8   LDA #$02
3C:C086   8   8   STA $03           ; Advance to phase two.
3C:C088   8   8   RTS
```

### 3C:C089

Expire three twenty-count intervals.

```asm
; Source    M   X   Instruction       Interpretation
3C:C089   8   8   DEC $0892         ; Decrement first.
3C:C08C   8   8   BNE $3C:C0A8      ; Still request one accumulator update while waiting.
3C:C08E   8   8   LDA $088D
3C:C091   8   8   CLC
3C:C092   8   8   ADC $088E
3C:C095   8   8   STA $088D         ; Add the increment to the step.
3C:C098   8   8   LDA #$14
3C:C09A   8   8   STA $0892         ; Reset interval.
3C:C09D   8   8   DEC $0891         ; Consume a change.
3C:C0A0   8   8   BNE $3C:C0A8      ; Skip the switch until zero.
3C:C0A2   8   8   LDA #$06
3C:C0A4   8   8   STA $02           ; Select action six.
3C:C0A6   8   8   STZ $03           ; Reset phase.
3C:C0A8   8   8   LDA #$01
3C:C0AA   8   8   STA $088A         ; Request one third-axis step.
3C:C0AD   8   8   RTS
```

### 3C:C0AE

Rate and position sequence.

```asm
; Source    M   X   Instruction       Interpretation
3C:C0AE   8   8   LDX $03
3C:C0B0   8   8   JSR ($C0B9,X)     ; Call one of six phases.
3C:C0B3   8   8   LDA #$01
3C:C0B5   8   8   STA $088A         ; Request the third-axis update after every phase.
3C:C0B8   8   8   RTS
```

### 3C:C0C5

Reduce the step at a test-before-decrement cadence.

```asm
; Source    M   X   Instruction       Interpretation
3C:C0C5   8   8   LDA #$01
3C:C0C7   8   8   STA $088A         ; Request a third-axis update.
3C:C0CA   8   8   LDA $0892
3C:C0CD   8   8   BEQ $3C:C0D3      ; Zero starts the rate check.
3C:C0CF   8   8   DEC $0892         ; Otherwise decrement and return.
3C:C0D2   8   8   RTS
```

### 3C:C0D3

Subtract the saved increment.

```asm
; Source    M   X   Instruction       Interpretation
3C:C0D3   8   8   LDA $088D
3C:C0D6   8   8   CMP #$01
3C:C0D8   8   8   BEQ $3C:C0E7      ; A literal one changes phase.
3C:C0DA   8   8   SEC
3C:C0DB   8   8   SBC $088E
3C:C0DE   8   8   STA $088D         ; Store the wrapping difference.
3C:C0E1   8   8   LDA #$14
3C:C0E3   8   8   STA $0892         ; Wait twenty further visits.
3C:C0E6   8   8   RTS
```

### 3C:C0E7

Begin the opposite ramp.

```asm
; Source    M   X   Instruction       Interpretation
3C:C0E7   8   8   LDA #$02
3C:C0E9   8   8   STA $03           ; Select phase two.
3C:C0EB   8   8   LDA #$14
3C:C0ED   8   8   STA $0892         ; Initialize its interval.
3C:C0F0   8   8   RTS
```

### 3C:C0F1

Test the interval first.

```asm
; Source    M   X   Instruction       Interpretation
3C:C0F1   8   8   LDA #$01
3C:C0F3   8   8   STA $088A         ; Request an update.
3C:C0F6   8   8   LDA $0892
3C:C0F9   8   8   BEQ $3C:C0FF      ; Check the rate only at zero.
3C:C0FB   8   8   DEC $0892         ; Decrement while waiting.
3C:C0FE   8   8   RTS
```

### 3C:C0FF

Increase the step.

```asm
; Source    M   X   Instruction       Interpretation
3C:C0FF   8   8   LDA $088D
3C:C102   8   8   CMP #$08
3C:C104   8   8   BEQ $3C:C113      ; Exact equality to eight advances.
3C:C106   8   8   CLC
3C:C107   8   8   ADC $088E
3C:C10A   8   8   STA $088D         ; Add the saved increment.
3C:C10D   8   8   LDA #$14
3C:C10F   8   8   STA $0892         ; Reset interval.
3C:C112   8   8   RTS
```

### 3C:C113

Start rectangular motion.

```asm
; Source    M   X   Instruction       Interpretation
3C:C113   8   8   LDA #$04
3C:C115   8   8   STA $03           ; Select phase four.
3C:C117   8   8   RTS
```

### 3C:C118

Move left by three in the low X byte.

```asm
; Source    M   X   Instruction       Interpretation
3C:C118   8   8   LDA $05
3C:C11A   8   8   SEC
3C:C11B   8   8   SBC #$03
3C:C11D   8   8   STA $05           ; Do not borrow from the high byte.
3C:C11F   8   8   LDA #$2C
3C:C121   8   8   CMP $05
3C:C123   8   8   BCC $3C:C12B      ; Return if the new byte is above $2C.
3C:C125   8   8   STA $05           ; Clamp to $2C.
3C:C127   8   8   LDA #$06
3C:C129   8   8   STA $03           ; Select upward motion.
3C:C12B   8   8   RTS
```

### 3C:C12C

Move up by three in the low Y byte.

```asm
; Source    M   X   Instruction       Interpretation
3C:C12C   8   8   LDA $08
3C:C12E   8   8   SEC
3C:C12F   8   8   SBC #$03
3C:C131   8   8   STA $08           ; Write the low byte only.
3C:C133   8   8   LDA #$2C
3C:C135   8   8   CMP $08
3C:C137   8   8   BCC $3C:C13F      ; Return above $2C.
3C:C139   8   8   STA $08           ; Clamp to $2C.
3C:C13B   8   8   LDA #$08
3C:C13D   8   8   STA $03           ; Select rightward motion.
3C:C13F   8   8   RTS
```

### 3C:C140

Move right by three.

```asm
; Source    M   X   Instruction       Interpretation
3C:C140   8   8   LDA $05
3C:C142   8   8   CLC
3C:C143   8   8   ADC #$03
3C:C145   8   8   STA $05           ; Write the low X byte.
3C:C147   8   8   LDA #$D8
3C:C149   8   8   CMP $05
3C:C14B   8   8   BCS $3C:C153      ; Equality at $D8 still waits.
3C:C14D   8   8   STA $05           ; Clamp after exceeding $D8.
3C:C14F   8   8   LDA #$0A
3C:C151   8   8   STA $03           ; Select downward motion.
3C:C153   8   8   RTS
```

### 3C:C154

Move down by three.

```asm
; Source    M   X   Instruction       Interpretation
3C:C154   8   8   LDA $08
3C:C156   8   8   CLC
3C:C157   8   8   ADC #$03
3C:C159   8   8   STA $08           ; Write the low Y byte.
3C:C15B   8   8   LDA #$98
3C:C15D   8   8   CMP $08
3C:C15F   8   8   BCS $3C:C169      ; Equality at $98 still waits.
3C:C161   8   8   STA $08           ; Clamp after exceeding $98.
3C:C163   8   8   STZ $03           ; Reset phase.
3C:C165   8   8   LDA #$08
3C:C167   8   8   STA $02           ; Select action eight.
3C:C169   8   8   RTS
```

### 3C:C16A

Ground travel and reaction.

```asm
; Source    M   X   Instruction       Interpretation
3C:C16A   8   8   LDX $03
3C:C16C   8   8   JSR ($C175,X)     ; Call the current phase.
3C:C16F   8   8   LDA #$01
3C:C171   8   8   STA $088A         ; Always request the third-axis step.
3C:C174   8   8   RTS
```

### 3C:C17B

Set horizontal speed to minus four and continue immediately.

```asm
; Source    M   X   Instruction       Interpretation
3C:C17B   8   8   LDA #$FC
3C:C17D   8   8   STA $1B           ; Set negative high byte.
3C:C17F   8   8   STZ $1A           ; Clear fraction.
3C:C181   8   8   STZ $1C           ; Zero both vertical velocity bytes and vertical acceleration.
3C:C183   8   8   STZ $1D
3C:C185   8   8   STZ $1E
3C:C187   8   8   LDA #$02
3C:C189   8   8   STA $03           ; Enter phase two.
3C:C18B   8   8   LDA $27
3C:C18D   8   8   STA $08A1         ; Save HP before the first motion.
```

### 3C:C190

Test previous contact results before the new weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
3C:C190   8   8   JSL $02D6F8       ; Integrate motion.
3C:C194   8   8   JSL $04C0F7       ; Sweep terrain.
3C:C198   8   8   LDA $2B
3C:C19A   8   8   BIT #$03
3C:C19C   8   8   BEQ $3C:C1A1      ; Skip reflection without either side bit.
3C:C19E   8   8   JSR $C221         ; Negate the horizontal word and third-axis step.
3C:C1A1   8   8   LDA $27
3C:C1A3   8   8   CMP $08A1
3C:C1A6   8   8   BEQ $3C:C1B5      ; Equal raw HP bypasses the reaction.
3C:C1A8   8   8   LDA $2B
3C:C1AA   8   8   BIT #$04
3C:C1AC   8   8   BNE $3C:C1C6      ; A changed HP byte plus ground bit enters the hop.
3C:C1AE   8   8   LDA $27
3C:C1B0   8   8   AND #$7F
3C:C1B2   8   8   STA $08A1         ; Otherwise save the masked HP.
3C:C1B5   8   8   LDA $0898
3C:C1B8   8   8   CMP #$08
3C:C1BA   8   8   BNE $3C:C1C5      ; Exit only on exactly eight counted reflections.
3C:C1BC   8   8   STZ $0898         ; Clear reflection count.
3C:C1BF   8   8   STZ $03           ; Reset phase.
3C:C1C1   8   8   LDA #$04
3C:C1C3   8   8   STA $02           ; Start action four.
3C:C1C5   8   8   RTS
```

### 3C:C1C6

Calculate the byte difference from saved HP.

```asm
; Source    M   X   Instruction       Interpretation
3C:C1C6   8   8   LDA $27
3C:C1C8   8   8   AND #$7F          ; Remove current bit seven.
3C:C1CA   8   8   SEC
3C:C1CB   8   8   SBC $08A1
3C:C1CE   8   8   EOR #$FF
3C:C1D0   8   8   INC A             ; Negate the subtraction result.
3C:C1D1   8   8   CMP #$01
3C:C1D3   8   8   BEQ $3C:C1E1      ; Difference one also loads six.
3C:C1D5   8   8   CMP #$02
3C:C1D7   8   8   BEQ $3C:C1DD      ; Difference two also loads six.
3C:C1D9   8   8   LDA #$06
3C:C1DB   8   8   BRA $3C:C1E3      ; Other values join with six.
```

### 3C:C1DD

Difference two.

```asm
; Source    M   X   Instruction       Interpretation
3C:C1DD   8   8   LDA #$06
3C:C1DF   8   8   BRA $3C:C1E3      ; Join with the same launch speed.
```

### 3C:C1E1

All three routes launch at six pixels upward.

```asm
; Source    M   X   Instruction       Interpretation
3C:C1E1   8   8   LDA #$06
3C:C1E3   8   8   STA $1D           ; Write velocity high.
3C:C1E5   8   8   STZ $1C           ; Zero the fraction.
3C:C1E7   8   8   LDA #$40
3C:C1E9   8   8   STA $1E           ; Set gravity to 64 subpixels.
3C:C1EB   8   8   LDA $27
3C:C1ED   8   8   AND #$7F
3C:C1EF   8   8   STA $08A1         ; Save masked HP.
3C:C1F2   8   8   LDA #$01
3C:C1F4   8   8   STA $2F           ; Mark airborne.
3C:C1F6   8   8   LDA #$04
3C:C1F8   8   8   STA $03           ; Select phase four.
3C:C1FA   8   8   RTS
```

### 3C:C1FB

Airborne reaction.

```asm
; Source    M   X   Instruction       Interpretation
3C:C1FB   8   8   JSL $02D6F8       ; Integrate.
3C:C1FF   8   8   JSL $04C0F7       ; Sweep terrain.
3C:C203   8   8   LDA $2B
3C:C205   8   8   BIT #$03
3C:C207   8   8   BEQ $3C:C210      ; No side contact skips reflection.
3C:C209   8   8   BIT #$04
3C:C20B   8   8   BNE $3C:C210      ; Ground contact suppresses reflection too.
3C:C20D   8   8   JSR $C221         ; Reflect a wall-only hit.
3C:C210   8   8   LDA $2B
3C:C212   8   8   BIT #$04
3C:C214   8   8   BEQ $3C:C220      ; Continue airborne until floor bit two.
3C:C216   8   8   STZ $1C           ; Clear the vertical word and gravity.
3C:C218   8   8   STZ $1D
3C:C21A   8   8   STZ $1E
3C:C21C   8   8   LDA #$02
3C:C21E   8   8   STA $03           ; Return to phase two.
3C:C220   8   8   RTS
```

### 3C:C221

Reflect by twos complement.

```asm
; Source    M   X   Instruction       Interpretation
3C:C221   8   8   INC $0898         ; Increment the shared reflection byte.
3C:C224   8   8   LDA $088D
3C:C227   8   8   EOR #$FF
3C:C229   8   8   INC A
3C:C22A   8   8   STA $088D         ; Negate the third-axis step as a byte.
3C:C22D   8   8   REP #$20
3C:C22F  16   8   LDA $1A
3C:C231  16   8   EOR #$FFFF
3C:C234  16   8   INC A
3C:C235  16   8   STA $1A           ; Negate the signed horizontal velocity word.
3C:C237  16   8   SEP #$20          ; Return with byte A.
3C:C239   8   8   RTS
```

### 3C:C23A

Evaluate the health gate and optional jump sequence.

```asm
; Source    M   X   Instruction       Interpretation
3C:C23A   8   8   LDX $03
3C:C23C   8   8   JMP ($C23F,X)     ; Use five program-bank words.
```

### 3C:C249

Request another third-axis update.

```asm
; Source    M   X   Instruction       Interpretation
3C:C249   8   8   LDA #$01
3C:C24B   8   8   STA $088A         ; Set the update count to one.
3C:C24E   8   8   LDA $0892
3C:C251   8   8   BEQ $3C:C257      ; A zero interval evaluates the step.
3C:C253   8   8   DEC $0892         ; Otherwise decrement and return.
3C:C256   8   8   RTS
```

### 3C:C257

Step down toward one.

```asm
; Source    M   X   Instruction       Interpretation
3C:C257   8   8   LDA $088D
3C:C25A   8   8   CMP #$01
3C:C25C   8   8   BEQ $3C:C26B      ; Exact equality at one starts the alignment test.
3C:C25E   8   8   SEC
3C:C25F   8   8   SBC $088E
3C:C262   8   8   STA $088D         ; Subtract the step increment.
3C:C265   8   8   LDA #$14
3C:C267   8   8   STA $0892         ; Restart the interval.
3C:C26A   8   8   RTS
```

### 3C:C26B

Require a multiple of 32.

```asm
; Source    M   X   Instruction       Interpretation
3C:C26B   8   8   LDA $3F
3C:C26D   8   8   AND #$1F
3C:C26F   8   8   BEQ $3C:C272      ; Continue only if the low five bits of the third accumulator are clear.
3C:C271   8   8   RTS
```

### 3C:C272

A strict low-health comparison.

```asm
; Source    M   X   Instruction       Interpretation
3C:C272   8   8   LDA $27
3C:C274   8   8   AND #$1F          ; Mask HP to five bits.
3C:C276   8   8   CMP $0884
3C:C279   8   8   BCS $3C:C292      ; Values at least nine return to the earlier ramp, including exactly half HP.
3C:C27B   8   8   LDA #$02
3C:C27D   8   8   STA $03           ; Advance to phase two.
3C:C27F   8   8   STZ $3F           ; Clear the third accumulator.
3C:C281   8   8   STZ $088A         ; Cancel its pending update.
3C:C284   8   8   LDA #$01
3C:C286   8   8   STA $088B         ; Set the first step to one.
3C:C289   8   8   STA $088E         ; Use plus one as the saved increment.
3C:C28C   8   8   LDA #$14
3C:C28E   8   8   STA $0892         ; Initialize a twenty-count interval.
3C:C291   8   8   RTS
```

### 3C:C292

Health at least half.

```asm
; Source    M   X   Instruction       Interpretation
3C:C292   8   8   LDA #$02
3C:C294   8   8   STA $02           ; Restart action two.
3C:C296   8   8   STZ $03           ; Begin phase zero.
3C:C298   8   8   RTS
```

### 3C:C299

Raise the second step to eight.

```asm
; Source    M   X   Instruction       Interpretation
3C:C299   8   8   DEC $0892         ; Decrement before testing.
3C:C29C   8   8   BNE $3C:C2BE      ; Wait unless zero.
3C:C29E   8   8   LDA #$14
3C:C2A0   8   8   STA $0892         ; Reload twenty.
3C:C2A3   8   8   LDA $088C
3C:C2A6   8   8   CLC
3C:C2A7   8   8   ADC $088E
3C:C2AA   8   8   STA $088C         ; Add one to the current step.
3C:C2AD   8   8   CMP #$08
3C:C2AF   8   8   BNE $3C:C2BE      ; Continue until exactly eight.
3C:C2B1   8   8   LDA #$04
3C:C2B3   8   8   STA $03           ; Schedule launch.
3C:C2B5   8   8   STZ $089F         ; Clear the landing index.
3C:C2B8   8   8   LDA #$FE
3C:C2BA   8   8   STA $1B           ; Set horizontal high byte to minus two.
3C:C2BC   8   8   STZ $1A           ; Clear its fraction.
3C:C2BE   8   8   LDA #$01
3C:C2C0   8   8   STA $0889         ; Request a second-axis update.
3C:C2C3   8   8   RTS
```

### 3C:C2C4

Select the next jump and fall through to motion.

```asm
; Source    M   X   Instruction       Interpretation
3C:C2C4   8   8   LDA #$01
3C:C2C6   8   8   STA $0889         ; Request a second-axis update.
3C:C2C9   8   8   LDX $089F         ; Use the landing count as an unscaled byte index.
3C:C2CC   8   8   LDA $CDED,X       ; Read one of eight speeds at $06:CDED.
3C:C2CF   8   8   STA $1D           ; Write the high byte of upward velocity.
3C:C2D1   8   8   STZ $1C           ; Clear its fraction.
3C:C2D3   8   8   LDA #$40
3C:C2D5   8   8   STA $1E           ; Set acceleration to $40.
3C:C2D7   8   8   LDA #$06
3C:C2D9   8   8   STA $03           ; Select phase six.
```

### 3C:C2DB

Step and count floor contacts.

```asm
; Source    M   X   Instruction       Interpretation
3C:C2DB   8   8   LDA #$01
3C:C2DD   8   8   STA $0889         ; Set the update request to one again.
3C:C2E0   8   8   JSL $02D6F8       ; Integrate even on the launch pass.
3C:C2E4   8   8   JSL $04C0F7       ; Resolve terrain.
3C:C2E8   8   8   LDA $2B
3C:C2EA   8   8   BIT #$03
3C:C2EC   8   8   BEQ $3C:C2F5      ; No side hit skips reflection.
3C:C2EE   8   8   BIT #$04
3C:C2F0   8   8   BNE $3C:C2F5      ; Simultaneous ground also suppresses reflection.
3C:C2F2   8   8   JSR $C221         ; Reflect a wall-only hit.
3C:C2F5   8   8   LDA $2B
3C:C2F7   8   8   BIT #$04
3C:C2F9   8   8   BEQ $3C:C30E      ; Wait for floor bit two.
3C:C2FB   8   8   INC $089F         ; Increment the landing index.
3C:C2FE   8   8   LDA $089F
3C:C301   8   8   CMP #$08
3C:C303   8   8   BNE $3C:C30A      ; Earlier landings choose another launch.
3C:C305   8   8   LDA #$08
3C:C307   8   8   STA $03           ; The eighth selects recovery.
3C:C309   8   8   RTS
```

### 3C:C30A

Continue the jump list.

```asm
; Source    M   X   Instruction       Interpretation
3C:C30A   8   8   LDA #$04
3C:C30C   8   8   STA $03           ; Select launch on the next dispatch.
3C:C30E   8   8   RTS
```

### 3C:C30F

Reduce the second step.

```asm
; Source    M   X   Instruction       Interpretation
3C:C30F   8   8   LDA #$01
3C:C311   8   8   STA $0889         ; Continue second-axis updates.
3C:C314   8   8   LDA $0892
3C:C317   8   8   BEQ $3C:C31D      ; A zero interval permits a change.
3C:C319   8   8   DEC $0892         ; Otherwise decrement.
3C:C31C   8   8   RTS
```

### 3C:C31D

Wait at step one for alignment.

```asm
; Source    M   X   Instruction       Interpretation
3C:C31D   8   8   LDA $088C
3C:C320   8   8   CMP #$01
3C:C322   8   8   BEQ $3C:C331      ; A literal one selects the alignment test.
3C:C324   8   8   SEC
3C:C325   8   8   SBC $088E
3C:C328   8   8   STA $088C         ; Subtract the saved increment.
3C:C32B   8   8   LDA #$14
3C:C32D   8   8   STA $0892         ; Restart the interval.
3C:C330   8   8   RTS
```

### 3C:C331

Require a multiple of 64.

```asm
; Source    M   X   Instruction       Interpretation
3C:C331   8   8   LDA $3E
3C:C333   8   8   AND #$3F
3C:C335   8   8   BEQ $3C:C338      ; Continue when the low six bits are clear.
3C:C337   8   8   RTS
```

### 3C:C338

Restart the main cycle.

```asm
; Source    M   X   Instruction       Interpretation
3C:C338   8   8   LDA #$02
3C:C33A   8   8   STA $02           ; Select action two.
3C:C33C   8   8   STZ $03           ; Reset phase.
3C:C33E   8   8   STZ $3E           ; Clear the second accumulator.
3C:C340   8   8   STZ $0889         ; Cancel its pending update.
3C:C343   8   8   RTS
```

### 3C:C344

Run 240 terminal visits after the handoff.

```asm
; Source    M   X   Instruction       Interpretation
3C:C344   8   8   JSL $02DAE7       ; Update screen offsets and mask from camera distance.
3C:C348   8   8   LDA $00C1
3C:C34B   8   8   AND #$04
3C:C34D   8   8   BEQ $3C:C35B      ; Skip blinking if the third screen bit is already clear.
3C:C34F   8   8   LDA $09CB
3C:C352   8   8   AND #$02
3C:C354   8   8   BEQ $3C:C35B      ; Leave the mask intact when counter bit one is clear.
3C:C356   8   8   LDA #$13
3C:C358   8   8   STA $00C1         ; Suppress BG3 on the alternate portion of the blink.
3C:C35B   8   8   REP #$20
3C:C35D  16   8   LDA #$FFF0        ; Prepare signed negative sixteen for both offsets.
3C:C360  16   8   STA $0000         ; Write the first offset.
3C:C363  16   8   STA $0002         ; Write the second.
3C:C366  16   8   LDA #$0020
3C:C369  16   8   STA $0004         ; First extent 32.
3C:C36C  16   8   STA $0006         ; Second extent 32.
3C:C36F  16   8   LDA #$0007
3C:C372  16   8   STA $0008         ; Pass mask seven.
3C:C375  16   8   SEP #$20
3C:C377   8   8   JSL $04D6FB       ; Request the shared terminal effect.
3C:C37B   8   8   DEC $0890         ; Count down once after service.
3C:C37E   8   8   BNE $3C:C397      ; Nonzero returns.
3C:C380   8   8   LDA #$13
3C:C382   8   8   STA $00C1         ; Restore mask $13.
3C:C385   8   8   LDA #$01
3C:C387   8   8   JSL $04D5E5       ; Request the common completion service with one.
3C:C38B   8   8   LDA #$01
3C:C38D   8   8   TRB $1F5F         ; Clear bit zero previously set by the parent.
3C:C390   8   8   STZ $1F60         ; Clear the extra resource selector.
3C:C393   8   8   JML $02D928       ; Release without rearming the stage marker.
```

### 3C:C397

Terminal wait return.

```asm
; Source    M   X   Instruction       Interpretation
3C:C397   8   8   RTL               ; Retain the slot.
```

### 3C:C398

Consume up to three independent pending increments.

```asm
; Source    M   X   Instruction       Interpretation
3C:C398   8   8   LDA $0888
3C:C39B   8   8   BEQ $3C:C3A8      ; Skip axis one if no request.
3C:C39D   8   8   DEC $0888         ; Consume one request.
3C:C3A0   8   8   LDA $3D
3C:C3A2   8   8   CLC
3C:C3A3   8   8   ADC $088B
3C:C3A6   8   8   STA $3D           ; Add its step modulo 256.
3C:C3A8   8   8   LDA $0889
3C:C3AB   8   8   BEQ $3C:C3B8      ; Skip axis two if no request.
3C:C3AD   8   8   DEC $0889         ; Consume one request.
3C:C3B0   8   8   LDA $3E
3C:C3B2   8   8   CLC
3C:C3B3   8   8   ADC $088C
3C:C3B6   8   8   STA $3E           ; Add its step.
3C:C3B8   8   8   LDA $088A
3C:C3BB   8   8   BEQ $3C:C3C8      ; Skip axis three if no request.
3C:C3BD   8   8   DEC $088A         ; Consume one request.
3C:C3C0   8   8   LDA $3F
3C:C3C2   8   8   CLC
3C:C3C3   8   8   ADC $088D
3C:C3C6   8   8   STA $3F           ; Add its step.
3C:C3C8   8   8   RTS
```

### 3C:C3C9

Publish an eight-byte work record after applying increments.

```asm
; Source    M   X   Instruction       Interpretation
3C:C3C9   8   8   LDA #$08
3C:C3CB   8   8   STA $1E28         ; First byte eight.
3C:C3CE   8   8   LDA $3D
3C:C3D0   8   8   STA $1E29         ; First accumulator.
3C:C3D3   8   8   LDA $3E
3C:C3D5   8   8   STA $1E2A         ; Second accumulator.
3C:C3D8   8   8   LDA $3F
3C:C3DA   8   8   STA $1E2B         ; Third accumulator.
3C:C3DD   8   8   LDA $0880
3C:C3E0   8   8   STA $1E2C         ; Size byte.
3C:C3E3   8   8   LDA $0881
3C:C3E6   8   8   STA $1E2D         ; Adjacent workspace byte.
3C:C3E9   8   8   LDA #$10
3C:C3EB   8   8   STA $1E2E         ; Constant sixteen.
3C:C3EE   8   8   LDA $0883
3C:C3F1   8   8   STA $1E2F         ; Final source byte from scratch.
3C:C3F4   8   8   STZ $1F73         ; Clear two service bytes.
3C:C3F7   8   8   STZ $1F74         ; Clear the second byte.
3C:C3FA   8   8   LDA $1F69
3C:C3FD   8   8   CLC
3C:C3FE   8   8   ADC #$08
3C:C400   8   8   STA $1F69         ; Advance the low publication count by eight.
3C:C403   8   8   RTS
```

### 3C:C404

Alternate three working words during hit feedback.

```asm
; Source    M   X   Instruction       Interpretation
3C:C404   8   8   LDA $088F
3C:C407   8   8   BEQ $3C:C430      ; A zero at entry restores the receiver.
3C:C409   8   8   DEC $088F         ; Consume one count.
3C:C40C   8   8   LDA $088F
3C:C40F   8   8   AND #$02          ; Select bit one of the new count.
3C:C411   8   8   ASL A
3C:C412   8   8   ASL A
3C:C413   8   8   TAX               ; Two shifts yield offset zero or eight.
3C:C414   8   8   REP #$20
3C:C416  16   8   LDA $CDF5,X
3C:C419  16   8   STA $0302         ; Replace the first word.
3C:C41C  16   8   LDA $CDF7,X
3C:C41F  16   8   STA $0304         ; Replace the second.
3C:C422  16   8   LDA $CDF9,X
3C:C425  16   8   STA $0306         ; Replace the third.
3C:C428  16   8   SEP #$20
3C:C42A   8   8   LDA #$01
3C:C42C   8   8   STA $00A1         ; Request a full refresh even when this decrement reached zero.
3C:C42F   8   8   RTS
```

### 3C:C430

Restore the receiver on the following zero-entry visit.

```asm
; Source    M   X   Instruction       Interpretation
3C:C430   8   8   LDA #$18
3C:C432   8   8   STA $28           ; Set the ordinary row to $18.
3C:C434   8   8   RTS
```

### 3C:C435

Position the screen layer when enabled.

```asm
; Source    M   X   Instruction       Interpretation
3C:C435   8   8   LDA $3C
3C:C437   8   8   BEQ $3C:C43E      ; A zero local gate chooses the constant mask.
3C:C439   8   8   JSL $02DAE7       ; Run the camera-relative BG3 offset service.
3C:C43D   8   8   RTS
```

### 3C:C43E

Disable BG3.

```asm
; Source    M   X   Instruction       Interpretation
3C:C43E   8   8   LDA #$13
3C:C440   8   8   STA $00C1         ; Force mask $13.
3C:C443   8   8   RTS
```

### 02:DAE7

Gate BG3 by both biased integer position differences.

```asm
; Source    M   X   Instruction       Interpretation
02:DAE7   8   8   REP #$21
02:DAE9  16   8   LDA $1E5D
02:DAEC  16   8   ADC #$0080
02:DAEF  16   8   SEC
02:DAF0  16   8   SBC $05           ; Compute camera left plus 128 minus X.
02:DAF2  16   8   CLC
02:DAF3  16   8   ADC #$00E0
02:DAF6  16   8   CMP #$01C0
02:DAF9  16   8   BCS $02:DB37      ; Reject unsigned camera left plus 352 minus X at or above 448.
02:DAFB  16   8   LDA $1E60
02:DAFE  16   8   ADC #$0080
02:DB01  16   8   SEC
02:DB02  16   8   SBC $08           ; Repeat on Y using carry clear after the successful X comparison.
02:DB04  16   8   CLC
02:DB05  16   8   ADC #$00E0
02:DB08  16   8   CMP #$01C0
02:DB0B  16   8   BCS $02:DB37      ; Reject the vertical difference at or above 448.
02:DB0D  16   8   LDA $05
02:DB0F  16   8   SEC
02:DB10  16   8   SBC $1E5D
02:DB13  16   8   EOR #$FFFF
02:DB16  16   8   INC A
02:DB17  16   8   CLC
02:DB18  16   8   ADC #$0030
02:DB1B  16   8   STA $00BD         ; Write camera left minus actor X plus 48 to BG3 horizontal scroll.
02:DB1E  16   8   LDA $08
02:DB20  16   8   SEC
02:DB21  16   8   SBC $1E60
02:DB24  16   8   EOR #$FFFF
02:DB27  16   8   INC A
02:DB28  16   8   CLC
02:DB29  16   8   ADC #$0030
02:DB2C  16   8   STA $00BF         ; Apply the same formula to vertical scroll.
02:DB2F  16   8   SEP #$30
02:DB31   8   8   LDA #$17
02:DB33   8   8   STA $00C1         ; Enable BG3 through mask $17.
02:DB36   8   8   RTL
```

### 02:DB37

Out of range.

```asm
; Source    M   X   Instruction       Interpretation
02:DB37  16   8   SEP #$30
02:DB39   8   8   LDA #$13
02:DB3B   8   8   STA $00C1         ; Select mask $13 without writing either scroll offset.
02:DB3E   8   8   RTL
```

### 80:FBE3

Bridge for the stage 01 spawning actor.

```asm
; Source    M   X   Instruction       Interpretation
80:FBE3   8   8   JSL $05B9CA       ; Enter the ID $2C controller.
80:FBE7   8   8   RTS
```

### 05:B9CA

Select the parent status.

```asm
; Source    M   X   Instruction       Interpretation
05:B9CA   8   8   LDX $01
05:B9CC   8   8   JMP ($B9CF,X)     ; Index the three bank-five words.
```

### 05:B9D5

Lock the player and descend into the room.

```asm
; Source    M   X   Instruction       Interpretation
05:B9D5   8   8   JSL $04D1CA       ; Lock player control.
05:B9D9   8   8   LDA #$01
05:B9DB   8   8   TSB $1F5F         ; Set bit zero of $1F5F, cleared by the child on completion.
05:B9DE   8   8   JSL $02E15C       ; Initialize the ordinary properties of ID $2C.
05:B9E2   8   8   LDA #$04
05:B9E4   8   8   STA $12           ; Set byte $12.
05:B9E6   8   8   REP #$20
05:B9E8  16   8   LDA #$00A0
05:B9EB  16   8   CLC
05:B9EC  16   8   ADC $1E5D
05:B9EF  16   8   STA $05           ; Place at camera left plus 160.
05:B9F1  16   8   LDA #$FFE0
05:B9F4  16   8   CLC
05:B9F5  16   8   ADC $1E60
05:B9F8  16   8   STA $08           ; Place at camera top minus 32.
05:B9FA  16   8   LDA #$FE00
05:B9FD  16   8   STA $1C           ; Native upward-positive speed minus two pixels.
05:B9FF  16   8   SEP #$20
05:BA01   8   8   LDA #$02
05:BA03   8   8   STA $01           ; Enter primary two.
05:BA05   8   8   STZ $02           ; Reset action and phase.
05:BA07   8   8   STZ $03
05:BA09   8   8   LDA #$3C
05:BA0B   8   8   STA $34           ; Start sixty updates.
05:BA0D   8   8   LDA #$00
05:BA0F   8   8   STA $7FCD90       ; Clear a shared long-address flag.
05:BA13   8   8   LDA #$00
05:BA15   8   8   JML $04B967       ; Start the first animation.
```

### 05:BA19

Dispatch the parent action before camera and animation work.

```asm
; Source    M   X   Instruction       Interpretation
05:BA19   8   8   LDX $02
05:BA1B   8   8   JSR ($BA26,X)     ; Call an even action offset.
05:BA1E   8   8   JSL $02D636       ; Refresh range indication.
05:BA22   8   8   JML $04B94A       ; Advance animation.
```

### 05:BA32

Entry delay.

```asm
; Source    M   X   Instruction       Interpretation
05:BA32   8   8   DEC $34           ; Decrement the sixty count.
05:BA34   8   8   BNE $05:BA3A      ; Wait until zero.
05:BA36   8   8   LDA #$02
05:BA38   8   8   STA $02           ; Select descent.
05:BA3A   8   8   RTS
```

### 05:BA3B

Descend past the camera threshold.

```asm
; Source    M   X   Instruction       Interpretation
05:BA3B   8   8   JSL $02D812       ; Integrate vertical velocity.
05:BA3F   8   8   REP #$21
05:BA41  16   8   LDA #$006C
05:BA44  16   8   ADC $1E60
05:BA47  16   8   CMP $08
05:BA49  16   8   SEP #$20
05:BA4B   8   8   BPL $05:BA57      ; Nonnegative camera top plus 108 minus Y waits.
05:BA4D   8   8   LDA #$04
05:BA4F   8   8   STA $02           ; Select deceleration.
05:BA51   8   8   LDA #$01
05:BA53   8   8   JSL $04B967       ; Start script one.
05:BA57   8   8   RTS
```

### 05:BA58

Slow by 32 subpixels after moving.

```asm
; Source    M   X   Instruction       Interpretation
05:BA58   8   8   JSL $02D812       ; Integrate first.
05:BA5C   8   8   REP #$20
05:BA5E  16   8   LDA #$0020
05:BA61  16   8   CLC
05:BA62  16   8   ADC $1C
05:BA64  16   8   STA $1C           ; Add $20 to the native velocity.
05:BA66  16   8   SEP #$20
05:BA68   8   8   BNE $05:BA7A      ; Only exact zero advances.
05:BA6A   8   8   LDA #$06
05:BA6C   8   8   STA $02           ; Select the spawning action.
05:BA6E   8   8   STZ $35           ; Clear the phase flag.
05:BA70   8   8   LDA #$3C
05:BA72   8   8   STA $34           ; Set a sixty-count wait.
05:BA74   8   8   LDA #$02
05:BA76   8   8   JSL $04B967       ; Start script two.
05:BA7A   8   8   RTS
```

### 05:BA7B

Wait for zero at entry.

```asm
; Source    M   X   Instruction       Interpretation
05:BA7B   8   8   LDA $35
05:BA7D   8   8   BNE $05:BA98      ; A nonzero phase enters the delivery timer.
05:BA7F   8   8   LDA $34
05:BA81   8   8   BEQ $05:BA86      ; Zero tests animation.
05:BA83   8   8   DEC $34           ; Otherwise decrement and return.
05:BA85   8   8   RTS
```

### 05:BA86

Arm the delivery timer.

```asm
; Source    M   X   Instruction       Interpretation
05:BA86   8   8   LDA $0F
05:BA88   8   8   BPL $05:BAB3      ; Wait for a negative animation flag.
05:BA8A   8   8   LDA #$03
05:BA8C   8   8   JSL $04B967       ; Start script three.
05:BA90   8   8   INC $35           ; Advance the phase.
05:BA92   8   8   LDA #$78
05:BA94   8   8   STA $34           ; Set 120.
05:BA96   8   8   BRA $05:BAB3      ; Return.
```

### 05:BA98

A single timed attempt.

```asm
; Source    M   X   Instruction       Interpretation
05:BA98   8   8   LDA $34
05:BA9A   8   8   BEQ $05:BAA7      ; Zero at entry leaves the spawning action.
05:BA9C   8   8   DEC $34           ; Decrement before comparison.
05:BA9E   8   8   LDA $34
05:BAA0   8   8   CMP #$5A
05:BAA2   8   8   BNE $05:BAB3      ; Only the transition to 90 requests the child.
05:BAA4   8   8   JMP $BAE5         ; Tail jump to the allocator. A failed attempt does not restore this count.
```

### 05:BAA7

Choose the exit after the countdown.

```asm
; Source    M   X   Instruction       Interpretation
05:BAA7   8   8   LDA #$02
05:BAA9   8   8   JSL $04B967       ; Restore script two.
05:BAAD   8   8   INC $35           ; Increment phase flag.
05:BAAF   8   8   LDA #$08
05:BAB1   8   8   STA $02           ; Select upward acceleration.
05:BAB3   8   8   RTS
```

### 05:BAB4

Leave the child in the room.

```asm
; Source    M   X   Instruction       Interpretation
05:BAB4   8   8   JSL $02D812       ; Integrate Y.
05:BAB8   8   8   REP #$20
05:BABA  16   8   LDA #$0020
05:BABD  16   8   CLC
05:BABE  16   8   ADC $1C
05:BAC0  16   8   STA $1C           ; Increase the upward word by 32.
05:BAC2  16   8   CMP #$0200
05:BAC5  16   8   SEP #$20
05:BAC7   8   8   BNE $05:BAD3      ; Wait for exactly two pixels per update.
05:BAC9   8   8   LDA #$0A
05:BACB   8   8   STA $02           ; Switch to the exit action.
05:BACD   8   8   LDA #$04
05:BACF   8   8   JSL $04B967       ; Select script four.
05:BAD3   8   8   RTS
```

### 05:BAD4

Exit the camera.

```asm
; Source    M   X   Instruction       Interpretation
05:BAD4   8   8   JSL $02D812       ; Move upward.
05:BAD8   8   8   LDA $0E
05:BADA   8   8   BNE $05:BAE0      ; Wait for the earlier camera flag to clear.
05:BADC   8   8   LDA #$04
05:BADE   8   8   STA $01           ; Schedule parent release.
05:BAE0   8   8   RTS
```

### 05:BAE1

Release the parent.

```asm
; Source    M   X   Instruction       Interpretation
05:BAE1   8   8   JML $02D928       ; Retire without rearming the marker.
```

### 05:BAE5

Spawn ID $4F into a free enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
05:BAE5   8   8   REP #$10
05:BAE7   8  16   JSL $02D8A7       ; Scan the common enemy pool.
05:BAEB   8  16   BNE $05:BB05      ; Failure skips all child writes.
05:BAED   8  16   INC $0000,X       ; Mark the record active.
05:BAF0   8  16   LDA #$4F
05:BAF2   8  16   STA $000A,X       ; Write ID $4F.
05:BAF5   8  16   REP #$20
05:BAF7  16  16   LDA $05
05:BAF9  16  16   STA $0005,X       ; Copy only the integer X word.
05:BAFC  16  16   LDA $08
05:BAFE  16  16   CLC
05:BAFF  16  16   ADC #$0020
05:BB02  16  16   STA $0008,X       ; Write integer Y plus 32. This path stores neither fractions nor an owner pointer.
```

### 05:BB05

Normalize both exits.

```asm
; Source    M   X   Instruction       Interpretation
05:BB05  16  16   SEP #$30          ; Success arrives with word A and failure with byte A. Both restore byte widths.
05:BB07   8   8   RTS
```

### 02:D8A7

Find the first empty enemy record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A7   8  16   REP #$30
02:D8A9  16  16   LDX #$0D18        ; Start at $0D18.
02:D8AC  16  16   LDA $0000,X
02:D8AF  16  16   BEQ $02:D8C1      ; Test the combined status and primary word for zero.
02:D8B1  16  16   TXA
02:D8B2  16  16   CLC
02:D8B3  16  16   ADC #$0040        ; Step by 64 bytes.
02:D8B6  16  16   TAX
02:D8B7  16  16   CPX #$10D8
02:D8BA  16  16   BCC $02:D8AC      ; Stop before $10D8, after fifteen slots.
02:D8BC  16  16   SEP #$20
02:D8BE   8  16   LDA #$01          ; Return nonzero on failure.
02:D8C0   8  16   RTL
```

### 02:D8C1

Return a free address in word X.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set Z while restoring byte A.
02:D8C3   8  16   RTL
```

### 80:FC92

Long-call bridge in bank $80, mirrored in bank zero.

```asm
; Source    M   X   Instruction       Interpretation
80:FC92   8   8   JSL $3CBECE       ; Enter the controller in bank $3C.
80:FC96   8   8   RTS               ; Return to the calling pool scan.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `EnemyExtractor/Data/catalog.json`
- `docs/bosses/X3.md`
- `docs/bosses/review/x3-room-doors/Rooms.md`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `tools/parity/native_cx4_inputs.py`
- `tools/parity/test_native_cx4_inputs.py`
- `docs/parity/native-cx4-inputs/README.md`

## Open questions

- The supplied catalog identifies the parent. It does not independently identify ID $4F as Shurikein. No explicit registration for these selectors was located in the reviewed X3 module and roster.
- An exhausted enemy pool skips the only timed request in this parent phase. No retry or fallback player unlock appears in this sequence. Other systems and actual slot availability were not tested.
- The CX4 input probes join $3C:BF7C and $3C:C3C9 to $04:DA7E with DBR $06. Header eight selects $08:F170. The live count seeded from $08:E00A is 48 in this controlled case. Special status transitions, live scheduling, collision timing and device output remain unverified.
