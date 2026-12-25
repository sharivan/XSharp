# X1 — Planty state transitions, Iworm allocation and debris order

The X1 USA 1.0 image (SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1) matches the recorded Planty controller digest. Common actor $06 dispatches through $80:F9E5 to $81:C241. Its four behavior states distinguish an opening body marker from the closing debris marker. The production state attempts a child before the exit proximity check. A successful request places projectile $05 at the integer parent X and six pixels above its integer Y, then stores the parent slot address. A failed request still proceeds to the exit test and animation advance. Planty.cs instead gates allocation on a global entity count and copies the full Origin. The ROM searches eight projectile slots and writes only the two integer coordinate words in this routine. Debris uses a separate 31-slot pool with a three-entry reverse-order loop. Package X1/02 lists four type 3 records for ID $06 at (368,711), (674,695), (3752,631), (4048,647).

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Planty slot at D | +$00 | 1 | Nonzero status admits an actor to the ordinary pass. Each common actor slot is 64 bytes. | `80:D508`, `80:D50A`, `80:D512` |
| Planty slot at D | +$01 | 1 | Lifecycle offset in bytes. Values 0, 2 and 4 select initialization, active update and release. | `81:C241`, `81:C255`, `81:C28B`, `81:C2AF` |
| Planty slot at D | +$02 | 1 | Behavior offset in bytes. Values 0, 2, 4 and 6 select hidden, opening, production and closing. | `81:C28E`, `81:C2ED`, `81:C305`, `81:C35F`, `81:C379` |
| Planty slot at D | +$03 | 1 | Entry latch. Each transition clears it so the next dispatch initializes its state and returns before continuation work. | `81:C2D5`, `81:C2EF`, `81:C307`, `81:C331`, `81:C361`, `81:C37B` |
| Planty slot at D | +$05 | 2 | Integer X, tested against the player and copied to the child. Previous integer X is stored at +$22. | `80:D548`, `80:D54A`, `81:C26E`, `81:C341`, `81:C3AA` |
| Planty slot at D | +$08 | 2 | Integer Y. Previous integer Y is stored at +$24. | `80:D54C`, `80:D54E`, `81:C3AF`, `81:C3E3` |
| Planty slot at D | +$0A | 1 | Common actor ID. The dispatcher doubles the value, so $06 indexes $80:F8FF. | `80:D556`, `80:D558`, `80:D55A` |
| Planty slot at D | +$0E | 1 | Visibility and interaction byte. Bit 7 is cleared on dispatch and the visibility helper refreshes the value before shared contacts. | `80:D554`, `81:C293` |
| Planty slot at D | +$0F | 1 | Script flags. Mask $80 is the completion test, $02 selects the emergence or closing marker, and $01 requests a child in production. | `81:C2FF`, `81:C30A`, `81:C34B`, `81:C34D`, `81:C354`, `81:C375`, `81:C37E` |
| Planty slot at D | +$11 | 1 | Live attribute byte. The wrapper keeps its low six bits and merges the direction latch. | `81:C246`, `81:C24C`, `81:C29B`, `81:C2A5` |
| Planty slot at D | +$12 | 1 | Visibility queue selector initialized to four, consumed by the shared visibility routine. | `81:C263`, `81:C276` |
| Planty slot at D | +$18 | 1 | Parent byte copied as-is to the same offset in both the projectile and debris records. | `81:C3A3`, `81:C3A5`, `81:C3D4`, `81:C3D6` |
| Planty slot at D | +$20 | 2 | Current data-bank-relative body pointer. Hidden entry installs zero and opening mask $02 installs $C5E3. The temporary proximity pointer is restored after testing. | `81:C2D7`, `81:C2D9`, `81:C313`, `81:C409`, `81:C40F`, `81:C423` |
| Planty slot at D | +$26 | 1 | Contact damage initialized to 3 even before body activation. | `81:C25F` |
| Planty slot at D | +$27 | 1 | Health initialized to 2. Mask $7F determines survival on the nonzero interaction branch. | `81:C25B`, `81:C2A7`, `81:C2A9` |
| Planty slot at D | +$30 | 1 | Shot gate. Hidden entry increments the byte and a positive proximity check clears it. | `81:C2DB`, `81:C2E9`, `81:C29D` |
| Planty slot at D | +$33 | 1 | Direction latch. Zero for player X below Planty X, otherwise $40. Initial direction and production use the same comparison. | `81:C274`, `81:C347`, `81:C24A` |
| Projectile slot $1428 + 64i, i = 0..7 | +$00 | 2 | The allocator requires both status and phase zero. On success the producer increments only status. | `82:835D`, `81:C39B` |
| Projectile slot at X | +$05 | 2 | Child integer X, copied directly. | `81:C3AC` |
| Projectile slot at X | +$08 | 2 | Child integer Y, parent Y minus six pixels. | `81:C3B2`, `81:C3B5` |
| Projectile slot at X | +$0A | 1 | Projectile selector $05, distinct from parent common actor selector $06. | `81:C3A0` |
| Projectile slot at X | +$3A | 2 | Parent direct-page address taken from D, without any separate generation field stored by this producer. | `81:C3B8`, `81:C3B9` |
| Effect slot $1928 + 32i, i = 0..30 | +$00 | 2 | Free requires a zero status and phase word. A successful request increments only the low byte. | `82:82D8`, `81:C3CC` |
| Effect slot at X | +$0A | 1 | Effect selector one for all three fragments. | `81:C3D1` |
| Effect slot at X | +$1A | 4 | Two raw motion words copied without integration from the paired table. Both are initialized on every successful allocation. | `81:C3F3`, `81:C3F9` |
| Low WRAM | $0000 | 2 | Absolute scratch word holding the upward fragment displacement. This is distinct from the slot status at direct-page +$00. | `81:C2BB`, `81:C2BE`, `81:C31F`, `81:C322`, `81:C382`, `81:C385`, `81:C3EA` |
| DBR $86 | $C5E3 | 4 | Body descriptor has signed center (-1,-5) and unsigned radii (6,12) before mirroring. | `81:C310`, `81:C313` |
| DBR $86 | $C5E7 | 4 | Proximity descriptor has center (0,-31) and radii (59,44) in pixels. | `81:C40C`, `81:C40F` |
| DBR $86 | $C5EF | 12 | Three signed X,Y word pairs at four-byte stride. Allocation order Y = 8, 4, 0 gives (8,-4), (4,0), (-8,-3) pixels before subtracting the caller adjustment. | `81:C3C3`, `81:C3DD`, `81:C3E6`, `81:C402` |
| DBR $86 | $C5FB | 12 | Three motion-word pairs at four-byte stride. In allocation order the raw signed values are (16,128), (8,64), (-32,96). No conversion to per-frame velocity is assumed. | `81:C3F0`, `81:C3F6`, `81:C402` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Ordinary common actor dispatch. |
| `80:F8FF` | `E5 F9` | `80` | `80:F9E5` | `80:D55A` | Common actor $06 word at $F8F3 + 2 times 6 in program bank $80. |
| `80:F9E6` | `41 C2 81` | encoded | `81:C241` | `80:F9E5` | Planty long-call target. |
| `81:C24F` | `55 C2` | `81` | `81:C255` | `81:C243` | Lifecycle offset zero initializes Planty. |
| `81:C251` | `83 C2` | `81` | `81:C283` | `81:C243` | Lifecycle offset two updates Planty. |
| `81:C253` | `90 C3` | `81` | `81:C390` | `81:C243` | Lifecycle offset four releases the slot. |
| `81:C256` | `7D 82 82` | encoded | `82:827D` | `81:C255` | Shared initialization selects lifecycle 2. |
| `81:C284` | `6E 80 82` | encoded | `82:806E` | `81:C283` | Offscreen test before behavior. |
| `81:C2C9` | `D1 C2` | `81` | `81:C2D1` | `81:C290` | Behavior offset zero hides and checks proximity. |
| `81:C2CB` | `F2 C2` | `81` | `81:C2F2` | `81:C290` | Behavior offset two opens. |
| `81:C2CD` | `2D C3` | `81` | `81:C32D` | `81:C290` | Behavior offset four produces Iworm. |
| `81:C2CF` | `68 C3` | `81` | `81:C368` | `81:C290` | Behavior offset six closes. |
| `81:C294` | `B4 80 82` | encoded | `82:80B4` | `81:C293` | Shared visibility update after behavior. |
| `81:C29E` | `43 9B 84` | encoded | `84:9B43` | `81:C29D` | Player projectile interaction. |
| `81:C2C2` | `C1 C3` | `81` | `81:C3C1` | `81:C2C1` | Tail jump for defeat debris. |
| `81:C2C5` | `03 9B 84` | encoded | `84:9B03` | `81:C2C4` | Shared player interaction. |
| `81:C2E5` | `07 C4` | `81` | `81:C407` | `81:C2E4` | Opening proximity check. |
| `81:C326` | `C1 C3` | `81` | `81:C3C1` | `81:C325` | Opening debris with upward adjustment. |
| `81:C352` | `95 C3` | `81` | `81:C395` | `81:C351` | Production marker calls the child request. |
| `81:C359` | `07 C4` | `81` | `81:C407` | `81:C358` | Production exit proximity check. |
| `81:C389` | `C1 C3` | `81` | `81:C3C1` | `81:C388` | Closing debris without upward adjustment. |
| `81:C391` | `87 83 82` | encoded | `82:8387` | `81:C390` | Common retirement. |
| `81:C396` | `58 83 82` | encoded | `82:8358` | `81:C395` | Eight-slot projectile allocator. |
| `81:C3C7` | `D3 82 82` | encoded | `82:82D3` | `81:C3C6` | Separate 31-slot debris allocator. |
| `81:C415` | `0E 9C 84` | encoded | `84:9C0E` | `81:C414` | Overlap helper with player record at $0BA8. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F9E5

Common enemy $06 long-call veneer in the bank $80 dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
80:F9E5   8   8   JSL $81C241       ; The actor direct page survives the long call. The wrapper selects the lifecycle phase.
80:F9E9   8   8   RTS               ; Return through the dispatcher stack. RTS does not depend on the returned index width.
```

### 81:C241

Three lifecycle handlers share a facing update after the indexed call.

```asm
; Source    M   X   Instruction       Interpretation
81:C241   8   8   LDX $01           ; Use the even phase byte as an unscaled byte offset.
81:C243   8   8   JSR ($C24F,X)     ; The three words at $81:C24F select initialization, update and release. No local range check.
81:C246   8   8   LDA $11
81:C248   8   8   AND #$3F          ; Discard the top two bits of the current attribute byte.
81:C24A   8   8   ORA $33           ; Merge the facing value retained in +$33.
81:C24C   8   8   STA $11           ; Write the recombined byte on return from any phase. These operations are independent of returned index width.
81:C24E   8   8   RTL
```

### 81:C255

Initialize the actor and choose facing from the unsigned integer X comparison.

```asm
; Source    M   X   Instruction       Interpretation
81:C255   8   8   JSL $82827D       ; The common initializer sets lifecycle +$01 to 2 and clears +$30 and the three motion words.
81:C259   8   8   LDA #$02
81:C25B   8   8   STA $27           ; Initial health is two.
81:C25D   8   8   LDA #$03
81:C25F   8   8   STA $26           ; Store the contact damage value three. Exposure also depends on body presence.
81:C261   8   8   LDA #$04
81:C263   8   8   STA $12           ; Initialize +$12 to four.
81:C265   8   8   STZ $2F           ; Clear the local byte at +$2F.
81:C267   8   8   REP #$20
81:C269  16   8   LDX #$00
81:C26B  16   8   LDA $0BAD
81:C26E  16   8   CMP $05           ; Compare player integer X against Planty X without a signed conversion.
81:C270  16   8   BCC $81:C274      ; A smaller unsigned player X keeps zero. Equality selects $40.
81:C272  16   8   LDX #$40
81:C274  16   8   STX $33           ; Latch the facing value before visibility processing.
81:C276  16   8   JSL $8280B4       ; Refresh the shared actor state.
81:C27A  16   8   SEP #$20
81:C27C   8   8   LDA #$00
81:C27E   8   8   JSL $848F07       ; Initialize selector zero before the first active dispatch.
81:C282   8   8   RTS
```

### 81:C283

Viewport retirement is checked before any behavior, child or contact work.

```asm
; Source    M   X   Instruction       Interpretation
81:C283   8   8   JSL $82806E       ; The helper returns carry set outside the padded camera rectangle.
81:C287   8   8   BCC $81:C28E      ; Carry clear enters behavior dispatch.
81:C289   8   8   LDA #$04
81:C28B   8   8   STA $01           ; Write lifecycle 4 and return. This path skips the defeat debris request.
81:C28D   8   8   RTS
```

### 81:C28E

Run behavior, then process shared interaction results. The zero-health branch ends in a debris tail jump.

```asm
; Source    M   X   Instruction       Interpretation
81:C28E   8   8   LDX $02           ; Use +$02 as the byte offset 0, 2, 4 or 6.
81:C290   8   8   JSR ($C2C9,X)     ; Dispatch to hidden, opening, production or closing.
81:C293   8   8   JSL $8280B4       ; Refresh visibility after behavior. $82:80B4 clears +$0E outside a tighter rectangle or stores $81 on its accepted path. Some behavior calls leave wide indexes, which do not alter this JSL.
81:C297   8   8   LDA $7F8304       ; Read the live attribute byte from bank $7F.
81:C29B   8   8   STA $11           ; The outer wrapper will merge the saved facing after this phase returns.
81:C29D   8   8   JSL $849B43       ; Shared projectile interaction tests the low health bits, +$30 and +$0E before scanning player shots.
81:C2A1   8   8   BEQ $81:C2C4      ; Zero skips the attribute reset and defeat branch.
81:C2A3   8   8   LDA #$0E
81:C2A5   8   8   TRB $11           ; Clear bits 1 through 3 of +$11.
81:C2A7   8   8   LDA $27
81:C2A9   8   8   AND #$7F          ; Only the low seven health bits participate in the defeat decision.
81:C2AB   8   8   BNE $81:C2C4      ; Nonzero health joins the normal contact path.
81:C2AD   8   8   LDA #$04
81:C2AF   8   8   STA $01           ; Select lifecycle 4 for later cleanup.
81:C2B1   8   8   LDA #$00
81:C2B3   8   8   JSL $84A37F       ; Call the first defeat helper with A = 0.
81:C2B7   8   8   JSL $84A4AB       ; Call the second defeat helper before resetting the offset.
81:C2BB   8   8   STZ $0000         ; Clear the low byte of the debris Y adjustment.
81:C2BE   8   8   STZ $0001         ; Clear its high byte.
81:C2C1   8   8   JMP $C3C1         ; Tail jump to the same fragment producer used by the opening and closing markers.
```

### 81:C2C4

Normal return from shared interactions.

```asm
; Source    M   X   Instruction       Interpretation
81:C2C4   8   8   JSL $849B03       ; Invoke the shared player interaction path after behavior and shot processing.
81:C2C8   8   8   RTS
```

### 81:C2D1

Hidden entry clears the physical body and returns immediately.

```asm
; Source    M   X   Instruction       Interpretation
81:C2D1   8   8   LDX $03
81:C2D3   8   8   BNE $81:C2E4      ; An entered state proceeds directly to the proximity test.
81:C2D5   8   8   INC $03           ; Latch the first hidden update.
81:C2D7   8   8   STZ $20           ; Clear the body pointer low byte.
81:C2D9   8   8   STZ $21           ; Clear its high byte.
81:C2DB   8   8   INC $30           ; Increment the shot-inhibition byte tested by $84:9B4D.
81:C2DD   8   8   LDA #$00
81:C2DF   8   8   JSL $848F07       ; Initialize selector zero. The first proximity test occurs on a later visit.
81:C2E3   8   8   RTS
```

### 81:C2E4

Hidden continuation.

```asm
; Source    M   X   Instruction       Interpretation
81:C2E4   8   8   JSR $C407         ; Test the temporary proximity descriptor against the player.
81:C2E7   8   8   BEQ $81:C2F1      ; No overlap leaves the state unchanged.
81:C2E9   8   8   STZ $30           ; Clear shot inhibition before the physical body is installed.
81:C2EB   8   8   LDA #$02
81:C2ED   8   8   STA $02           ; Select opening.
81:C2EF   8   8   STZ $03           ; Request the opening entry action next time.
81:C2F1   8   8   RTS
```

### 81:C2F2

Opening entry.

```asm
; Source    M   X   Instruction       Interpretation
81:C2F2   8   8   LDX $03
81:C2F4   8   8   BNE $81:C2FF      ; Entered opening updates read the control flags.
81:C2F6   8   8   INC $03           ; Latch entry.
81:C2F8   8   8   LDA #$00
81:C2FA   8   8   JSL $848F07       ; Restart selector zero and return without advancing.
81:C2FE   8   8   RTS
```

### 81:C2FF

Opening completion has priority over the body marker.

```asm
; Source    M   X   Instruction       Interpretation
81:C2FF   8   8   LDA $0F
81:C301   8   8   BPL $81:C30A      ; Only a clear bit 7 allows the bit 1 test.
81:C303   8   8   LDA #$04
81:C305   8   8   STA $02           ; Select production.
81:C307   8   8   STZ $03           ; Reset its entry latch and return without advancing.
81:C309   8   8   RTS
```

### 81:C30A

Opening marker enables the body before requesting raised debris.

```asm
; Source    M   X   Instruction       Interpretation
81:C30A   8   8   BIT #$02
81:C30C   8   8   BEQ $81:C328      ; Without mask $02, skip directly to advancement.
81:C30E   8   8   REP #$20
81:C310  16   8   LDA #$C5E3
81:C313  16   8   STA $20           ; Install $C5E3 as a word in the current actor. It remains until hidden entry.
81:C315  16   8   SEP #$20
81:C317   8   8   LDA #$2F
81:C319   8   8   JSL $8088A2       ; Issue the shared CPU-side effect request.
81:C31D   8   8   LDA #$08
81:C31F   8   8   STA $0000         ; Use eight pixels of additional upward debris displacement.
81:C322   8   8   STZ $0001         ; Clear the adjustment high byte.
81:C325   8   8   JSR $C3C1         ; Try to allocate three fragments from the separate small-effect pool.
81:C328   8   8   JSL $848EEA       ; Advance the selector even if effect allocation stopped early. The control service saves and restores caller status.
81:C32C   8   8   RTS
```

### 81:C32D

Production entry.

```asm
; Source    M   X   Instruction       Interpretation
81:C32D   8   8   LDX $03
81:C32F   8   8   BNE $81:C33A      ; An entered state refreshes facing and tests both markers.
81:C331   8   8   INC $03           ; Latch entry before selecting the production script.
81:C333   8   8   LDA #$01
81:C335   8   8   JSL $848F07       ; Select script 1 and return.
81:C339   8   8   RTS
```

### 81:C33A

On production updates, refresh facing, attempt child creation and only then decide whether to close.

```asm
; Source    M   X   Instruction       Interpretation
81:C33A   8   8   REP #$20
81:C33C  16   8   LDX #$00
81:C33E  16   8   LDA $0BAD
81:C341  16   8   CMP $05
81:C343  16   8   BCC $81:C347      ; Unsigned player X below the plant retains zero. Equality goes right.
81:C345  16   8   LDX #$40
81:C347  16   8   STX $33           ; Save facing separately from the byte later loaded from $7F8304.
81:C349  16   8   SEP #$20
81:C34B   8   8   LDA $0F
81:C34D   8   8   BIT #$01
81:C34F   8   8   BEQ $81:C354      ; Mask $01 clear skips the allocation.
81:C351   8   8   JSR $C395         ; Request projectile $05. The allocator returns with wide indexes on either outcome.
81:C354   8   8   LDA $0F           ; Reload flags after the attempt. This byte load is independent of whether X is still wide.
81:C356   8   8   BPL $81:C363      ; A clear sign bit proceeds to script advance without checking distance.
81:C358   8   8   JSR $C407         ; At the end marker test proximity, even after an attempted emission.
81:C35B   8   8   BNE $81:C363      ; A nonzero result leaves production active.
81:C35D   8   8   LDA #$06
81:C35F   8   8   STA $02           ; Switch to closing only for a missed proximity test.
81:C361   8   8   STZ $03           ; Clear the entry latch.
81:C363   8   8   JSL $848EEA       ; Advance the current script even on the transition to closing. The call preserves incoming widths.
81:C367   8   8   RTS
```

### 81:C368

Closing entry.

```asm
; Source    M   X   Instruction       Interpretation
81:C368   8   8   LDX $03
81:C36A   8   8   BNE $81:C375      ; If entered, evaluate closing flags.
81:C36C   8   8   INC $03           ; Latch entry.
81:C36E   8   8   LDA #$04
81:C370   8   8   JSL $848F07       ; Initialize selector 4.
81:C374   8   8   RTS
```

### 81:C375

Closing completion precedes the debris test.

```asm
; Source    M   X   Instruction       Interpretation
81:C375   8   8   LDA $0F
81:C377   8   8   BPL $81:C37E      ; Test the debris marker only while bit 7 is clear.
81:C379   8   8   STZ $02           ; Select hidden state without touching +$20.
81:C37B   8   8   STZ $03           ; Reset the entry latch. The next hidden entry removes the body.
81:C37D   8   8   RTS
```

### 81:C37E

Closing marker requests fragments with no additional vertical displacement.

```asm
; Source    M   X   Instruction       Interpretation
81:C37E   8   8   BIT #$02
81:C380   8   8   BEQ $81:C38B      ; A clear mask $02 skips the request.
81:C382   8   8   STZ $0000         ; Clear the low adjustment byte.
81:C385   8   8   STZ $0001         ; Clear the high adjustment byte.
81:C388   8   8   JSR $C3C1         ; The same effect allocator runs as during opening, now with zero adjustment.
81:C38B   8   8   JSL $848EEA       ; Advance with the physical body still installed.
81:C38F   8   8   RTS
```

### 81:C390

Lifecycle offset four releases the actor.

```asm
; Source    M   X   Instruction       Interpretation
81:C390   8   8   JSL $828387       ; Clear the optional marker through +$0C and clear the slot words at +$00, +$02 and +$0E in the shared routine.
81:C394   8   8   RTS               ; Return to the outer attribute merge. This return is independent of the widened index registers.
```

### 81:C395

Request a projectile record. The pool helper always returns M8/X16.

```asm
; Source    M   X   Instruction       Interpretation
81:C395   8   8   JSL $828358       ; Search the eight-record projectile pool. Z reports a free record, not a count.
```

### 81:C399

Populate the Iworm only after allocation succeeds.

```asm
; Source    M   X   Instruction       Interpretation
81:C399   8  16   BNE $81:C3BE      ; On exhaustion skip every child write and return.
81:C39B   8  16   INC $0000,X       ; Increment the zero status byte at the allocated base.
81:C39E   8  16   LDA #$05
81:C3A0   8  16   STA $000A,X       ; Store projectile ID 5. The $80:D4FD dispatch uses $80:F79D, whose word leads to $80:F80D and $81:ABFC.
81:C3A3   8  16   LDA $18
81:C3A5   8  16   STA $0018,X       ; Copy the parent byte at +$18.
81:C3A8   8  16   REP #$20
81:C3AA  16  16   LDA $05
81:C3AC  16  16   STA $0005,X       ; Copy integer X only. No store to the child fraction at +$04.
81:C3AF  16  16   LDA $08
81:C3B1  16  16   SEC
81:C3B2  16  16   SBC #$0006
81:C3B5  16  16   STA $0008,X       ; Store integer Y minus six. The fraction at +$07 is untouched.
81:C3B8  16  16   TDC               ; Transfer the parent's direct-page base into the word accumulator.
81:C3B9  16  16   STA $003A,X       ; Store the parent slot address in child +$3A.
81:C3BC  16  16   SEP #$20
81:C3BE   8  16   SEP #$20          ; Both paths restore or retain byte accumulator width. X and Y remain 16-bit.
81:C3C0   8  16   RTS
```

### 81:C3C1

Begin debris requests in descending table order.

```asm
; Source    M   X   Instruction       Interpretation
81:C3C1   8   8   REP #$10          ; Select word indexes regardless of incoming index width.
81:C3C3   8  16   LDY #$0008        ; Start at byte offset eight in two four-byte-stride tables.
```

### 81:C3C6

Request one fragment at a time. Stop immediately on exhaustion, retaining any earlier successes.

```asm
; Source    M   X   Instruction       Interpretation
81:C3C6   8  16   JSL $8282D3       ; The search uses X for the slot and preserves Y as the table offset.
81:C3CA   8  16   BNE $81:C404      ; Nonzero skips all remaining fragments.
81:C3CC   8  16   INC $0000,X       ; Mark the selected effect slot occupied.
81:C3CF   8  16   LDA #$01
81:C3D1   8  16   STA $000A,X       ; Effect ID is one, distinct from the projectile ID used by the Iworm.
81:C3D4   8  16   LDA $18
81:C3D6   8  16   STA $0018,X       ; Inherit the parent +$18 byte.
81:C3D9   8  16   REP #$21          ; Set word accumulator and clear carry for the first addition.
81:C3DB  16  16   LDA $05
81:C3DD  16  16   ADC $C5EF,Y       ; Add the signed X offset from $86:C5EF + Y under the ordinary data-bank convention.
81:C3E0  16  16   STA $0005,X       ; Store fragment integer X.
81:C3E3  16  16   LDA $08
81:C3E5  16  16   CLC
81:C3E6  16  16   ADC $C5F1,Y       ; Add the paired signed Y offset.
81:C3E9  16  16   SEC
81:C3EA  16  16   SBC $0000         ; Subtract eight on opening and zero on closing or defeat.
81:C3ED  16  16   STA $0008,X       ; Store fragment integer Y.
81:C3F0  16  16   LDA $C5FB,Y       ; The second table has the same stride. Read the first raw motion word.
81:C3F3  16  16   STA $001A,X       ; Copy into fragment +$1A.
81:C3F6  16  16   LDA $C5FD,Y       ; Read the second raw motion word.
81:C3F9  16  16   STA $001C,X       ; Copy into fragment +$1C.
81:C3FC  16  16   SEP #$20
81:C3FE   8  16   DEY
81:C3FF   8  16   DEY
81:C400   8  16   DEY
81:C401   8  16   DEY
81:C402   8  16   BPL $81:C3C6      ; Four decrements produce offsets 8, 4 and 0. The following $FFFC is negative and exits.
81:C404   8  16   SEP #$20          ; Return M8 with wide indexes on either exhaustion or normal completion.
81:C406   8  16   RTS
```

### 81:C407

Temporarily replace the current body pointer, including a possible null pointer.

```asm
; Source    M   X   Instruction       Interpretation
81:C407   8   8   REP #$10
81:C409   8  16   LDX $20           ; Read both bytes of the physical descriptor.
81:C40B   8  16   PHX               ; Preserve the pointer on the stack.
81:C40C   8  16   LDX #$C5E7        ; Use the wider proximity descriptor at $86:C5E7 under DBR $86.
81:C40F   8  16   STX $20           ; Substitute only for this overlap call.
81:C411   8  16   LDX #$0BA8        ; Set X to the player record base.
81:C414   8  16   JSL $849C0E       ; Carry from the shared rectangle test determines the result.
81:C418   8  16   BCC $81:C41F      ; Carry clear selects no overlap.
81:C41A   8  16   LDY #$0001        ; Use one for overlap.
81:C41D   8  16   BRA $81:C422      ; Restore the physical pointer on both outcomes.
```

### 81:C41F

Return the overlap Boolean through A and its zero flag.

```asm
; Source    M   X   Instruction       Interpretation
81:C41F   8  16   LDY #$0000        ; Select zero on a miss.
81:C422   8  16   PLX               ; Pop the saved pointer, not the player address.
81:C423   8  16   STX $20           ; Restore it even when it was zero.
81:C425   8  16   SEP #$10          ; Narrow X and Y before returning.
81:C427   8   8   TYA               ; Transfer the Boolean to A, setting the flags used by both callers.
81:C428   8   8   RTS
```

### 80:D546

The common actor dispatcher is entered with byte indexes by the $80:D500 slot walker.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Snapshot integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Snapshot integer Y.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of the visibility byte.
80:D556   8   8   LDA $0A           ; Read the actor ID.
80:D558   8   8   ASL A             ; Double it for the two-byte table.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; For $06, $F8F3 plus twelve gives $F8FF in the program bank.
```

### 82:806E

Padded retirement bounds use unsigned comparisons after a 64-pixel bias on each axis.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Subtract foreground left from integer actor X.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180
82:807D  16   8   BCS $82:808C      ; An unsigned biased X at least 384 exits with carry set. The ordinary retained interval is -64 through 319.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Use the foreground top for the analogous Y test.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; Biased Y must be below 352, keeping -64 through 287.
82:808C  16   8   SEP #$20          ; The width change preserves carry.
82:808E   8   8   RTL
```

### 82:82D3

Small effect allocator for debris. This entry point accepts byte accumulator and word indexes.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30
82:82D5  16  16   LDX #$1928        ; Start at $1928.
82:82D8  16  16   LDA $0000,X       ; Test a whole word, so both status and phase must be zero.
82:82DB  16  16   BEQ $82:833B      ; Use the shared success return, leaving X at this record.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance by 32 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; The exclusive bound $1D08 gives 31 candidates ending at $1CE8.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Return A = 1, Z clear on failure.
82:82EC   8  16   RTL
```

### 82:833B

Allocator success return shared by both pools.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; SEP #$22 selects a byte accumulator and explicitly sets Z. Index registers remain wide.
82:833D   8  16   RTL
```

### 82:8358

Projectile allocator for Iworm.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30
82:835A  16  16   LDX #$1428        ; Start at $1428.
82:835D  16  16   LDA $0000,X       ; Read the full status and phase word.
82:8360  16  16   BEQ $82:833B      ; A zero word uses the shared success return.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Each candidate is 64 bytes apart.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628
82:836B  16  16   BCC $82:835D      ; Stop before $1628. The last of eight records starts at $15E8.
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; A = 1 and Z clear bypass all child writes on failure.
82:8371   8  16   RTL
```

### 80:D500

Ordinary common-actor pass visits fifteen records starting at $0E68.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD               ; Install the actor address in D.
80:D506  16   8   SEP #$30          ; Set byte accumulator and index widths before every status check.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip an inactive record.
80:D50C   8   8   JSR $D546         ; Call the current ID dispatcher with a byte index.
80:D50F   8   8   REP #$21          ; Widen A and clear carry. The index width after an actor call is immaterial to the remaining word arithmetic.
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance by $40 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Loop until $1228, the exclusive end.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

## Sources

- `docs/enemies/native/review/X1-Planty.md`
- `docs/enemies/native/direct-control-source.json`
- `XSharp.Enemies.X1/Enemies/Functional/Planty.cs`
- `XSharp.Tests/X1PlantyReviewTests.cs`
- `docs/enemies/native/review/X1-Iworm.md`
- `XSharp.Enemies.X1/Enemies/Functional/Iworm.cs`
- `docs/parity/native-code/x1/x1-dash-command.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/02.xlevel`

## Open questions

- This static review establishes a controller and its allocation requests. It does not establish live admission at a given placement, complete scene timing, child motion or the outcome of every collision. The managed regression observes the child at creation. The original controller and tests were not executed here.
- The $86 data bank assumption follows the reset sequence at $80:801B..801E. Layout and debris data were checked in that bank, independently of the $81 program-bank dispatch. No live DBR sample was taken at the table reads.
- The child initializer does not write either position fraction here. A difference from managed Origin is possible for fractional coordinates, but the existing contents of the allocated slot and actual fractional positions were not measured. Native allocator exhaustion is distinct from the managed global capacity test.
- The opening, closing and defeat paths all request debris in the native controller. The reviewed Planty.cs opening and closing branches have no corresponding debris requests. Effects supplied by other engine components and any rendered result are outside this review.
