# X2 — Sea Canthller part allocation, breakage and drifting debris

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Stage 03 event 14 places the type $03 body id $29 at (384,1216). The body resets to (128,1200) and claims eight $2A parts in descending order. A failed allocation leaves earlier claims intact and a later call in that startup state begins again at seven. Each lethal part response decrements the parent's byte before the explosion attempt. For parts 5..7 only, a second allocation attempts scene id $2B. Both requests compete for the same forty-slot pool. The explosion uses a signed offset, whereas debris starts at the restored integer position with the parent's velocities. Its subtype skips randomized motion and its slot index selects the display phase. This trace covers construction, breakage and the part's alternate exit path. Gate motion is covered separately. It is a static analysis, with no assumption that pool exhaustion occurred in a recorded run. Code bank $80 denotes the ROM mirror of $00. The indexed jumps use the program bank. Absolute data reads assume DBR $06, established by the boot setup at $00:8038..803B and consistent with the pinned tables and route receipt. Both ordinary object loops set M and X to byte mode before dispatch.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body direct page | +$01 | 1 | Even parent phase offset. Startup stays zero until a full pass succeeds. Two selects the route and four selects the exit. | `07:D762`, `07:D804`, `07:D845` |
| Body direct page | +$34 | 1 | Descending child index during startup, reset to seven on reentry and decremented per successful allocation. | `07:D7C5`, `07:D7D8`, `07:D7F5` |
| Body direct page | +$3F | 1 | Six-loss budget, tested for zero or bit 7 before another route update. Each linked break decrements the byte through X. | `07:D7AD`, `03:96F8`, `07:D80E` |
| Low WRAM mirror | $1F5A | 1 | Shared exit signal. Zero permits normal part updates. One selects follow mode. $FF releases following parts. | `07:D797`, `07:D835`, `07:DAA9`, `03:9132`, `03:9472` |
| Linked part direct page | +$01 | 1 | Outer state zero, two or four. Both detached destruction and encounter exit select four. | `03:90C5`, `03:912D`, `03:915D`, `03:978D` |
| Linked part direct page | +$02 | 1 | Behavior offset from descriptor byte six. Only subtype one has value $08 for searchlight cleanup. | `03:9107`, `03:910A`, `03:9137`, `03:9167` |
| Linked part direct page | +$0B | 1 | Part index 0..7 written in descending order. Scaled by eight for setup and by four for the explosion offsets. | `07:D7DA`, `03:90E6`, `03:96FF`, `03:972D` |
| Linked part direct page | +$33 | 2 | Low WRAM slot address of the body copied from D. Used for position, velocity and the shared loss counter. | `07:D7F0`, `03:9489`, `03:96F6`, `03:9778` |
| Linked part direct page | +$38 | 4 | Saved integer X and Y words around the displaced explosion request. | `03:9709`, `03:9713`, `03:9723`, `03:9727` |
| Linked part direct page | +$3C | 1 | Detached flag. Set before the debris attempt so even a failed request forces removal on the next state-four visit. | `03:90E4`, `03:973D`, `03:946E` |
| ROM data bank $06 | $CC5A | 64 | Eight records of eight bytes. The contact pointer word is followed by health, queue, initial pose, broken pose and behavior offset. Byte seven is not interpreted here. Health by subtype is 12, 40, 30, 24, 120, 30, 12 and 72. | `03:90EE`, `03:90FD`, `03:9102`, `03:910C`, `03:9733`, `03:9107` |
| ROM data bank $06 | $CCF0 | 32 | Eight signed X/Y displacement pairs, four bytes each. Detached subtypes 5, 6 and 7 use (15,12), (50,7) and (-12,20) pixels for the initial explosion only. | `03:970C`, `03:9716` |
| ROM data bank $06 | $ECC8 | 12 | Three four-byte descriptors selected by $EB38 + 4*($64..$66). Bytes 0, 1, 2 and 3 select mapping, assembly, animation and display queue. Only this subset is bounded here. | `01:F073`, `01:F090`, `01:F0AE`, `01:F0B4`, `01:F0EB` |
| Detached scene direct page | +$0B | 1 | Subtype $64..$66 during setup. Replaced by (D minus $1818) AND $20 once descriptor offsets have been computed. | `03:9754`, `01:F083`, `01:F0BC`, `01:F0E8`, `01:F12A` |
| Detached scene direct page | +$0C | 2 | Zero threshold bypasses generic bounce. | `03:976B`, `01:F0F3` |
| Detached scene direct page | +$10 | 1 | Local byte clock, initialized to zero and incremented before each motion test. Display eligibility uses its low bit. | `01:F0B8`, `01:F10A`, `01:F127` |
| Detached scene direct page | +$1A | 2 | Horizontal velocity, signed subpixels per update, copied from the body and integrated by addition. | `03:977A`, `03:977D`, `00:D936`, `00:D9B4` |
| Detached scene direct page | +$1C | 2 | Vertical velocity, signed subpixels per update, copied from the body and integrated by subtraction after decrement. | `03:9780`, `03:9783`, `00:D928`, `00:D9CA` |
| Detached scene direct page | +$1E | 1 | Vertical decrement of eight subpixels per update squared. | `03:9766`, `00:D91D` |
| Detached scene direct page | +$1F | 1 | Horizontal decrement set to zero. | `03:9761`, `00:D92B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FBE0` | `27 FD` | `80` | `80:FD27` | `80:D225` | Main id $29 selects the parent veneer. |
| `80:FBE2` | `2C FD` | `80` | `80:FD2C` | `80:D225` | Main id $2A selects the part veneer. |
| `80:FD28` | `62 D7 07` | encoded | `07:D762` | `80:FD27` | Long call to the parent. |
| `80:FD2D` | `C5 90 03` | encoded | `03:90C5` | `80:FD2C` | Long call to the linked piece. |
| `07:D767` | `6D D7` | `07` | `07:D76D` | `07:D764` | Offset zero selects startup. |
| `07:D769` | `0E D8` | `07` | `07:D80E` | `07:D764` | Offset two selects active processing. |
| `07:D76B` | `54 DA` | `07` | `07:DA54` | `07:D764` | Offset four selects the separate sink and restoration program. |
| `07:D772` | `76 D7` | `07` | `07:D776` | `07:D76F` | Initialize one time. |
| `07:D774` | `BF D7` | `07` | `07:D7BF` | `07:D76F` | Every allocation pass restarts here. |
| `07:D7C8` | `E5 DA 00` | encoded | `00:DAE5` | `07:D7C7` | Request a main record, distinct from the later effect requests. |
| `03:90CA` | `D0 90` | `03` | `03:90D0` | `03:90C7` | State zero waits for initialization. |
| `03:90CC` | `32 91` | `03` | `03:9132` | `03:90C7` | State two checks the encounter exit flag first. |
| `03:90CE` | `6B 94` | `03` | `03:946B` | `03:90C7` | State four follows or retires. |
| `03:9182` | `F4 96` | `03` | `03:96F4` | `03:9181` | A negative damage response enters the break routine. |
| `03:971E` | `F0 E0 08` | encoded | `08:E0F0` | `03:971D` | First request uses a temporary offset from the linked piece. |
| `08:E0C4` | `97 DA 00` | encoded | `00:DA97` | `08:E0C3` | The explosion claims from the same pool as debris. |
| `03:9742` | `97 DA 00` | encoded | `00:DA97` | `03:9741` | The second request can fail even after the primary effect succeeds. |
| `80:F6A9` | `AE F7` | `80` | `80:F7AE` | `80:D01C` | Scene id $2B indexes $F653 + $56. This is not an enemy id. |
| `80:F7AF` | `68 F0 01` | encoded | `01:F068` | `80:F7AE` | Long transfer to the scene routine used for detached pieces. |
| `01:F120` | `19 D9 00` | encoded | `00:D919` | `01:F11F` | Movement helper called for every in-range debris update. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D1C1

Ordinary scan of the main actor pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18        ; First slot is $0D18.
80:D1C6  16   8   TCD               ; Install its address as D.
80:D1C7  16   8   SEP #$30          ; Force byte A and byte indices.
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0      ; Skip a zero status.
80:D1CD   8   8   JSR $D211         ; Dispatch this occupied record.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE      ; A mode change leaves this ordinary loop.
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040        ; Step $40 bytes.
80:D1DB  16   8   CMP #$10D8
80:D1DE  16   8   BCC $80:D1C6      ; Continue below $10D8, the exclusive limit.
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 80:D211

Save integer position and select the main actor handler.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Save old X as a word.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24           ; Save old Y.
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear display marker bit 7.
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A             ; Double the actor id.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Read a word from $FB8E in the program bank.
```

### 80:FD27

Body bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD27   8   8   JSL $07D762       ; Enter bank $07 with D pointing at the body.
80:FD2B   8   8   RTS
```

### 80:FD2C

Part bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD2C   8   8   JSL $0390C5       ; Enter bank $03 with D pointing at one piece.
80:FD30   8   8   RTS
```

### 07:D762

Select the parent phase.

```asm
; Source    M   X   Instruction       Interpretation
07:D762   8   8   LDX $01
07:D764   8   8   JMP ($D767,X)     ; Indexed word jump using even offsets 0, 2 or 4.
```

### 07:D76D

Select initialization or child allocation.

```asm
; Source    M   X   Instruction       Interpretation
07:D76D   8   8   LDX $02
07:D76F   8   8   JMP ($D772,X)     ; Use the parent's +$02 as a byte offset into two words.
```

### 07:D776

Reset parent geometry, encounter flags and loss count.

```asm
; Source    M   X   Instruction       Interpretation
07:D776   8   8   LDA #$40
07:D778   8   8   TSB $11           ; Set attribute bit $40.
07:D77A   8   8   REP #$20
07:D77C  16   8   LDA #$0080
07:D77F  16   8   STA $05           ; Override placed X with 128.
07:D781  16   8   LDA #$04B0
07:D784  16   8   STA $08           ; Override placed Y with 1200.
07:D786  16   8   LDA #$CB2C
07:D789  16   8   STA $20           ; Install the body descriptor word $CB2C.
07:D78B  16   8   STZ $35           ; Clear the route cursor word.
07:D78D  16   8   STZ $39
07:D78F  16   8   LDA #$0004
07:D792  16   8   STA $1F57         ; Initialize shared word $1F57 to four.
07:D795  16   8   SEP #$20
07:D797   8   8   STZ $1F5A         ; Clear shared exit signal.
07:D79A   8   8   STZ $1F5B         ; Clear its companion flag.
07:D79D   8   8   STZ $28
07:D79F   8   8   LDA #$7F
07:D7A1   8   8   STA $27           ; Seed +$27 with $7F.
07:D7A3   8   8   LDA #$04
07:D7A5   8   8   STA $26
07:D7A7   8   8   STZ $3B
07:D7A9   8   8   STZ $3C
07:D7AB   8   8   LDA #$06
07:D7AD   8   8   STA $3F           ; Set the part-loss budget to six, despite requesting eight slots.
07:D7AF   8   8   STZ $1F59
07:D7B2   8   8   LDA #$01
07:D7B4   8   8   STA $1F5C         ; Set $1F5C to one.
07:D7B7   8   8   STZ $1F5D
07:D7BA   8   8   LDA #$02
07:D7BC   8   8   STA $02           ; Select the allocation stage and return.
07:D7BE   8   8   RTL
```

### 07:D7BF

Start a descending pass. Allocation failure does not undo earlier claims.

```asm
; Source    M   X   Instruction       Interpretation
07:D7BF   8   8   SEP #$20
07:D7C1   8   8   REP #$10          ; Use 16-bit X for slot addresses.
07:D7C3   8  16   LDA #$07
07:D7C5   8  16   STA $34           ; Overwrite the cursor with seven every time this startup phase is entered.
07:D7C7   8  16   JSL $00DAE5       ; Request a free main-pool slot.
07:D7CB   8  16   BEQ $07:D7D0      ; Z set means success. The loop back edge comes directly here.
07:D7CD   8  16   SEP #$10          ; Failure restores byte indices and returns without advancing the parent phase.
07:D7CF   8   8   RTL
```

### 00:DAE5

Find a free main actor slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8  16   REP #$30          ; Widen A and indices.
00:DAE7  16  16   LDX #$0D18
00:DAEA  16  16   LDA $0000,X       ; Test the first two bytes as one word.
00:DAED  16  16   BEQ $00:DAFF      ; A zero header goes to the common success return.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Advance by $40 bytes.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8
00:DAF8  16  16   BCC $00:DAEA      ; Check the fifteen records at $0D18 through $1098.
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; Signal exhaustion with A=1 and Z clear.
00:DAFE   8  16   RTL
```

### 00:DAFF

Return the address in word X with Z set.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP #$22 sets Z and restores byte A. The caller must claim the slot.
00:DB01   8  16   RTL
```

### 07:D7D0

Build each child and enter the route only on a complete pass.

```asm
; Source    M   X   Instruction       Interpretation
07:D7D0   8  16   INC $0000,X       ; Claim the low header byte.
07:D7D3   8  16   LDA #$2A
07:D7D5   8  16   STA $000A,X       ; Set main id $2A.
07:D7D8   8  16   LDA $34
07:D7DA   8  16   STA $000B,X       ; Store the current subtype.
07:D7DD   8  16   STZ $0001,X       ; Start its outer phase at zero.
07:D7E0   8  16   REP #$20
07:D7E2  16  16   STZ $0002,X       ; Clear both substate bytes.
07:D7E5  16  16   LDA $05
07:D7E7  16  16   STA $0005,X       ; Copy integer X.
07:D7EA  16  16   LDA $08
07:D7EC  16  16   STA $0008,X       ; Copy integer Y.
07:D7EF  16  16   TDC               ; TDC obtains the parent's low WRAM address.
07:D7F0  16  16   STA $0033,X       ; Store that word in the child's +$33.
07:D7F3  16  16   SEP #$20
07:D7F5   8  16   DEC $34
07:D7F7   8  16   BPL $07:D7C7      ; Repeat at the allocator for subtypes 6 through 0, skipping the reset to seven.
07:D7F9   8  16   REP #$20
07:D7FB  16  16   LDA #$0200
07:D7FE  16  16   STA $37           ; Set +$37 to $0200 after the last successful claim.
07:D800  16  16   SEP #$30          ; Restore byte widths.
07:D802   8   8   LDA #$02
07:D804   8   8   STA $01           ; Switch the parent to active processing.
07:D806   8   8   LDA $CB7D         ; Read the first command at $06:CB7D.
07:D809   8   8   STA $02           ; Set the route operation.
07:D80B   8   8   STZ $03           ; Clear its substate.
07:D80D   8   8   RTL
```

### 07:D80E

A nonpositive signed loss count branches to the exit before route processing.

```asm
; Source    M   X   Instruction       Interpretation
07:D80E   8   8   LDA $3F
07:D810   8   8   BEQ $07:D833      ; Zero goes to the shared exit signal writer.
07:D812   8   8   BMI $07:D833      ; A wrapped count with bit 7 set does so too.
```

### 07:D833

Signal all parts and prepare the body exit.

```asm
; Source    M   X   Instruction       Interpretation
07:D833   8   8   LDA #$01
07:D835   8   8   STA $1F5A         ; Set $1F5A to one, a nonzero but nonnegative value.
07:D838   8   8   LDA $02
07:D83A   8   8   CMP #$0A
07:D83C   8   8   BEQ $07:D843      ; Skip the companion flag for operation $0A.
07:D83E   8   8   LDA #$01
07:D840   8   8   STA $1F5B         ; Otherwise set $1F5B.
07:D843   8   8   LDA #$04
07:D845   8   8   STA $01           ; Switch to the exit handler.
07:D847   8   8   STZ $02           ; Reset its phase.
07:D849   8   8   RTL
```

### 07:DAA2

The later drop step changes the release condition.

```asm
; Source    M   X   Instruction       Interpretation
07:DAA2   8   8   JSR $DC0B         ; Attempt drops before changing the signal.
07:DAA5   8   8   SEP #$20          ; Ensure byte A.
07:DAA7   8   8   LDA #$FF
07:DAA9   8   8   STA $1F5A         ; Write $FF. Its sign bit allows the remaining pieces to retire.
```

### 03:90C5

Select initialization, active or exit logic for id $2A.

```asm
; Source    M   X   Instruction       Interpretation
03:90C5   8   8   LDX $01
03:90C7   8   8   JMP ($90CA,X)     ; Select by outer-state byte offset in bank $03.
```

### 03:90D0

Delay part setup while $0040 is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
03:90D0   8   8   LDA $0040
03:90D3   8   8   BEQ $03:90D6      ; Zero permits setup. The other path returns with state unchanged.
03:90D5   8   8   RTL
```

### 03:90D6

Use an eight-byte descriptor selected by subtype.

```asm
; Source    M   X   Instruction       Interpretation
03:90D6   8   8   JSL $00DA22       ; Install actor defaults, returning with byte A and indices.
03:90DA   8   8   LDA $11
03:90DC   8   8   ORA #$40
03:90DE   8   8   STA $11           ; Force bit $40 in live attributes.
03:90E0   8   8   STA $35           ; Save baseline attributes.
03:90E2   8   8   STZ $36
03:90E4   8   8   STZ $3C           ; Reset the detached-piece marker.
03:90E6   8   8   LDA $0B
03:90E8   8   8   ASL A
03:90E9   8   8   ASL A
03:90EA   8   8   ASL A             ; The third shift gives X=8*subtype, offsets $00..$38.
03:90EB   8   8   TAX
03:90EC   8   8   REP #$20
03:90EE  16   8   LDA $CC5A,X       ; Fetch the two-byte contact descriptor at $06:CC5A + X.
03:90F1  16   8   STA $20           ; Install it at +$20.
03:90F3  16   8   SEP #$20
03:90F5   8   8   STZ $28
03:90F7   8   8   LDA #$03
03:90F9   8   8   STA $26           ; Set +$26 to three.
03:90FB   8   8   STZ $30
03:90FD   8   8   LDA $CC5C,X
03:9100   8   8   STA $27           ; Set health from record byte two.
03:9102   8   8   LDA $CC5D,X
03:9105   8   8   STA $12           ; Set queue selector from byte three.
03:9107   8   8   LDA $CC60,X
03:910A   8   8   STA $02           ; Use byte six for the behavior byte offset.
03:910C   8   8   LDA $CC5E,X
03:910F   8   8   JSL $08C690       ; Request the initial animation selected by byte four.
03:9113   8   8   LDA $02
03:9115   8   8   CMP #$08
03:9117   8   8   BNE $03:912B      ; Only behavior $08, subtype one, installs the additional block.
03:9119   8   8   REP #$30
03:911B  16  16   PHB
03:911C  16  16   LDX #$CD10
03:911F  16  16   LDY #$08ED
03:9122  16  16   LDA #$000D
03:9125  16  16   MVN $06,$00       ; Copy 14 bytes from $06:CD10 to $00:08ED. MVN names destination then source in the encoded operands.
03:9128  16  16   PLB               ; Restore DBR.
03:9129  16  16   SEP #$30
03:912B   8   8   LDA #$02
03:912D   8   8   STA $01           ; Enter active state two.
03:912F   8   8   STZ $03           ; Clear its substate.
03:9131   8   8   RTL
```

### 03:9132

The encounter exit path bypasses normal attacks and damage.

```asm
; Source    M   X   Instruction       Interpretation
03:9132   8   8   LDA $1F5A
03:9135   8   8   BEQ $03:9160      ; Zero continues normal logic. Any nonzero value first schedules follow mode.
03:9137   8   8   LDA $02
03:9139   8   8   CMP #$08
03:913B   8   8   BNE $03:9155      ; Only behavior $08 needs the searchlight resets.
03:913D   8   8   JSR $963F         ; Clear the window state.
03:9140   8   8   JSR $9671         ; Update the parity-selected transfer buffers.
03:9143   8   8   LDA $1F5F
03:9146   8   8   STA $00CB         ; Restore the three saved color-control bytes at $CB..$CD.
03:9149   8   8   LDA $1F60
03:914C   8   8   STA $00CC
03:914F   8   8   LDA $1F61
03:9152   8   8   STA $00CD
03:9155   8   8   LDA $35
03:9157   8   8   TSB $11           ; Set saved bits in the live attributes.
03:9159   8   8   LDA #$04
03:915B   8   8   STA $30           ; Write four to +$30.
03:915D   8   8   STA $01           ; Select state four and return without running it this update.
03:915F   8   8   RTL
```

### 03:9160

On an active update, follow the body, run the behavior, then test damage.

```asm
; Source    M   X   Instruction       Interpretation
03:9160   8   8   JSR $9487         ; Snap integer position to the parent.
03:9163   8   8   LDA $35
03:9165   8   8   TSB $11
03:9167   8   8   LDX $02
03:9169   8   8   JSR ($91A7,X)     ; Dispatch using the behavior offset from the part descriptor.
03:916C   8   8   SEP #$30          ; Restore byte widths before collision processing.
03:916E   8   8   STZ $28
03:9170   8   8   LDA $1F5C
03:9173   8   8   BNE $03:9179      ; When $1F5C is nonzero leave +$28 cleared.
03:9175   8   8   LDA #$02
03:9177   8   8   STA $28           ; Otherwise select value two.
03:9179   8   8   JSL $08D79A       ; Call the damage service. The no-hit path returns byte widths at $08:D7D0.
03:917D   8   8   BEQ $03:9188      ; Zero skips both the break and attribute mask.
03:917F   8   8   BPL $03:9184      ; A positive result only reaches the attribute mask.
03:9181   8   8   JSR $96F4         ; A negative result invokes the part-loss routine.
03:9184   8   8   LDA #$0E
03:9186   8   8   TRB $11           ; Clear bits $0E of attributes on either nonzero result.
03:9188   8   8   JSL $08D752       ; Continue into contact processing even after the part-loss call.
03:918C   8   8   JSL $08C673       ; Tick the animation before checking display eligibility.
03:9190   8   8   REP #$10
03:9192   8  16   LDX $33           ; Read the parent link as a word.
03:9194   8  16   LDA $000B,X
03:9197   8  16   SEP #$10
03:9199   8   8   BEQ $03:91A3      ; A zero parent +$0B takes the display path directly.
03:919B   8   8   LDA $09CC
03:919E   8   8   BIT #$01
03:91A0   8   8   BEQ $03:91A3      ; Otherwise allow only even logic ticks.
03:91A2   8   8   RTL
```

### 03:91A3

Submit eligible active parts.

```asm
; Source    M   X   Instruction       Interpretation
03:91A3   8   8   JML $00D834       ; Tail-call the wide camera gate.
```

### 03:946B

State four copies the parent position before deciding whether to retire.

```asm
; Source    M   X   Instruction       Interpretation
03:946B   8   8   JSR $9487         ; Follow the parent even on the retirement update.
03:946E   8   8   LDA $3C
03:9470   8   8   BNE $03:9483      ; The detached marker bypasses the encounter flag and blink test.
03:9472   8   8   LDA $1F5A
03:9475   8   8   BMI $03:9483      ; A negative shared signal retires any remaining piece.
03:9477   8   8   LDA $09CC
03:947A   8   8   BIT #$01
03:947C   8   8   BEQ $03:9482      ; Even ticks return without a display call.
03:947E   8   8   JML $00D834       ; Odd ticks use the wide camera gate.
```

### 03:9482

Skip presentation.

```asm
; Source    M   X   Instruction       Interpretation
03:9482   8   8   RTL               ; Return with the linked part still allocated.
```

### 03:9483

Release an exiting piece.

```asm
; Source    M   X   Instruction       Interpretation
03:9483   8   8   JML $00DB5C       ; Clear the part header through the common release helper.
```

### 03:9487

Read integer coordinates through the parent's slot word.

```asm
; Source    M   X   Instruction       Interpretation
03:9487   8   8   REP #$30
03:9489  16  16   LDX $33           ; Read the link from +$33 with word X.
03:948B  16  16   LDA $0005,X
03:948E  16  16   STA $05           ; Copy integer X only.
03:9490  16  16   LDA $0008,X
03:9493  16  16   STA $08           ; Copy integer Y only.
03:9495  16  16   SEP #$30          ; Return to byte widths.
03:9497   8   8   RTS
```

### 03:96F4

Decrement the parent, request the offset explosion, then consult the broken pose.

```asm
; Source    M   X   Instruction       Interpretation
03:96F4   8   8   REP #$10
03:96F6   8  16   LDX $33           ; Address the body through the part's link word.
03:96F8   8  16   DEC $003F,X       ; Decrement the parent's +$3F in byte mode. There is no saturating check.
03:96FB   8  16   REP #$20
03:96FD  16  16   SEP #$10
03:96FF  16   8   LDA $0B
03:9701  16   8   ASL A
03:9702  16   8   ASL A
03:9703  16   8   AND #$00FF        ; Select a four-byte displacement record with (subtype * 4) AND $FF.
03:9706  16   8   TAX
03:9707  16   8   LDA $05
03:9709  16   8   STA $38           ; Back up integer X.
03:970B  16   8   CLC
03:970C  16   8   ADC $CCF0,X       ; Add a signed X offset at $06:CCF0 + 4*subtype.
03:970F  16   8   STA $05
03:9711  16   8   LDA $08
03:9713  16   8   STA $3A           ; Back up integer Y.
03:9715  16   8   CLC
03:9716  16   8   ADC $CCF2,X       ; Add the signed Y offset at the next word.
03:9719  16   8   STA $08
03:971B  16   8   SEP #$20
03:971D   8   8   JSL $08E0F0       ; Request the first effect using the displaced coordinates.
03:9721   8   8   REP #$20
03:9723  16   8   LDA $38
03:9725  16   8   STA $05           ; Restore integer X even after failed allocation.
03:9727  16   8   LDA $3A
03:9729  16   8   STA $08           ; Restore integer Y before any separate debris request.
03:972B  16   8   SEP #$20
03:972D   8   8   LDA $0B
03:972F   8   8   ASL A
03:9730   8   8   ASL A
03:9731   8   8   ASL A             ; Compute 8*subtype for the original part descriptor.
03:9732   8   8   TAX
03:9733   8   8   LDA $CC5F,X       ; Read replacement selector byte five.
03:9736   8   8   BMI $03:973D      ; Only subtypes 5..7 have bit 7 set ($FF). They take the detached path.
03:9738   8   8   JSL $08C690       ; Subtypes 0..4 instead request broken poses 1, 3, 5, 7 and 9.
03:973C   8   8   RTS
```

### 08:E0F0

Save the temporary coordinates for the primary effect.

```asm
; Source    M   X   Instruction       Interpretation
08:E0F0   8   8   PHP               ; Save entry status for both allocation outcomes.
08:E0F1   8   8   LDA #$23
08:E0F3   8   8   JSL $00851E       ; Issue the common command request before checking the pool.
08:E0F7   8   8   REP #$20
08:E0F9  16   8   LDA $05
08:E0FB  16   8   STA $0000         ; Stage displaced X.
08:E0FE  16   8   LDA $08
08:E100  16   8   STA $0002         ; Stage displaced Y.
08:E103  16   8   LDA #$0508
08:E106  16   8   STA $0004         ; Stage bytes $08 and $05 for the effect.
08:E109  16   8   BRA $08:E0BF      ; Continue at the common scene allocator wrapper.
```

### 08:E0BF

The primary effect takes a scene slot before detached debris gets a chance.

```asm
; Source    M   X   Instruction       Interpretation
08:E0BF  16   8   REP #$10
08:E0C1  16  16   SEP #$20
08:E0C3   8  16   JSL $00DA97       ; Try the same allocator later used by the detached branch.
08:E0C7   8  16   BNE $08:E0EE      ; A full pool skips all writes to the slot.
08:E0C9   8  16   INC $0000,X       ; Claim the slot.
08:E0CC   8  16   LDA #$02
08:E0CE   8  16   STA $000A,X       ; Install scene id two.
08:E0D1   8  16   LDA $0004
08:E0D4   8  16   STA $0016,X       ; Set +$16 from staged byte $08.
08:E0D7   8  16   LDA $0005
08:E0DA   8  16   STA $000B,X       ; Set +$0B from staged byte $05.
08:E0DD   8  16   STZ $0018,X
08:E0E0   8  16   REP #$20
08:E0E2  16  16   LDA $0000
08:E0E5  16  16   STA $0005,X       ; Copy the staged X word.
08:E0E8  16  16   LDA $0002
08:E0EB  16  16   STA $0008,X       ; Copy the staged Y word.
08:E0EE  16  16   PLP               ; Restore the status saved at $08:E0F0.
```

### 08:E0EF

Return to the part-loss caller.

```asm
; Source    M   X   Instruction       Interpretation
08:E0EF   8   8   RTL               ; The status restored from this caller selects byte A and indices.
```

### 03:973D

Subtypes 5..7 try a second allocation with inherited motion.

```asm
; Source    M   X   Instruction       Interpretation
03:973D   8   8   INC $3C           ; Mark this source part for retirement before asking for another slot.
03:973F   8   8   REP #$10
03:9741   8  16   JSL $00DA97       ; Try the scene pool again after the explosion.
03:9745   8  16   BNE $03:9789      ; On failure skip initialization but still change the source state.
03:9747   8  16   INC $0000,X       ; Claim the low header byte.
03:974A   8  16   LDA #$2B
03:974C   8  16   STA $000A,X       ; Set scene id $2B.
03:974F   8  16   LDA $0B
03:9751   8  16   CLC
03:9752   8  16   ADC #$5F          ; Add $5F to the original subtype.
03:9754   8  16   STA $000B,X       ; Store $64, $65 or $66.
03:9757   8  16   STZ $0001,X       ; Reset scene state.
03:975A   8  16   LDA $11
03:975C   8  16   AND #$F1
03:975E   8  16   STA $0011,X       ; Copy source attributes without palette bits $0E.
03:9761   8  16   STZ $001F,X       ; Set horizontal velocity decrement to zero.
03:9764   8  16   LDA #$08
03:9766   8  16   STA $001E,X       ; Set vertical velocity decrement to eight subpixels per update.
03:9769   8  16   REP #$20
03:976B  16  16   STZ $000C,X       ; Disable the optional Y threshold with a zero word.
03:976E  16  16   LDA $05
03:9770  16  16   STA $0005,X       ; Copy restored X, without the explosion offset.
03:9773  16  16   LDA $08
03:9775  16  16   STA $0008,X       ; Copy restored Y.
03:9778  16  16   LDY $33           ; Use Y for the link to the body, not the source piece.
03:977A  16  16   LDA $001A,Y
03:977D  16  16   STA $001A,X       ; Copy the body's horizontal velocity word.
03:9780  16  16   LDA $001C,Y
03:9783  16  16   STA $001C,X       ; Copy the body's vertical velocity word.
03:9786  16  16   STZ $0002,X       ; Clear two local state bytes.
03:9789  16  16   SEP #$30          ; Both outcomes restore byte widths.
03:978B   8   8   LDA #$04
03:978D   8   8   STA $01           ; Set source state four. Return to the remainder of the active update.
03:978F   8   8   RTS
```

### 00:DA97

Search the scene pool in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8  16   REP #$30          ; Widen A and indices.
00:DA99  16  16   LDX #$1818
00:DA9C  16  16   LDA $0000,X       ; Require a zero header word.
00:DA9F  16  16   BEQ $00:DAFF      ; Success uses the same Z-set return as the main allocator.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Stride $20 bytes.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Forty candidates from $1818 to $1CF8 inclusive.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Report failure with Z clear.
00:DAB0   8  16   RTL
```

### 80:D008

Find the separate scene handler for debris.

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818
80:D00D  16   8   TCD               ; Install the scene slot direct page.
80:D00E  16   8   SEP #$30          ; Reset A and indices to byte mode.
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip a zero status.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E           ; Clear display bit 7.
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A             ; Double the scene id.
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Use the scene table at $F653.
80:D01F   8   8   REP #$21
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020        ; Step $20 bytes.
80:D025  16   8   CMP #$1D18
80:D028  16   8   BCC $80:D00D      ; Stop below the type 2 pool at $1D18.
80:D02A  16   8   SEP #$30
80:D02C   8   8   RTS
```

### 80:F7AE

Debris bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F7AE   8   8   JSL $01F068       ; Call the shared scene handler.
80:F7B2   8   8   RTS
```

### 01:F068

Scene startup or motion.

```asm
; Source    M   X   Instruction       Interpretation
01:F068   8   8   LDA $01
01:F06A   8   8   BEQ $01:F06F      ; Zero state enters initialization.
01:F06C   8   8   JMP $F0F1         ; Subsequent calls jump to the motion path.
```

### 01:F06F

Read a four-byte descriptor and bypass random motion for Sea Canthller.

```asm
; Source    M   X   Instruction       Interpretation
01:F06F   8   8   INC $01           ; Set state one.
01:F071   8   8   REP #$20
01:F073  16   8   LDA #$EB38
01:F076  16   8   LDX $0A
01:F078  16   8   CPX #$37
01:F07A  16   8   BNE $01:F07F      ; Id $2B keeps $EB38. The alternate base is only for $37.
01:F07C  16   8   LDA #$ED34
01:F07F  16   8   STA $0E           ; Build the indirect table pointer in +$0E.
01:F081  16   8   REP #$10
01:F083  16  16   LDA $0B
01:F085  16  16   AND #$007F        ; Use the low seven subtype bits.
01:F088  16  16   ASL A
01:F089  16  16   ASL A
01:F08A  16  16   TAY               ; Y is four times the masked index.
01:F08B  16  16   SEP #$20
01:F08D   8  16   LDA #$00
01:F08F   8  16   XBA               ; Zero the high accumulator byte before transferring a byte index to word X.
01:F090   8  16   LDA ($0E),Y       ; Read descriptor byte zero through the DBR-relative pointer.
01:F092   8  16   TAX
01:F093   8  16   LDA $7F8200,X
01:F097   8  16   STA $18           ; Set the tile binding from the indexed map.
01:F099   8  16   LDA $11
01:F09B   8  16   BIT #$0E
01:F09D   8  16   BNE $01:F0AB      ; Nonzero palette bits bypass defaults. The producer cleared these bits.
01:F09F   8  16   AND #$70
01:F0A1   8  16   STA $11
01:F0A3   8  16   LDA $7F8300,X
01:F0A7   8  16   AND #$0F
01:F0A9   8  16   TSB $11           ; Merge the low attribute nibble from the mapping.
01:F0AB   8  16   INY
01:F0AC   8  16   INY
01:F0AD   8  16   INY
01:F0AE   8  16   LDA ($0E),Y       ; Read descriptor byte three.
01:F0B0   8  16   STA $12           ; Set the display queue selector.
01:F0B2   8  16   DEY
01:F0B3   8  16   DEY
01:F0B4   8  16   LDA ($0E),Y       ; Read descriptor byte one.
01:F0B6   8  16   STA $16           ; Install the assembly selector.
01:F0B8   8  16   STZ $10           ; Zero the local parity clock.
01:F0BA   8  16   REP #$20
01:F0BC  16  16   BIT $0A           ; BIT in word mode uses bit 15 of the word at +$0A. This is bit 7 of subtype +$0B.
01:F0BE  16  16   BPL $01:F0DF      ; All three subtypes are below $80. Jump over the alternate acceleration and randomized velocities, preserving the inherited values.
```

### 01:F0DF

Replace the spent subtype with a display-phase selector.

```asm
; Source    M   X   Instruction       Interpretation
01:F0DF  16  16   TDC
01:F0E0  16  16   SEC
01:F0E1  16  16   SBC #$1818        ; Subtract the scene pool base from D.
01:F0E4  16  16   SEP #$20
01:F0E6   8  16   AND #$20          ; Bit $20 distinguishes adjacent $20-byte slots.
01:F0E8   8  16   STA $0B           ; Save zero for an even slot or $20 for an odd slot, replacing the original subtype.
01:F0EA   8  16   INY
01:F0EB   8  16   LDA ($0E),Y       ; Fetch byte two with Y still selecting the original descriptor.
01:F0ED   8  16   JML $08C690       ; Tail-call animation setup. No movement or display submission in this initialization path.
```

### 01:F0F1

The producer disables the optional threshold handling.

```asm
; Source    M   X   Instruction       Interpretation
01:F0F1   8   8   REP #$20
01:F0F3  16   8   LDA $0C           ; Read the threshold word set to zero by the detached branch.
01:F0F5  16   8   BEQ $01:F108      ; Zero branches directly to the update counter, bypassing the generic bounce.
```

### 01:F108

Check bounds before moving.

```asm
; Source    M   X   Instruction       Interpretation
01:F108  16   8   SEP #$20
01:F10A   8   8   INC $10           ; Advance local counter +$10.
01:F10C   8   8   JSL $00D813       ; Use the carry-only camera test on the pre-motion position.
01:F110   8   8   BCC $01:F11F      ; Carry clear permits movement.
01:F112   8   8   LDA $0A
01:F114   8   8   CMP #$08
01:F116   8   8   BNE $01:F11B      ; On rejection id $2B branches to removal, skipping the id $08 counter adjustment.
```

### 01:F11B

Release rejected debris.

```asm
; Source    M   X   Instruction       Interpretation
01:F11B   8   8   JML $00DB5C       ; Clear the current scene record's header.
```

### 01:F11F

Advance motion and animation even on updates without presentation.

```asm
; Source    M   X   Instruction       Interpretation
01:F11F   8   8   JSL $00D919       ; Subtract the two byte decrements from their velocity words and integrate the result.
01:F123   8   8   JSL $08C673       ; Advance animation before the display test.
01:F127   8   8   LDA $10
01:F129   8   8   LSR A             ; Shift local counter bit zero into carry.
01:F12A   8   8   LDX $0B
01:F12C   8   8   BEQ $01:F132      ; Even-numbered slots use the other carry test.
01:F12E   8   8   BCS $01:F138      ; Odd slots skip odd counter values.
01:F130   8   8   BRA $01:F134      ; Odd slots submit on even values.
```

### 01:F132

Submit the other parity.

```asm
; Source    M   X   Instruction       Interpretation
01:F132   8   8   BCC $01:F138      ; Even slots skip even counter values.
01:F134   8   8   JML $00D859       ; Eligible parity still has to pass the narrow camera gate and queue capacity check.
```

### 01:F138

Return on skipped display parity.

```asm
; Source    M   X   Instruction       Interpretation
01:F138   8   8   RTL               ; Motion and animation already advanced.
```

### 00:D919

Preserve horizontal velocity and apply gravity for this caller.

```asm
; Source    M   X   Instruction       Interpretation
00:D919   8   8   PHP               ; Save P before widening A.
00:D91A   8   8   REP #$20
00:D91C  16   8   SEC
00:D91D  16   8   LDA $1E
00:D91F  16   8   AND #$00FF        ; Zero-extend +$1E.
00:D922  16   8   SBC $1C
00:D924  16   8   EOR #$FFFF
00:D927  16   8   INC A
00:D928  16   8   STA $1C           ; Negating (decrement minus velocity) stores vertical velocity minus eight modulo 65536.
00:D92A  16   8   SEC
00:D92B  16   8   LDA $1F
00:D92D  16   8   AND #$00FF        ; Zero-extend +$1F.
00:D930  16   8   SBC $1A
00:D932  16   8   EOR #$FFFF
00:D935  16   8   INC A
00:D936  16   8   STA $1A           ; Same identity with zero decrement preserves horizontal velocity.
00:D938  16   8   BRA $00:D9B0      ; Continue at the shared position integrator.
```

### 00:D9B0

Integrate signed velocities in 16.8 positions.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B0  16   8   REP #$21          ; Word A and clear carry for X.
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; Write the low position word after adding horizontal velocity.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1      ; Use the sign of velocity high byte for extension.
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06           ; Apply sign extension and carry to the top X byte.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract vertical velocity, so positive values move upward.
00:D9CC  16   8   STA $07           ; Store the low Y position word.
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA      ; A negative vertical speed requires a $FF extension byte.
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09           ; Write the high Y byte after accounting for borrow.
00:D9E1   8   8   PLP               ; Restore the original P.
```

### 00:D9E2

Return to debris motion.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; The caller resumes in byte mode.
```

## Sources

- `docs/enemies/native/review/X2-SeaCanthller.md`
- `docs/enemies/native/sea-canthller-source.json`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-sea-canthller.md`
- `XSharp.Enemies.X2/Enemies/Functional/SeaCanthller.cs`
- `XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerPart.cs`
- `XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerRoute.cs`
- `XSharp.Tests/X2SeaCanthllerReviewTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/03.xlevel`

## Open questions

- SeaCanthllerEncounter.Advance checks global room for eight entities before entering its creation loop. Native startup returns as soon as a single slot request fails, with no rollback or saved resume index. How often a partial retry can occur in stage 03 depends on the scheduler and prior occupancy.
- SeaCanthllerPart.OnBreak requests an explosion and kills the part immediately for a negative replacement selector. No separate inherited-velocity debris request appears in that method. Native code attempts $2B and switches the source part to a retirement state even if this second request fails. Native loss decrements a byte unconditionally, while SeaCanthller.LosePart guards at zero.
- Only the linked-part exit and ordinary debris paths are traced here. Searchlight window generation, weapon contact internals, exact intra-frame scheduling, actual pool pressure and displayed pixels were not measured. The boot DBR setting was checked statically, not sampled at runtime.
