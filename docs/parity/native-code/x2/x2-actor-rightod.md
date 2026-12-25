# X2 — Rightod attachment and lightning selection

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The 13 stage streams contain no direct type 3 ID $27. In stage 02, $29:DCE7 and $29:DCF5 instead place type 1 ID $21 and type 3 ID $2B together at (3136,336). The capsule can allocate a Rightod dynamically. ID $21 writes $80 to player gravity $09F6 while the attachment flag is nonzero below X=$1780. ID $2B chooses a Rightod by horizontal proximity, marks it and waits. From fresh counters, the marker clears on the sixtieth eligible call to $02:C5FF. The later hit scan considers the first eligible overlapping type 3 slot and can force a different Rightod into state six. The target pointer is not consulted by that hit test.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Capsule D | +$0B | 1 | Weather three keeps subtype zero on creation. Impact adds $27 to the subtype byte. | `02:BD15`, `02:BD18`, `02:BD1F`, `02:C0F1`, `02:C0F6` |
| Type 3 pool | $0D18 + n * $40 | 64 | Fifteen slots through base $1098. +$00 marks occupancy, +$0A identifies the actor. The capsule copies only integer X and Y into the new slot at +$05 and +$08. | `00:D1C3`, `00:D1D8`, `00:D1DB`, `02:C0EE`, `02:C0F6`, `02:C0FD`, `02:C102` |
| Rightod D | +$01 | 1 | Even primary byte offset. Zero initializes, two runs, four releases the slot, six enters the effect and requests four. | `02:C161`, `02:C163`, `02:CA81`, `02:C1B1`, `02:C1ED` |
| Rightod D | +$02 | 1 | Family-local phase. In attachment family two, offsets zero, two and four select pose following, launch and recovery. | `02:C284`, `02:C386`, `02:C452`, `02:C4A3`, `02:C5D5` |
| Rightod D | +$03 | 1 | Local step within a phase. The launch path starts at zero and changes to two for the acceleration delay. | `02:C391`, `02:C413`, `02:C454`, `02:C47B`, `02:C4E9` |
| Rightod D | +$05 | 2 | Integer X. The attached value follows player X plus a signed pose displacement mirrored by facing. The lightning scan uses this same coordinate. | `02:C3D5`, `02:C62D`, `02:CA37` |
| Rightod D | +$08 | 2 | Integer Y follows player Y plus a signed pose offset. | `02:C3E9` |
| Rightod D | +$11 | 1 | Bit 6 mirrors player facing while attached and selects the release vector. The active loop first merges +$33. The marker worker can clear bits 1 through 3 after contact. | `02:C1C3`, `02:C3A6`, `02:C3C9`, `02:C4AE`, `02:C628` |
| Rightod D | +$1A | 4 | Signed horizontal and vertical 8.8 velocity words. Release uses (+361,+361) or (-361,+361) subpixels with native positive Y upward. | `02:C4B9`, `02:C4BE`, `02:C4C5`, `02:C4CA` |
| Rightod D | +$1E | 2 | Acceleration bytes cleared at release. Low byte becomes $40 before integration on the sixteenth subsequent throw update. | `02:C4CE`, `02:C4D0`, `02:C4F2`, `02:C480` |
| Rightod D | +$20 | 2 | Descriptor address in the current data bank. Initialization writes $CA2E. | `02:C19D` |
| Rightod D | +$26 | 3 | Contact damage, health and resistance selector bytes initialized to zero, one and two. | `02:C17C`, `02:C17E`, `02:C182` |
| Rightod D | +$33 | 1 | Saved status mask restored via TSB before local family work. | `02:C178`, `02:C1C1`, `02:C1C3` |
| Rightod D | +$34 | 1 | Family offset, zero ordinary, two attachment and release, four departure. | `02:C1B4`, `02:C1C5`, `02:C1C7`, `02:C255`, `02:C282` |
| Rightod D | +$36 | 1 | Charge flag used when choosing latch, weather and launch steps. | `02:C407`, `02:C43A`, `02:C443`, `02:C44C`, `02:C4DD` |
| Rightod D | +$37 | 1 | 128-update struggle window. Expiry resets both counters and skips the input check. | `02:C27E`, `02:C5B9`, `02:C5BF` |
| Rightod D | +$38 | 1 | One increment per admitted direction update, releasing exactly at twenty. | `02:C27A`, `02:C5C1`, `02:C5CB`, `02:C5CF` |
| Rightod D | +$39 | 1 | Local ownership flag. Main cleanup clears the global latch only for owners. | `02:C18A`, `02:C403`, `02:C4D2`, `02:C58A`, `02:C58E` |
| Rightod D | +$3A | 1 | Launch delay set to sixteen, decremented only after the initial movement. | `02:C4D9`, `02:C4EC` |
| Rightod D | +$3B | 1 | Lightning request set by the stage controller. Rightod clears it after the third twenty-call block. | `02:C18C`, `02:CA66`, `02:C977`, `02:C5FF`, `02:C624` |
| Rightod D | +$3C | 1 | Outer countdown. Its expiry supersedes the shorter divider. | `02:C190`, `02:C603`, `02:C612` |
| Rightod D | +$3D | 1 | Inner reload starts at five, drops to three, then one and resets to five when the next subtraction goes negative. | `02:C194`, `02:C614`, `02:C618`, `02:C620` |
| Rightod D | +$3E | 1 | Inner countdown. With fresh counters this helper skips its mask on calls 6, 12, 18, 24, 28, 32, 36 and even calls 42 through 58. | `02:C196`, `02:C607`, `02:C60D`, `02:C61A`, `02:C622` |
| Lightning controller D | +$02 | 1 | Phase zero waits. Four targets a Rightod. Two is the fallback. Six follows the end marker. | `02:C8A1`, `02:C8EF`, `02:C962`, `02:C9E1` |
| Lightning controller D | +$03 | 1 | Target steps zero, two, four and six select mark, wait, movement and end marker. | `02:C933`, `02:C95B`, `02:C9B8`, `02:C9D4` |
| Lightning controller D | +$33 | 1 | 120-update admission timer evaluated only when this controller is processed. | `02:C8BC`, `02:C8CA` |
| Lightning controller D | +$34 | 1 | Suppresses further live receiver scans after a successful Rightod hit. | `02:C8C1`, `02:C940`, `02:CA89` |
| Lightning controller D | +$36 | 1 | Enables live contacts only once the downward pass begins. | `02:C8C3`, `02:C938`, `02:C99B` |
| Lightning controller D | +$37 | 1 | Per-call skip for player X in [$1500,$1780). | `02:C866`, `02:C86B`, `02:CAEC` |
| Lightning controller D | +$38 | 2 | Best absolute X distance as an unsigned word, initialized to $7FFF. | `02:CA22`, `02:CA44`, `02:CA48`, `02:CA5B` |
| Lightning controller D | +$3A | 2 | Saved Rightod base for the wait. Contact uses a fresh result at absolute $0000 instead. | `02:CA4A`, `02:C969`, `02:CA7C` |
| WRAM | $0000 | 2 | Shared contact helper temporarily stores the caller base and then the first overlapping slot address. | `08:D7ED`, `08:D80A`, `02:CA7C` |
| WRAM | $09DD | 2 | Player integer X used for controller admission and distance ranking. | `02:C64C`, `02:CAD6`, `02:CA3B` |
| WRAM | $09EC | 2 | Player +$14 points into bank $2F. Byte +2 of its current record indexes the pose pair. | `02:C3A8`, `02:C3AF`, `02:C3B0`, `02:C3B9` |
| DB=$06 | $CA38 + selector * 2 | 2 | Signed X and Y bytes. Selectors 0 through 2 yield (4,-25). Selector 3 yields (8,-26), distinct from Rightod.cs's fixed offset. | `02:C3BB`, `02:C3D7` |
| WRAM | $09F6 | 1 | Player +$1E gravity. The type 1 observer writes $80 when attached and does not restore a value when the flag clears. | `02:C659`, `02:C65D` |
| WRAM | $0A13 | 1 | The struggle test reads only the low four bits. | `02:C5C4`, `02:C5C7` |
| WRAM | $1F53 | 1 | Applied weather. Value three admits the targeted pass when the secondary byte is zero. | `02:BD18`, `02:C42F`, `02:C8D0`, `02:C8D3` |
| WRAM | $1F55 | 1 | Additional weather-controller gate. Nonzero blocks selection on the expiry update. | `02:C8D7`, `02:C8DA` |
| WRAM | $1F5D | 1 | Shared hatchling count. Reserve before allocation and undo on failure. Rightod cleanup decrements it. | `02:C0DD`, `02:C0E5`, `02:C10E`, `02:C593` |
| WRAM | $1F60 | 1 | Attachment latch. Incremented on latch setup and fully cleared by the observer's initialization, release or owner cleanup. | `02:C261`, `02:C3FE`, `02:C4D4`, `02:C590`, `02:C644`, `02:C656` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:F695` | `7C F7` | `00` | `00:F77C` | `00:D01C` | Type 1 ID $21 doubled and added to $F653. |
| `00:F77D` | `40 C6 02` | encoded | `02:C640` | `00:F77C` | Attachment observer. |
| `00:FBDC` | `1D FD` | `00` | `00:FD1D` | `00:D225` | Type 3 ID $27 doubled and added to $FB8E. |
| `00:FBE4` | `31 FD` | `00` | `00:FD31` | `00:D225` | Type 3 ID $2B selects the lightning controller. |
| `00:FD1E` | `61 C1 02` | encoded | `02:C161` | `00:FD1D` | Rightod handler. |
| `00:FD32` | `66 C8 02` | encoded | `02:C866` | `00:FD31` | Controller that marks Rightod. |
| `02:C0E9` | `E5 DA 00` | encoded | `00:DAE5` | `02:C0E8` | First-free type 3 allocation. |
| `02:C166` | `6E C1` | `02` | `02:C16E` | `02:C163` | Initialize Rightod. |
| `02:C168` | `BB C1` | `02` | `02:C1BB` | `02:C163` | Run the active controller. |
| `02:C16A` | `8A C5` | `02` | `02:C58A` | `02:C163` | Release ownership and population. |
| `02:C16C` | `AB C1` | `02` | `02:C1AB` | `02:C163` | Forced effect path from the lightning receiver. |
| `02:C1DB` | `FF C5` | `02` | `02:C5FF` | `02:C1DA` | Consume the external marker request. |
| `02:C1F0` | `F6 C1` | `02` | `02:C1F6` | `02:C1C7` | Free-moving branch. |
| `02:C1F2` | `86 C3` | `02` | `02:C386` | `02:C1C7` | Attachment family. |
| `02:C1F4` | `6F C5` | `02` | `02:C56F` | `02:C1C7` | Departure family. |
| `02:C1FD` | `4A C2` | `02` | `02:C24A` | `02:C1F8` | Hunt when phase offset is two. |
| `02:C273` | `65 D8 08` | encoded | `08:D865` | `02:C272` | Player contact at X=$09D8. |
| `02:C38B` | `91 C3` | `02` | `02:C391` | `02:C388` | Pose following. |
| `02:C38D` | `7B C4` | `02` | `02:C47B` | `02:C388` | Throw. |
| `02:C38F` | `01 C5` | `02` | `02:C501` | `02:C388` | Recovery. |
| `02:C3EE` | `B9 C5` | `02` | `02:C5B9` | `02:C3ED` | Tail jump to struggle processing. |
| `02:C3F0` | `FE C3` | `02` | `02:C3FE` | `02:C393` | Claim attachment. |
| `02:C3F2` | `16 C4` | `02` | `02:C416` | `02:C393` | Advance the latch. |
| `02:C3F4` | `23 C4` | `02` | `02:C423` | `02:C393` | Check current conditions. |
| `02:C3F6` | `57 C4` | `02` | `02:C457` | `02:C393` | Begin charge. |
| `02:C3F8` | `5C C4` | `02` | `02:C45C` | `02:C393` | Advance charge. |
| `02:C3FA` | `69 C4` | `02` | `02:C469` | `02:C393` | Begin discharge. |
| `02:C3FC` | `6E C4` | `02` | `02:C46E` | `02:C393` | Advance discharge. |
| `02:C4A8` | `AE C4` | `02` | `02:C4AE` | `02:C47D` | Launch. |
| `02:C4AA` | `EC C4` | `02` | `02:C4EC` | `02:C47D` | Delay before acceleration. |
| `02:C4AC` | `F8 C4` | `02` | `02:C4F8` | `02:C47D` | Sustained movement. |
| `02:C869` | `D4 CA` | `02` | `02:CAD4` | `02:C868` | Check whether the controller should run. |
| `02:C875` | `7F C8` | `02` | `02:C87F` | `02:C871` | Initialize ID $2B. |
| `02:C877` | `A1 C8` | `02` | `02:C8A1` | `02:C871` | Run the targeted controller. |
| `02:C879` | `7B C8` | `02` | `02:C87B` | `02:C871` | Remove the controller. |
| `02:C8A7` | `AF C8` | `02` | `02:C8AF` | `02:C8A3` | Wait for the weather gates. |
| `02:C8A9` | `F4 C8` | `02` | `02:C8F4` | `02:C8A3` | Fallback after losing the target. |
| `02:C8AB` | `33 C9` | `02` | `02:C933` | `02:C8A3` | Targeted pass. |
| `02:C8AD` | `E6 C9` | `02` | `02:C9E6` | `02:C8A3` | Post-impact phase. |
| `02:C8B4` | `BA C8` | `02` | `02:C8BA` | `02:C8B1` | Seed the timer. |
| `02:C8B6` | `CA C8` | `02` | `02:C8CA` | `02:C8B1` | Check the weather at expiry. |
| `02:C8B8` | `E1 C8` | `02` | `02:C8E1` | `02:C8B1` | Select phase four. |
| `02:C945` | `70 CA` | `02` | `02:CA70` | `02:C944` | Check the actual overlapping actor. |
| `02:C94C` | `54 C9` | `02` | `02:C954` | `02:C935` | Mark the nearest X. |
| `02:C94E` | `67 C9` | `02` | `02:C967` | `02:C935` | Wait for its marker to clear. |
| `02:C950` | `BB C9` | `02` | `02:C9BB` | `02:C935` | Move downward. |
| `02:C952` | `D7 C9` | `02` | `02:C9D7` | `02:C935` | Wait for the end marker. |
| `02:C955` | `1D CA` | `02` | `02:CA1D` | `02:C954` | Select the nearest Rightod by X. |
| `02:CA71` | `D5 D7 08` | encoded | `08:D7D5` | `02:CA70` | Independent first-overlap scan. |
| `08:D802` | `65 D8 08` | encoded | `08:D865` | `08:D801` | Test each eligible type 3 candidate. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D008

Ordinary type 1 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:D008   8   8   REP #$20
00:D00A  16   8   LDA #$1818        ; Begin at $1818.
00:D00D  16   8   TCD               ; D selects this slot.
00:D00E  16   8   SEP #$30
00:D010   8   8   LDA $00
00:D012   8   8   BEQ $00:D01F      ; Skip inactive entries.
00:D014   8   8   LDA #$80
00:D016   8   8   TRB $0E           ; Clear the high status bit.
00:D018   8   8   LDA $0A
00:D01A   8   8   ASL A             ; Double the type 1 ID.
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; ID $21 uses the program-bank word at $00:F695.
00:D01F   8   8   REP #$21
00:D021  16   8   TDC
00:D022  16   8   ADC #$0020        ; Step $20 bytes.
00:D025  16   8   CMP #$1D18
00:D028  16   8   BCC $00:D00D      ; Repeat while below $1D18.
00:D02A  16   8   SEP #$30
00:D02C   8   8   RTS
```

### 00:D1C1

Ordinary type 3 pass over fifteen slots.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18        ; First base is $0D18.
00:D1C6  16   8   TCD               ; Install each slot as D.
00:D1C7  16   8   SEP #$30
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0      ; Skip a zero active byte.
00:D1CD   8   8   JSR $D211         ; Snapshot coordinates and dispatch the slot.
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE      ; Nonzero $1F27 diverts to the alternate scheduler path.
00:D1D5   8   8   REP #$21
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040        ; Step $40 bytes.
00:D1DB  16   8   CMP #$10D8
00:D1DE  16   8   BCC $00:D1C6      ; Repeat below $10D8.
00:D1E0  16   8   SEP #$30
00:D1E2   8   8   RTS
```

### 00:D211

Snapshot coordinates and select type 3 by ID.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Save X at +$22.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Save Y at +$24.
00:D21B  16   8   SEP #$20
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear status bit 7.
00:D221   8   8   LDA $0A
00:D223   8   8   ASL A             ; Double the ID as a byte.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Local table $FB8E uses two bytes per ID.
```

### 00:F77C

Type 1 ID $21 entry.

```asm
; Source    M   X   Instruction       Interpretation
00:F77C   8   8   JSL $02C640       ; Call the attachment observer in bank $02.
00:F780   8   8   RTS
```

### 00:FD1D

Type 3 ID $27 entry.

```asm
; Source    M   X   Instruction       Interpretation
00:FD1D   8   8   JSL $02C161       ; Enter Rightod through the bank $00 veneer.
00:FD21   8   8   RTS
```

### 00:FD31

Type 3 ID $2B entry.

```asm
; Source    M   X   Instruction       Interpretation
00:FD31   8   8   JSL $02C866       ; Enter the weather controller which marks Rightod slots.
00:FD35   8   8   RTS
```

### 02:BD10

The carrier chooses a capsule subtype from current weather.

```asm
; Source    M   X   Instruction       Interpretation
02:BD10   8  16   LDA #$24
02:BD12   8  16   STA $000A,X       ; Create ID $24 in the allocated slot.
02:BD15   8  16   STZ $000B,X       ; Default its subtype to zero.
02:BD18   8  16   LDA $1F53
02:BD1B   8  16   CMP #$03
02:BD1D   8  16   BEQ $02:BD22      ; Weather three retains zero.
02:BD1F   8  16   INC $000B,X       ; Other settings increment the subtype.
```

### 02:C0DD

Capsule impact conditionally reserves a hatchling.

```asm
; Source    M   X   Instruction       Interpretation
02:C0DD   8   8   LDA $1F5D
02:C0E0   8   8   CMP #$04
02:C0E2   8   8   BEQ $02:C111      ; Reject exactly four. The C# count < 4 rule also rejects larger counts.
02:C0E4   8   8   INC A
02:C0E5   8   8   STA $1F5D         ; Reserve a population unit before allocation.
02:C0E8   8   8   JSL $00DAE5       ; The type 3 allocator returns M8/X16 and success in Z.
```

### 02:C0EC

Initialize the new type 3 slot on successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:C0EC   8  16   BNE $02:C10C      ; Nonzero result undoes the reservation.
02:C0EE   8  16   INC $0000,X       ; Activate the selected slot.
02:C0F1   8  16   LDA $0B
02:C0F3   8  16   CLC
02:C0F4   8  16   ADC #$27          ; Add $27 to the capsule subtype. Zero makes Rightod.
02:C0F6   8  16   STA $000A,X       ; Set the child ID.
02:C0F9   8  16   REP #$20
02:C0FB  16  16   LDA $05
02:C0FD  16  16   STA $0005,X       ; Copy integer X only.
02:C100  16  16   LDA $08
02:C102  16  16   STA $0008,X       ; Copy integer Y only. No owner pointer is installed here.
02:C105  16  16   SEP #$30
02:C107   8   8   LDA #$04
02:C109   8   8   STA $01           ; Retire the capsule on the next main dispatch.
02:C10B   8   8   RTS
```

### 02:C10C

Reconcile failed allocation or a full population.

```asm
; Source    M   X   Instruction       Interpretation
02:C10C   8  16   SEP #$10
02:C10E   8   8   DEC $1F5D         ; Undo the pending count only on allocation failure.
02:C111   8   8   JSL $08E0F0       ; Both failures request the same effect.
02:C115   8   8   BRA $02:C107      ; Join the retirement path.
```

### 02:C161

Rightod main dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:C161   8   8   LDX $01           ; Use +$01 as an even byte offset.
02:C163   8   8   JMP ($C166,X)     ; Four local pointer words precede initialization.
```

### 02:C16E

Seed the local ownership and lightning clocks.

```asm
; Source    M   X   Instruction       Interpretation
02:C16E   8   8   JSL $00DA22       ; Initialize standard actor fields.
02:C172   8   8   LDA $11
02:C174   8   8   INC A
02:C175   8   8   INC A
02:C176   8   8   STA $11           ; Apply the incremented status.
02:C178   8   8   STA $33           ; Retain the bits later merged into +$11.
02:C17A   8   8   LDA #$01
02:C17C   8   8   STA $27           ; Set one HP.
02:C17E   8   8   STZ $26           ; Clear contact damage.
02:C180   8   8   LDA #$02
02:C182   8   8   STA $28           ; Select resistance row two.
02:C184   8   8   LDA #$04
02:C186   8   8   STA $12           ; Store four at +$12.
02:C188   8   8   STZ $2F           ; Clear +$2F before the terrain probe.
02:C18A   8   8   STZ $39           ; No local attachment ownership.
02:C18C   8   8   STZ $3B           ; Clear the lightning request.
02:C18E   8   8   LDA #$14
02:C190   8   8   STA $3C           ; Start the 20-call phase counter.
02:C192   8   8   LDA #$05
02:C194   8   8   STA $3D           ; Set the inner reload to five.
02:C196   8   8   STA $3E           ; Seed its countdown with the same value.
02:C198   8   8   REP #$20
02:C19A  16   8   LDA #$CA2E
02:C19D  16   8   STA $20           ; Install the closed box at DB:$CA2E.
02:C19F  16   8   SEP #$20
02:C1A1   8   8   JSL $08CD5E       ; Probe terrain.
02:C1A5   8   8   LDA $2E
02:C1A7   8   8   CMP #$3F
02:C1A9   8   8   BNE $02:C1B4      ; Continue on terrain codes other than $3F.
02:C1AB   8   8   JSL $08E0F0       ; The same effect entry is reached from forced main state six.
02:C1AF   8   8   LDA #$04
02:C1B1   8   8   STA $01           ; Schedule cleanup in main state four.
02:C1B3   8   8   RTL
```

### 02:C1B4

Initialize the ordinary behavior tree.

```asm
; Source    M   X   Instruction       Interpretation
02:C1B4   8   8   STZ $34           ; Select the free-moving family.
02:C1B6   8   8   STZ $02           ; Select its initial phase.
02:C1B8   8   8   STZ $03           ; Clear the local step.
02:C1BA   8   8   RTL
```

### 02:C1BB

Active controller before the eventual marker service.

```asm
; Source    M   X   Instruction       Interpretation
02:C1BB   8   8   JSL $00D813       ; Read the camera-distance predicate.
02:C1BF   8   8   BCS $02:C1EB      ; An outside slot goes directly to the cleanup request.
02:C1C1   8   8   LDA $33
02:C1C3   8   8   TSB $11           ; Merge +$33 into +$11 before the later per-call mask.
02:C1C5   8   8   LDX $34
02:C1C7   8   8   JSR ($C1F0,X)     ; Dispatch by family +$34.
02:C1CA   8   8   JSL $08D752       ; Run the shared player-contact pass.
02:C1CE   8   8   JSL $08D79A       ; Check the next contact result.
02:C1D2   8   8   BEQ $02:C1DA      ; A zero result still runs the marker service.
02:C1D4   8   8   BMI $02:C1E1      ; A negative result bypasses that service.
02:C1D6   8   8   LDA #$0E
02:C1D8   8   8   TRB $11           ; A positive result already removes mask $0E from +$11.
02:C1DA   8   8   JSR $C5FF         ; Process any lightning marker after controller and contact work.
02:C1DD   8   8   JML $00D859       ; Tail-call the presentation distance check.
```

### 02:C1E1

Negative contact or culling requests teardown.

```asm
; Source    M   X   Instruction       Interpretation
02:C1E1   8   8   JSL $08E0F0       ; Request the effect for a negative contact.
02:C1E5   8   8   LDA #$03
02:C1E7   8   8   JSL $08DFF5       ; Pass three to the secondary effect helper.
02:C1EB   8   8   LDA #$04          ; Distance culling joins here without those calls.
02:C1ED   8   8   STA $01           ; Main state four performs ownership release.
02:C1EF   8   8   RTL
```

### 02:C1F6

Free-moving branch.

```asm
; Source    M   X   Instruction       Interpretation
02:C1F6   8   8   LDX $02
02:C1F8   8   8   JMP ($C1FB,X)     ; The $02 offset in +$02 selects the hunting gate.
```

### 02:C24A

Apply corridor checks between form changes.

```asm
; Source    M   X   Instruction       Interpretation
02:C24A   8   8   LDA $03
02:C24C   8   8   BNE $02:C25C      ; An ongoing form change bypasses this corridor test.
02:C24E   8   8   JSR $C62B         ; Test Rightod X.
02:C251   8   8   BCC $02:C25C      ; Carry clear admits the contact path.
02:C253   8   8   LDA #$04
02:C255   8   8   STA $34           ; Select the departure family outside the interval.
02:C257   8   8   STZ $02           ; Reset its phase.
02:C259   8   8   STZ $03           ; Reset its step.
02:C25B   8   8   RTS
```

### 02:C25C

Test contact before movement and reserve the next controller state.

```asm
; Source    M   X   Instruction       Interpretation
02:C25C   8   8   LDX $03
02:C25E   8   8   JSR ($C2B1,X)     ; Advance the current form step before checking attachment.
02:C261   8   8   LDA $1F60
02:C264   8   8   BNE $02:C289      ; A shared nonzero flag suppresses attachment.
02:C266   8   8   LDA $09FF
02:C269   8   8   AND #$7F
02:C26B   8   8   BEQ $02:C289      ; Skip attachment if player HP masked by $7F is zero.
02:C26D   8   8   REP #$10
02:C26F   8  16   LDX #$09D8        ; Pass player base $09D8 as a word index.
02:C272   8  16   JSL $08D865       ; Compare the actor and player boxes.
02:C276   8  16   SEP #$10
02:C278   8   8   BCC $02:C289      ; Carry clear follows the movement branch.
02:C27A   8   8   STZ $38           ; Reset struggle count.
02:C27C   8   8   LDA #$80
02:C27E   8   8   STA $37           ; Seed the $80-update window.
02:C280   8   8   LDA #$02
02:C282   8   8   STA $34           ; Switch to attachment family two. The shared $1F60 write occurs later.
02:C284   8   8   STZ $02           ; Reset phase.
02:C286   8   8   STZ $03           ; Reset step.
02:C288   8   8   RTS
```

### 02:C386

Dispatch the attached, thrown and recovery phases.

```asm
; Source    M   X   Instruction       Interpretation
02:C386   8   8   LDX $02
02:C388   8   8   JMP ($C38B,X)     ; The three bank-$02 words use +$02 directly.
```

### 02:C391

Attach at a signed pose offset and still count struggle input after the local step.

```asm
; Source    M   X   Instruction       Interpretation
02:C391   8   8   LDX $03
02:C393   8   8   JSR ($C3F0,X)     ; Run the selected attached step first.
02:C396   8   8   REP #$10
02:C398   8  16   LDX #$09D8        ; Set X to player base $09D8.
02:C39B   8  16   LDA $11
02:C39D   8  16   AND #$BF
02:C39F   8  16   STA $11           ; Remove the previous facing bit.
02:C3A1   8  16   LDA $0011,X
02:C3A4   8  16   AND #$40
02:C3A6   8  16   TSB $11           ; Merge player bit 6 into the actor's +$11.
02:C3A8   8  16   LDY $0014,X       ; Load the word pointer at player +$14 into Y.
02:C3AB   8  16   PHB
02:C3AC   8  16   LDA #$2F
02:C3AE   8  16   PHA
02:C3AF   8  16   PLB               ; Switch DB to $2F only for the selector read.
02:C3B0   8  16   LDA $0002,Y       ; Read one byte at pointer plus two.
02:C3B3   8  16   PLB               ; Restore DB before reading the offset pairs.
02:C3B4   8  16   REP #$20
02:C3B6  16  16   AND #$00FF
02:C3B9  16  16   ASL A             ; Double the zero-extended selector for a two-byte stride.
02:C3BA  16  16   TAY
02:C3BB  16  16   LDA $CA38,Y       ; Read pair byte zero at DB:$CA38+Y.
02:C3BE  16  16   AND #$00FF
02:C3C1  16  16   BIT #$0080
02:C3C4  16  16   BEQ $02:C3C9      ; Skip sign extension for nonnegative X.
02:C3C6  16  16   ORA #$FF00        ; Sign-extend negative X.
02:C3C9  16  16   BIT $10           ; Word BIT sees bit 6 of +$11 as V.
02:C3CB  16  16   BVS $02:C3D1      ; Set V keeps the signed X displacement. Clear V negates it.
02:C3CD  16  16   EOR #$FFFF
02:C3D0  16  16   INC A
02:C3D1  16  16   CLC
02:C3D2  16  16   ADC $0005,X
02:C3D5  16  16   STA $05           ; Write integer X relative to the player.
02:C3D7  16  16   LDA $CA39,Y       ; Read the signed Y byte at the next address.
02:C3DA  16  16   AND #$00FF
02:C3DD  16  16   BIT #$0080
02:C3E0  16  16   BEQ $02:C3E5      ; Skip extension when its sign bit is clear.
02:C3E2  16  16   ORA #$FF00        ; Sign-extend Y without horizontal mirroring.
02:C3E5  16  16   CLC
02:C3E6  16  16   ADC $0008,X
02:C3E9  16  16   STA $08           ; Write the integer Y. Neither fractional byte changes here.
02:C3EB  16  16   SEP #$30
02:C3ED   8   8   JMP $C5B9         ; Tail-call the struggle counter even when this step has requested a throw.
```

### 02:C3FE

Publish ownership on the first attached update.

```asm
; Source    M   X   Instruction       Interpretation
02:C3FE   8   8   INC $1F60         ; Increment the shared attachment byte after the overlap update.
02:C401   8   8   LDA #$01
02:C403   8   8   STA $39           ; Mark local ownership for cleanup.
02:C405   8   8   LDA #$13
02:C407   8   8   LDX $36
02:C409   8   8   BEQ $02:C40D      ; Retain the first script for an uncharged actor.
02:C40B   8   8   LDA #$1C
02:C40D   8   8   JSL $08C690       ; Initialize the selected latch animation.
02:C411   8   8   LDA #$02
02:C413   8   8   STA $03           ; Advance local step to two.
02:C415   8   8   RTS
```

### 02:C416

Wait for latch completion.

```asm
; Source    M   X   Instruction       Interpretation
02:C416   8   8   JSL $08C673       ; Advance the animation clock.
02:C41A   8   8   LDA $0F
02:C41C   8   8   BPL $02:C422      ; Continue waiting while bit 7 of +$0F is clear.
02:C41E   8   8   LDA #$04
02:C420   8   8   STA $03           ; Enter step four.
02:C422   8   8   RTS
```

### 02:C423

Steady attachment checks player, corridor and weather.

```asm
; Source    M   X   Instruction       Interpretation
02:C423   8   8   LDA $09FF
02:C426   8   8   AND #$7F
02:C428   8   8   BEQ $02:C450      ; Zero masked HP requests release.
02:C42A   8   8   JSR $C62B         ; Use the actor's X before this update's pose repositioning.
02:C42D   8   8   BCS $02:C450      ; An outside X requests release.
02:C42F   8   8   LDA $1F53
02:C432   8   8   CMP #$02
02:C434   8   8   BEQ $02:C44C      ; Weather two uses the dormant branch.
02:C436   8   8   CMP #$03
02:C438   8   8   BEQ $02:C443      ; Weather three uses the charge branch.
02:C43A   8   8   LDA $36
02:C43C   8   8   BEQ $02:C456      ; An already uncharged actor needs no change here.
02:C43E   8   8   LDA #$0A
02:C440   8   8   STA $03           ; Begin discharge at step $0A.
02:C442   8   8   RTS
```

### 02:C443

Rain branch.

```asm
; Source    M   X   Instruction       Interpretation
02:C443   8   8   LDA $36
02:C445   8   8   BNE $02:C456      ; Charged actors already match the weather.
02:C447   8   8   LDA #$06
02:C449   8   8   STA $03           ; Otherwise select charging step six.
02:C44B   8   8   RTS
```

### 02:C44C

Dormant or invalid-target branch.

```asm
; Source    M   X   Instruction       Interpretation
02:C44C   8   8   LDA $36
02:C44E   8   8   BNE $02:C43E      ; Discharge a charged attachment before releasing for dormant weather.
02:C450   8   8   LDA #$02
02:C452   8   8   STA $02           ; Set phase two to request the throw.
02:C454   8   8   STZ $03           ; Begin that phase at step zero.
02:C456   8   8   RTS
```

### 02:C47B

Run the throw step before displacement and terrain tests.

```asm
; Source    M   X   Instruction       Interpretation
02:C47B   8   8   LDX $03
02:C47D   8   8   JSR ($C4A8,X)     ; Select the launch, delay or sustained step.
02:C480   8   8   JSL $00D98D       ; Integrate on the launch update too.
02:C484   8   8   JSL $08CD5E       ; Probe terrain after movement.
02:C488   8   8   LDA $2B
02:C48A   8   8   BIT #$04
02:C48C   8   8   BEQ $02:C4A7      ; No floor bit skips the landing response.
02:C48E   8   8   LDA $2E
02:C490   8   8   CMP #$3F
02:C492   8   8   BNE $02:C4A1      ; Ordinary contact selects recovery.
02:C494   8   8   JSL $08E0F0       ; A $3F contact requests an effect.
02:C498   8   8   LDA #$04
02:C49A   8   8   STA $01           ; Schedule cleanup.
02:C49C   8   8   STZ $02           ; Clear phase.
02:C49E   8   8   STZ $03           ; Clear step.
02:C4A0   8   8   RTS
```

### 02:C4A1

Hand off to recovery.

```asm
; Source    M   X   Instruction       Interpretation
02:C4A1   8   8   LDA #$04
02:C4A3   8   8   STA $02           ; Select recovery phase four.
02:C4A5   8   8   STZ $03           ; Clear the step.
02:C4A7   8   8   RTS
```

### 02:C4AE

Choose a launch vector from the last actor-facing bit.

```asm
; Source    M   X   Instruction       Interpretation
02:C4AE   8   8   LDA $11
02:C4B0   8   8   ASL A
02:C4B1   8   8   ASL A             ; Two shifts put original +$11 bit 6 in carry.
02:C4B2   8   8   REP #$20
02:C4B4  16   8   BCS $02:C4C2      ; A set bit selects the negative X vector.
02:C4B6  16   8   LDA $F334
02:C4B9  16   8   STA $1A           ; With DB=$06 the positive X word is +361 subpixels.
02:C4BB  16   8   LDA $F336
02:C4BE  16   8   STA $1C           ; The Y word is +361 in the native upward-positive convention.
02:C4C0  16   8   BRA $02:C4CC      ; Join the common release.
```

### 02:C4C2

Opposite launch vector.

```asm
; Source    M   X   Instruction       Interpretation
02:C4C2  16   8   LDA $F394
02:C4C5  16   8   STA $1A           ; DB:$F394 supplies -361 subpixels.
02:C4C7  16   8   LDA $F396
02:C4CA  16   8   STA $1C           ; DB:$F396 supplies the same upward component.
```

### 02:C4CC

Clear attachment state on launch.

```asm
; Source    M   X   Instruction       Interpretation
02:C4CC  16   8   SEP #$20
02:C4CE   8   8   STZ $1F           ; Clear the upper acceleration byte.
02:C4D0   8   8   STZ $1E           ; Clear its low byte.
02:C4D2   8   8   STZ $39           ; Drop local ownership.
02:C4D4   8   8   STZ $1F60         ; Clear the entire global byte, without decrementing it.
02:C4D7   8   8   LDA #$10
02:C4D9   8   8   STA $3A           ; Start the 16-step delay.
02:C4DB   8   8   LDA #$15
02:C4DD   8   8   LDX $36
02:C4DF   8   8   BEQ $02:C4E3      ; Choose the uncharged script for zero +$36.
02:C4E1   8   8   LDA #$1D
02:C4E3   8   8   JSL $08C690       ; Load the throw script.
02:C4E7   8   8   LDA #$02
02:C4E9   8   8   STA $03           ; Switch to delay step two.
02:C4EB   8   8   RTS
```

### 02:C4EC

Enable acceleration after the initial launch delay.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EC   8   8   DEC $3A
02:C4EE   8   8   BNE $02:C4F8      ; Until expiry only the marker check remains.
02:C4F0   8   8   LDA #$40
02:C4F2   8   8   STA $1E           ; Write $40 to the low acceleration byte before this update's integration.
02:C4F4   8   8   LDA #$04
02:C4F6   8   8   STA $03           ; Enter sustained step four.
02:C4F8   8   8   LDA $0F
02:C4FA   8   8   BMI $02:C500      ; Hold a marked end.
02:C4FC   8   8   JSL $08C673       ; Advance otherwise.
02:C500   8   8   RTS
```

### 02:C58A

Cleanup after culling, destruction or lightning.

```asm
; Source    M   X   Instruction       Interpretation
02:C58A   8   8   LDA $39
02:C58C   8   8   BEQ $02:C593      ; A non-owner skips the shared clear.
02:C58E   8   8   STZ $39           ; Drop the local owner flag.
02:C590   8   8   STZ $1F60         ; An owner clears the entire attachment byte.
02:C593   8   8   DEC $1F5D         ; Decrement the shared hatchling count.
02:C596   8   8   JML $00DB5C       ; Tail-call slot cleanup.
```

### 02:C5B9

The expiry update ignores input.

```asm
; Source    M   X   Instruction       Interpretation
02:C5B9   8   8   DEC $37
02:C5BB   8   8   BNE $02:C5C4      ; Only a nonzero remaining window reaches the input reader.
02:C5BD   8   8   LDA #$80
02:C5BF   8   8   STA $37           ; Restart at 128.
02:C5C1   8   8   STZ $38           ; Clear the count and return.
02:C5C3   8   8   RTS
```

### 02:C5C4

Count updates with at least one direction bit.

```asm
; Source    M   X   Instruction       Interpretation
02:C5C4   8   8   LDA $0A13
02:C5C7   8   8   BIT #$0F          ; Test all four directions as one mask.
02:C5C9   8   8   BEQ $02:C5D9      ; Skip when none are set.
02:C5CB   8   8   INC $38           ; Multiple simultaneous bits count once.
02:C5CD   8   8   LDA $38
02:C5CF   8   8   CMP #$14
02:C5D1   8   8   BNE $02:C5D9      ; Require exactly twenty counted updates.
02:C5D3   8   8   LDA #$02
02:C5D5   8   8   STA $02           ; Enter throw phase two.
02:C5D7   8   8   STZ $03           ; Start its first step.
02:C5D9   8   8   RTS
```

### 02:C5FF

Rightod consumes the marker set by the stage controller.

```asm
; Source    M   X   Instruction       Interpretation
02:C5FF   8   8   LDA $3B
02:C601   8   8   BEQ $02:C62A      ; No request bypasses both clocks.
02:C603   8   8   DEC $3C           ; Decrement the 20-call phase counter.
02:C605   8   8   BEQ $02:C610      ; An expired phase takes priority over the shorter divider.
02:C607   8   8   DEC $3E           ; Decrement the short countdown only on other updates.
02:C609   8   8   BPL $02:C626      ; A nonnegative result reaches the status clear.
02:C60B   8   8   LDA $3D
02:C60D   8   8   STA $3E           ; Underflow reloads the divider and returns without this mask operation.
02:C60F   8   8   RTS
```

### 02:C610

Reset phases, reduce the divider and end the request.

```asm
; Source    M   X   Instruction       Interpretation
02:C610   8   8   LDA #$14
02:C612   8   8   STA $3C           ; Reload twenty calls.
02:C614   8   8   LDA $3D
02:C616   8   8   DEC A
02:C617   8   8   DEC A             ; Two decrements take five to three, then one, then $FF.
02:C618   8   8   STA $3D           ; Save the new reload.
02:C61A   8   8   STA $3E           ; Restart the inner countdown too.
02:C61C   8   8   BPL $02:C626      ; Phases one and two go directly to the mask.
02:C61E   8   8   LDA #$05
02:C620   8   8   STA $3D           ; At the third expiry restore reload five.
02:C622   8   8   STA $3E           ; Reset the countdown to five.
02:C624   8   8   STZ $3B           ; Clear the marker on eligible call sixty from fresh counters.
02:C626   8   8   LDA #$0E
02:C628   8   8   TRB $11           ; Clear +$11 bits 1..3 even on the final call. The preceding contact path may have cleared these bits independently.
02:C62A   8   8   RTS
```

### 02:C62B

Unsigned Rightod X interval.

```asm
; Source    M   X   Instruction       Interpretation
02:C62B   8   8   REP #$20
02:C62D  16   8   LDA $05
02:C62F  16   8   CMP #$0B88
02:C632  16   8   BCC $02:C63D      ; Below $0B88 goes to the carry-set exit.
02:C634  16   8   CMP #$12F0
02:C637  16   8   BCS $02:C63D      ; At or above $12F0 also exits with carry set.
02:C639  16   8   SEP #$20
02:C63B   8   8   CLC               ; Admit the half-open interval.
02:C63C   8   8   RTS
```

### 02:C63D

Outside the allowed interval.

```asm
; Source    M   X   Instruction       Interpretation
02:C63D  16   8   SEP #$21          ; SEP selects byte A and sets carry.
02:C63F   8   8   RTS
```

### 02:C640

Initialize the separate type 1 observer.

```asm
; Source    M   X   Instruction       Interpretation
02:C640   8   8   LDA $01
02:C642   8   8   BNE $02:C64A      ; After initialization use the active path.
02:C644   8   8   STZ $1F60         ; Clear the shared attachment byte on the first visit.
02:C647   8   8   INC $01           ; Set the local state nonzero.
02:C649   8   8   RTL
```

### 02:C64A

Write player gravity while attachment is signaled.

```asm
; Source    M   X   Instruction       Interpretation
02:C64A   8   8   REP #$20
02:C64C  16   8   LDA $09DD
02:C64F  16   8   CMP #$1780        ; Use the player's unsigned integer X.
02:C652  16   8   SEP #$20
02:C654   8   8   BCS $02:C661      ; At or beyond $1780 retire the observer.
02:C656   8   8   LDA $1F60
02:C659   8   8   BEQ $02:C660      ; No attachment means no write. This branch does not restore a previous gravity value.
02:C65B   8   8   LDA #$80
02:C65D   8   8   STA $09F6         ; Write $80 to player +$1E at $09F6, identified as gravity in the runtime map.
02:C660   8   8   RTL
```

### 02:C661

Retire the observer.

```asm
; Source    M   X   Instruction       Interpretation
02:C661   8   8   JML $00DB5C       ; Tail-call slot cleanup without a local gravity write.
```

### 02:C866

The type 3 ID $2B controller checks player position first.

```asm
; Source    M   X   Instruction       Interpretation
02:C866   8   8   STZ $37           ; Reset this update's skip byte.
02:C868   8   8   JSR $CAD4         ; Apply the X-dependent gate.
02:C86B   8   8   LDA $37
02:C86D   8   8   BNE $02:C874      ; A nonzero skip byte returns without processing a state.
02:C86F   8   8   LDX $01
02:C871   8   8   JMP ($C875,X)     ; Dispatch via the primary state in +$01.
```

### 02:C874

Skipped update.

```asm
; Source    M   X   Instruction       Interpretation
02:C874   8   8   RTL               ; No selection or countdown work here.
```

### 02:C87B

Controller retirement.

```asm
; Source    M   X   Instruction       Interpretation
02:C87B   8   8   JML $00DB5C       ; Tail-call the slot clear routine.
```

### 02:C87F

Initialize the targeting controller.

```asm
; Source    M   X   Instruction       Interpretation
02:C87F   8   8   JSL $00DA22       ; Initialize the actor record.
02:C883   8   8   LDA #$04
02:C885   8   8   STA $26           ; Set contact damage to four.
02:C887   8   8   STA $27           ; Set HP to four.
02:C889   8   8   LDA #$04
02:C88B   8   8   STA $12           ; Write +$12.
02:C88D   8   8   STA $2F           ; Write +$2F.
02:C88F   8   8   REP #$20
02:C891  16   8   LDA #$CD6A
02:C894  16   8   STA $20           ; Set the controller's own contact descriptor, not the marked target's box.
02:C896  16   8   SEP #$20
02:C898   8   8   LDA #$02
02:C89A   8   8   STA $01           ; Enter main state two.
02:C89C   8   8   STZ $02           ; Clear phase.
02:C89E   8   8   STZ $03           ; Clear step.
02:C8A0   8   8   RTL
```

### 02:C8A1

Dispatch the second level.

```asm
; Source    M   X   Instruction       Interpretation
02:C8A1   8   8   LDX $02
02:C8A3   8   8   JSR ($C8A7,X)     ; Offset zero selects the timer. Four selects the targeted attempt.
02:C8A6   8   8   RTL
```

### 02:C8AF

Dispatch waiting steps.

```asm
; Source    M   X   Instruction       Interpretation
02:C8AF   8   8   LDX $03
02:C8B1   8   8   JMP ($C8B4,X)     ; Offsets zero, two and four select timer setup, countdown and selection.
```

### 02:C8BA

Reset the next attempt.

```asm
; Source    M   X   Instruction       Interpretation
02:C8BA   8   8   LDA #$78
02:C8BC   8   8   STA $33           ; Start a 120-call countdown.
02:C8BE   8   8   STZ $1F5E         ; Clear the shared ground-contact byte.
02:C8C1   8   8   STZ $34           ; Clear this controller's first-hit latch.
02:C8C3   8   8   STZ $36           ; Clear the active contact gate.
02:C8C5   8   8   LDA #$02
02:C8C7   8   8   STA $03           ; Switch to countdown step two.
02:C8C9   8   8   RTS
```

### 02:C8CA

Admit only weather three and a clear secondary gate.

```asm
; Source    M   X   Instruction       Interpretation
02:C8CA   8   8   DEC $33
02:C8CC   8   8   BNE $02:C8E0      ; Return before expiry.
02:C8CE   8   8   STZ $03           ; Default to timer setup again.
02:C8D0   8   8   LDA $1F53
02:C8D3   8   8   CMP #$03
02:C8D5   8   8   BNE $02:C8E0      ; Other weather restarts the wait.
02:C8D7   8   8   LDA $1F55
02:C8DA   8   8   BNE $02:C8E0      ; A nonzero $1F55 also restarts it.
02:C8DC   8   8   LDA #$04
02:C8DE   8   8   STA $03           ; Otherwise enter selection step four.
02:C8E0   8   8   RTS
```

### 02:C8E1

Select the targeted phase unconditionally on this path.

```asm
; Source    M   X   Instruction       Interpretation
02:C8E1   8   8   JSL $08CB42       ; The shared random helper is called.
02:C8E5   8   8   LDX #$04          ; Load a constant phase offset four despite the random result.
02:C8E7   8   8   BRA $02:C8EF      ; Skip the comparison bytes before the state store.
```

### 02:C8EF

Commit the next controller phase.

```asm
; Source    M   X   Instruction       Interpretation
02:C8EF   8   8   STX $02           ; Set +$02 from X.
02:C8F1   8   8   STZ $03           ; Restart at step zero.
02:C8F3   8   8   RTS
```

### 02:C933

A target request precedes the separate live contact check.

```asm
; Source    M   X   Instruction       Interpretation
02:C933   8   8   LDX $03
02:C935   8   8   JSR ($C94C,X)     ; Dispatch the targeted phase's local step.
02:C938   8   8   LDA $36
02:C93A   8   8   BEQ $02:C94B      ; No live pass occurs until +$36 is nonzero.
02:C93C   8   8   JSL $08D752       ; Run the shared player-contact path.
02:C940   8   8   LDA $34
02:C942   8   8   BNE $02:C947      ; Once a hit is latched, skip subsequent receiver scans.
02:C944   8   8   JSR $CA70         ; Search actual overlaps independently of +$3A.
02:C947   8   8   JSL $00D859       ; Run the shared proximity pass.
02:C94B   8   8   RTS
```

### 02:C954

Request a Rightod target.

```asm
; Source    M   X   Instruction       Interpretation
02:C954   8   8   JSR $CA1D         ; Find the closest eligible X distance and set that actor's marker.
02:C957   8   8   BCS $02:C95E      ; Carry set takes the no-target fallback.
02:C959   8   8   LDA #$02
02:C95B   8   8   STA $03           ; Wait for the selected actor's marker to clear.
02:C95D   8   8   RTS
```

### 02:C95E

Fallback on no candidate or a stale slot.

```asm
; Source    M   X   Instruction       Interpretation
02:C95E   8  16   SEP #$30          ; Force byte widths. Entry can also arrive with byte indexes from the failed initial scan.
02:C960   8   8   LDA #$02
02:C962   8   8   STA $02           ; Switch to phase two.
02:C964   8   8   STZ $03           ; Restart its step.
02:C966   8   8   RTS
```

### 02:C967

Recheck the saved base and start the downward movement only after marker clearance.

```asm
; Source    M   X   Instruction       Interpretation
02:C967   8   8   REP #$10
02:C969   8  16   LDX $3A           ; Recover the saved 16-bit slot address.
02:C96B   8  16   LDA $0000,X
02:C96E   8  16   BEQ $02:C95E      ; An inactive slot cancels the targeted attempt.
02:C970   8  16   LDA $000A,X
02:C973   8  16   CMP #$27
02:C975   8  16   BNE $02:C95E      ; A changed ID cancels it too.
02:C977   8  16   LDA $003B,X
02:C97A   8  16   BNE $02:C9BA      ; Stay in this step until the marked slot clears +$3B. The wait returns with X16.
02:C97C   8  16   REP #$20
02:C97E  16  16   LDA $0005,X
02:C981  16  16   STA $05           ; Copy the target's current X at release time.
02:C983  16  16   LDA $1E60
02:C986  16  16   SEC
02:C987  16  16   SBC #$0020        ; Subtract 32 from camera Y.
02:C98A  16  16   STA $08           ; Set initial Y above the camera.
02:C98C  16  16   STZ $1A           ; Zero horizontal speed.
02:C98E  16  16   LDA #$F800
02:C991  16  16   STA $1C           ; Set native vertical speed to -$0800.
02:C993  16  16   SEP #$30
02:C995   8   8   STZ $1F           ; Clear high acceleration.
02:C997   8   8   LDA #$40
02:C999   8   8   STA $1E           ; Set its low byte to $40.
02:C99B   8   8   INC $36           ; Enable the separate collision scan on this call.
02:C99D   8   8   LDA #$03
02:C99F   8   8   JSL $08C690       ; Set the action script.
02:C9A3   8   8   LDA #$2B
02:C9A5   8   8   JSL $00851E       ; Submit the associated system command.
02:C9A9   8   8   STZ $0B           ; Clear local parameter.
02:C9AB   8   8   LDA #$10
02:C9AD   8   8   STA $0000         ; Prepare a word offset of sixteen.
02:C9B0   8   8   STZ $0001         ; Clear the high offset byte.
02:C9B3   8   8   JSR $CA8C         ; Request an auxiliary type 0 slot. Failure does not prevent the step change.
02:C9B6   8   8   LDA #$04
02:C9B8   8   8   STA $03           ; Enter movement step four.
02:C9BA   8   8   RTS
```

### 02:C9BB

Movement continues during the live contact phase.

```asm
; Source    M   X   Instruction       Interpretation
02:C9BB   8   8   JSL $00D98D       ; Advance velocity and position.
02:C9BF   8   8   JSL $08CD5E       ; Check terrain.
02:C9C3   8   8   LDA $2B
02:C9C5   8   8   BIT #$04
02:C9C7   8   8   BEQ $02:C9D6      ; No floor bit leaves the current step unchanged.
02:C9C9   8   8   INC $1F5E         ; Record ground contact.
02:C9CC   8   8   LDA #$0A
02:C9CE   8   8   JSL $08C690       ; Set the impact action.
02:C9D2   8   8   LDA #$06
02:C9D4   8   8   STA $03           ; Advance to step six.
02:C9D6   8   8   RTS
```

### 02:C9D7

Leave the targeted phase on the marker.

```asm
; Source    M   X   Instruction       Interpretation
02:C9D7   8   8   JSL $08C673       ; Advance the current action.
02:C9DB   8   8   LDA $0F
02:C9DD   8   8   BPL $02:C9E5      ; Keep waiting for a negative +$0F.
02:C9DF   8   8   LDA #$06
02:C9E1   8   8   STA $02           ; Select phase six.
02:C9E3   8   8   STZ $03           ; Clear the phase step.
02:C9E5   8   8   RTS
```

### 02:CA1D

Scan fifteen type 3 slots by absolute horizontal distance from the player.

```asm
; Source    M   X   Instruction       Interpretation
02:CA1D   8   8   REP #$10          ; Use word-sized slot addresses.
02:CA1F   8  16   LDX #$7FFF
02:CA22   8  16   STX $38           ; Start at distance $7FFF, reserving it for no result.
02:CA24   8  16   LDX #$0D18        ; Start at the first type 3 slot.
02:CA27   8  16   SEP #$20
02:CA29   8  16   LDA $0000,X
02:CA2C   8  16   BEQ $02:CA4C      ; Skip a zero active byte.
02:CA2E   8  16   LDA $000A,X
02:CA31   8  16   CMP #$27
02:CA33   8  16   BNE $02:CA4C      ; Skip IDs other than $27. No Y, weather form or HP check is present here.
02:CA35   8  16   REP #$20
02:CA37  16  16   LDA $0005,X
02:CA3A  16  16   SEC
02:CA3B  16  16   SBC $09DD         ; Use the wrapped 16-bit difference between actor and player X.
02:CA3E  16  16   BPL $02:CA44      ; Use a nonnegative difference directly.
02:CA40  16  16   EOR #$FFFF
02:CA43  16  16   INC A             ; Finish two's-complement negation of a negative difference.
02:CA44  16  16   CMP $38
02:CA46  16  16   BCS $02:CA4C      ; Unsigned greater or equal skips replacement. Ties keep the lower address and distances at least $7FFF never win.
02:CA48  16  16   STA $38           ; Retain the smaller distance.
02:CA4A  16  16   STX $3A           ; Retain that actor base separately.
02:CA4C  16  16   REP #$20          ; Reestablish M16 also on skips from byte tests.
02:CA4E  16  16   TXA
02:CA4F  16  16   CLC
02:CA50  16  16   ADC #$0040        ; Advance $40 bytes.
02:CA53  16  16   TAX
02:CA54  16  16   CPX #$10D8
02:CA57  16  16   BCC $02:CA27      ; Repeat below the exclusive end $10D8.
02:CA59  16  16   SEP #$20
02:CA5B   8  16   LDY $38
02:CA5D   8  16   CPY #$7FFF
02:CA60   8  16   BEQ $02:CA6D      ; The sentinel selects the carry-set failure return.
02:CA62   8  16   LDX $3A           ; Load the winner.
02:CA64   8  16   LDA #$01
02:CA66   8  16   STA $003B,X       ; Write one to Rightod +$3B without resetting its other timers.
02:CA69   8  16   SEP #$30          ; Restore byte widths.
02:CA6B   8   8   CLC               ; Carry clear denotes success.
02:CA6C   8   8   RTS
```

### 02:CA6D

No selection.

```asm
; Source    M   X   Instruction       Interpretation
02:CA6D   8  16   SEP #$31          ; Restore both byte widths and return carry set.
02:CA6F   8   8   RTS
```

### 02:CA70

Consume a fresh contact result rather than the saved candidate pointer.

```asm
; Source    M   X   Instruction       Interpretation
02:CA70   8   8   JSL $08D7D5       ; The shared scan returns a type ID and a pointer in absolute scratch.
02:CA74   8   8   BEQ $02:CA8B      ; No result returns immediately.
02:CA76   8   8   CMP #$27
02:CA78   8   8   BNE $02:CA8B      ; Ignore other IDs. This call does not resume scanning after a non-Rightod hit.
02:CA7A   8   8   REP #$10
02:CA7C   8  16   LDX $0000         ; Read the actual contact slot, independent of the stored selection at +$3A.
02:CA7F   8  16   LDA #$06
02:CA81   8  16   STA $0001,X       ; Force main state six, which points to $02:C1AB.
02:CA84   8  16   STZ $0002,X       ; Clear that actor's local phase byte.
02:CA87   8  16   SEP #$10
02:CA89   8   8   INC $34           ; Latch this controller's successful contact.
02:CA8B   8   8   RTS
```

### 02:CAD4

Retire the targeting controller beyond the end threshold.

```asm
; Source    M   X   Instruction       Interpretation
02:CAD4   8   8   REP #$20
02:CAD6  16   8   LDA $09DD
02:CAD9  16   8   CMP #$1780        ; Compare the player's unsigned X against $1780.
02:CADC  16   8   BCC $02:CAE5      ; Smaller X enters a second range test.
02:CADE  16   8   SEP #$20
02:CAE0   8   8   LDA #$04
02:CAE2   8   8   STA $01           ; Set main state four before the primary dispatch.
02:CAE4   8   8   RTS
```

### 02:CAE5

Pause the targeting controller at intermediate X.

```asm
; Source    M   X   Instruction       Interpretation
02:CAE5  16   8   CMP #$1500        ; Compare with $1500.
02:CAE8  16   8   SEP #$20
02:CAEA   8   8   BCC $02:CAEE      ; Below $1500 allow the controller update.
02:CAEC   8   8   INC $37           ; Set the skip byte for $1500 through $177F inclusive.
02:CAEE   8   8   RTS
```

### 08:D7D5

First overlapping type 3 slot wins the contact helper.

```asm
; Source    M   X   Instruction       Interpretation
08:D7D5   8   8   REP #$10          ; Use word indexes.
08:D7D7   8  16   LDA $27
08:D7D9   8  16   AND #$7F
08:D7DB   8  16   STA $27           ; Store the receiver's masked HP.
08:D7DD   8  16   BEQ $08:D81C      ; Return no result at zero HP.
08:D7DF   8  16   LDA $30
08:D7E1   8  16   BNE $08:D81C      ; A nonzero receiver +$30 blocks the search.
08:D7E3   8  16   LDA $0E
08:D7E5   8  16   BEQ $08:D81C      ; Zero receiver +$0E also blocks it.
08:D7E7   8  16   LDX #$0D18        ; Start at $0D18, independently of the earlier selected address.
08:D7EA   8  16   REP #$20
08:D7EC  16  16   TDC
08:D7ED  16  16   STA $0000         ; Use D as the self-exclusion address.
08:D7F0  16  16   SEP #$20
08:D7F2   8  16   CPX $0000
08:D7F5   8  16   BEQ $08:D810      ; Skip the receiver itself.
08:D7F7   8  16   LDA $0000,X
08:D7FA   8  16   BEQ $08:D810      ; Ignore inactive slots.
08:D7FC   8  16   LDA $0030,X
08:D7FF   8  16   BNE $08:D810      ; Ignore nonzero candidate +$30.
08:D801   8  16   JSL $08D865       ; Run the shared descriptor overlap check with X16.
08:D805   8  16   BCC $08:D810      ; Continue on a miss.
08:D807   8  16   LDA $000A,X       ; Load the first accepted candidate's ID.
08:D80A   8  16   STX $0000         ; Overwrite scratch with that candidate's pointer.
08:D80D   8  16   SEP #$10          ; Return with byte indexes.
08:D80F   8   8   RTL
```

### 08:D810

Advance after a rejected contact.

```asm
; Source    M   X   Instruction       Interpretation
08:D810   8  16   REP #$21          ; Select word A and clear carry.
08:D812  16  16   TXA
08:D813  16  16   ADC #$0040        ; Step by the type 3 stride.
08:D816  16  16   TAX
08:D817  16  16   CMP #$10D8
08:D81A  16  16   BCC $08:D7EA      ; Continue below $10D8.
08:D81C  16  16   SEP #$32          ; Set Z on failure and restore M8/X8. Early failures can also reach this instruction with M8.
08:D81E   8   8   RTL
```

## Sources

- `docs/enemies/native/review/X2-Rightod.md`
- `docs/enemies/native/review/X2-WeatherSeed.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `MegaEDXCore/Research/mmx2-usa-runtime.json`
- `XSharp.Enemies.X2/Enemies/Functional/Rightod.cs`
- `XSharp.Enemies.X2/Enemies/Functional/RightodMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/WeatherSeed.cs`
- `XSharp.Tests/X2RightodReviewTests.cs`

## Open questions

- This is a static review. Neither the player movement resulting from the $09F6 write nor its persistence against other gravity writers was measured. The reviewed C# adapter uses a live-entity attachment check and a fixed pose offset. It does not implement the native marker handshake or this external gravity writer.
- The 60-call calculation assumes fresh counters and continued execution of the marker service. A newly marked slot is not guaranteed to survive or reach the service on every video frame. The stored target is rechecked by occupancy and ID, without an observed generation counter.
- The pose row uses the player's bank-$2F pointer plus two and indexes signed pairs in the restored DB. The normal DB=$06 interpretation follows the startup code at $00:8038..803B. No bound on all player pose indices was established. The downstream display effect of status masking remains unmeasured.
- The review follows the actor's attachment and lightning interactions. Pursuit movement, later floor recovery, unrelated controller phases, effects and animation contents are outside this trace. The supplied XSharp test suite was inspected only.
