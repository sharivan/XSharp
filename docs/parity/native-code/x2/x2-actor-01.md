# X2 — Type 3 actor $01 and its linked segments

X2 USA 1.0, SHA1 637079014421563283CDED6AEAA0604597B2E33C. The $80:FB90 directory word resolves through $80:FC6B to $01:AA05. No selector $01 occurs in the 550 type 3 placement tuples reviewed. The code can create more records of its own ID after a zero-argument root exists. With uninterrupted allocation the root grows six intermediate links and one steering tip. Each child retains the preceding slot address. The tip shifts a 32-byte angle history and corrects its direction toward the player only when the sampled counter passes a mask. Weapon responses accumulate toward ordered removal. A separate camera exit skips that sequence. The initial creator, active stage and canonical name remain unverified.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$01 | 1 | Even routine offset. Zero initializes, two updates and four retires the segment. | `01:AA09`, `01:AA7A`, `01:AAD8`, `01:AB8D` |
| Actor direct page | +$02 | 1 | Phase offset. Active phases zero, two and four select child travel, allocation and following. Retirement reuses the same offsets for wait, countdown and release. | `01:AAA3`, `01:AAB2`, `01:AAEE`, `01:AB93`, `01:AC12`, `01:AC46`, `01:AC53` |
| Actor direct page | +$03 | 1 | Travel substate, zero for anchor reset and two for the 22 half-pixel movements. | `01:AAE7`, `01:AB10`, `01:AB2D` |
| Actor direct page | +$05 | 2 | Current integer X in pixels. Used as a child's anchor. Table placement preserves the fractional byte at +$04. | `01:AA32`, `01:AB02`, `01:AB5B`, `01:AC77` |
| Actor direct page | +$08 | 2 | Current integer Y in pixels. Anchor restores and radial placement leave +$07 untouched. | `01:AA36`, `01:AB06`, `01:AB63`, `01:AC8E` |
| Actor direct page | +$0A | 1 | Type 3 ID one selects this same controller recursively. | `80:D221`, `01:AB4A` |
| Actor direct page | +$0B | 1 | Role byte. Zero is root. Positive is a history follower. Negative selects steering. The confirmed constructor writes one or $FF only. | `01:AA15`, `01:AAE3`, `01:AB6F`, `01:AB82`, `01:AB98`, `01:AC28` |
| Actor direct page | +$1C | 2 | Signed vertical speed in 1/256 pixel units. Native subtraction of $FF80 moves down by half a pixel. | `01:AA43`, `01:AAFC`, `01:AB1C` |
| Actor direct page | +$1E | 2 | Fractional heading, little-endian 8.8 units. +$1F is the integer phase modulo 32 for the pair lookup. Intermediate links replace only the high byte. | `01:AA57`, `01:AA59`, `01:AB9E`, `01:ABEE`, `01:ABF0`, `01:ABFC`, `01:AC5E` |
| Actor direct page | +$20 | 2 | Receiver offset $BAB9 in the current data bank. The normal bank $06 row has signed center (0,0) and byte half extents (6,6). | `01:AA3F`, `01:AAB8` |
| Actor direct page | +$33 | 1 | Local latch initialized zero. A successful allocation sets it to one and prevents a second child. | `01:AA70`, `01:AB34`, `01:AB48` |
| Actor direct page | +$34 | 1 | Child ordinal times four. Normal followers read offsets 4 through 24 in steps of four. The tip receives 28 but follows its steering branch. | `01:AB88`, `01:ABF6` |
| Actor direct page | +$35 | 4 | Two little-endian anchor words, X then Y. Copied into new children and refreshed from the predecessor by followers and tip. | `01:AA34`, `01:AA38`, `01:AB5D`, `01:AB65`, `01:AC05`, `01:AC0A`, `01:AC75`, `01:AC8C` |
| Actor direct page | +$39 | 1 | Retained $24 flag mask restored at entry before dispatch. | `01:AA05`, `01:AA62` |
| Actor direct page | +$3A | 2 | Slot address of the immediate predecessor in mirrored WRAM. The root sets both bytes to zero. Following and ordered removal dereference the pointer without checking its ID. | `01:AA25`, `01:AA27`, `01:AB58`, `01:AC00`, `01:AC2E` |
| Actor direct page | +$3C | 1 | Remaining child travel updates, later the ten-pass retirement countdown. | `01:AB0C`, `01:AB15`, `01:AB1A`, `01:AC42`, `01:AC49` |
| Actor direct page | +$3D | 1 | Completion byte. Cleared on initialization and set after the local countdown. A waiting successor polls this byte in the preceding slot. | `01:AA72`, `01:AC30`, `01:AC4F` |
| Actor direct page | +$3E | 2 | Signed 8.8 angular rate. Each admitted correction changes it by $40 and clamps the result to plus or minus $0100. | `01:AA29`, `01:AA2B`, `01:ABC7`, `01:ABD3`, `01:ABEB` |
| Shared WRAM bank $7F | $CD50 | 1 | Successful child count. Zeroed only at root initialization and compared with seven on every eligible growth attempt. | `01:AA19`, `01:AB38`, `01:AB77` |
| Shared WRAM bank $7F | $CD51 | 1 | Group retirement signal. Zero active, one ordered effect sequence, $FF camera rejection with direct release scheduling. | `01:AA1D`, `01:AA81`, `01:AA9D`, `01:AAD2`, `01:AC1D` |
| Shared WRAM bank $7F | $CD52 | 1 | Shared count of nonzero weapon response results. Only the root compares it with the threshold $20. | `01:AA21`, `01:AA8B`, `01:AAC2`, `01:AAC7` |
| Shared WRAM bank $7F | $CD53 | 1 | Target heading last written by completion of travel or the steering service. | `01:AB23`, `01:ABB2` |
| Shared WRAM bank $7F | $CD55 | 32 | Whole-heading history. Initial value $10. The tip writes index 31 and shifts indices 1..31 to 0..30 with MVN. | `01:ABA0`, `01:ABF8`, `01:AC9B`, `01:AC9E`, `01:ACA1`, `01:ACB0` |
| Low WRAM mirror | $09CB | 1 | Counter sampled by the tip. Correction requires both low bits clear. An individual controller update alone does not establish its cadence. | `01:ABA7`, `01:ABAA` |
| Data bank normally $06 | $BABD | 64 | Thirty-two pairs of signed byte displacements, X then Y, stride two. Indices 0, 8, 16 and 24 yield (0,-12), (+11,0), (0,+11) and (-12,0). | `01:AC61`, `01:AC64`, `01:AC7B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FB90` | `6B FC` | `80` | `80:FC6B` | `80:D225` | Bank $80 mirror of the type 3 directory. ID one indexes $FB8E plus two. |
| `01:AA0F` | `15 AA` | `01` | `01:AA15` | `01:AA0B` | Initialize. Offset 0 is a raw byte index into bank $01 near words. |
| `01:AA11` | `81 AA` | `01` | `01:AA81` | `01:AA0B` | Update. Offset 2 is a raw byte index into bank $01 near words. |
| `01:AA13` | `12 AC` | `01` | `01:AC12` | `01:AA0B` | Retire. Offset 4 is a raw byte index into bank $01 near words. |
| `01:AADD` | `E3 AA` | `01` | `01:AAE3` | `01:AAA5` | Distinguish root and traveling child. Offset 0 is a raw byte index into bank $01 near words. |
| `01:AADF` | `30 AB` | `01` | `01:AB30` | `01:AAA5` | Allocate a successor. Offset 2 is a raw byte index into bank $01 near words. |
| `01:AAE1` | `98 AB` | `01` | `01:AB98` | `01:AAA5` | Follow or steer. Offset 4 is a raw byte index into bank $01 near words. |
| `01:AAF3` | `F7 AA` | `01` | `01:AAF7` | `01:AAE9` | Reset the child origin. Offset 0 is a raw byte index into bank $01 near words. |
| `01:AAF5` | `13 AB` | `01` | `01:AB13` | `01:AAE9` | Move downward. Offset 2 is a raw byte index into bank $01 near words. |
| `01:AC17` | `1D AC` | `01` | `01:AC1D` | `01:AC14` | Check signal and predecessor. Offset 0 is a raw byte index into bank $01 near words. |
| `01:AC19` | `49 AC` | `01` | `01:AC49` | `01:AC14` | Count ten passes. Offset 2 is a raw byte index into bank $01 near words. |
| `01:AC1B` | `56 AC` | `01` | `01:AC56` | `01:AC14` | Release the slot. Offset 4 is a raw byte index into bank $01 near words. |
| `80:D1CE` | `11 D2` | `80` | `80:D211` | `80:D1CD` | Invoke the normal snapshot and dispatch path. Cleanup can leave X wide. The scanner uses no index-sensitive operand before the next SEP. |
| `80:FC6C` | `05 AA 01` | encoded | `01:AA05` | `80:FC6B` | Call the bank $01 controller with the actor direct page. |
| `01:AA2E` | `A9 AC` | `01` | `01:ACA9` | `01:AA2D` | Fill all 32 angle samples with $10. |
| `01:AA48` | `22 DA 00` | encoded | `00:DA22` | `01:AA47` | Common defaults read ID one through $06:A34D and return M8/X8. They clear motion but leave the upper private fields intact. |
| `01:AA52` | `90 C6 08` | encoded | `08:C690` | `01:AA51` | Start selector one. This service preserves caller status. |
| `01:AA5C` | `5B AC` | `01` | `01:AC5B` | `01:AA5B` | Resolve the heading against the stored anchor. Pair sixteen is (0,+11). |
| `01:AA94` | `13 D8 00` | encoded | `00:D813` | `01:AA93` | Expanded bounds admit camera-relative X from -64 through 319 and Y from -64 through 287. This service returns byte A and preserves comparison carry. |
| `01:AAAB` | `73 C6 08` | encoded | `08:C673` | `01:AAAA` | The script service saves P, uses local widths and restores P. |
| `01:AAAF` | `59 D8 00` | encoded | `00:D859` | `01:AAAE` | The camera service takes either index width. Admission selects byte indexes and rejection can retain the incoming width. |
| `01:AAB9` | `9A D7 08` | encoded | `08:D79A` | `01:AAB8` | The shared weapon service selects word indexes for its candidate scan and returns a byte result. |
| `01:AACC` | `52 D7 08` | encoded | `08:D752` | `01:AACB` | Call player contact in all active phases. This service sets its own index width. |
| `01:AB1D` | `02 DA 00` | encoded | `00:DA02` | `01:AB1C` | Subtract native VY from the fixed-point Y coordinate. Twenty-two calls add 11 pixels and restore the starting fraction. |
| `01:AB41` | `E5 DA 00` | encoded | `00:DAE5` | `01:AB40` | The first-free allocator checks the status and routine word of each $40-byte slot, from $0D18 through $1098. It returns byte A, word X and Z set on success. |
| `01:ABA5` | `92 AC` | `01` | `01:AC92` | `01:ABA4` | Shift 31 bytes toward lower addresses every tip pass. |
| `01:ABAF` | `6A DD 08` | encoded | `08:DD6A` | `01:ABAE` | Compute a direction from this segment to the player. The helper restores P and returns a byte from DBR:$B04F,X. |
| `01:AC0F` | `5B AC` | `01` | `01:AC5B` | `01:AC0E` | Tail-call the same offset routine used during initialization. |
| `01:AC38` | `59 D8 00` | encoded | `00:D859` | `01:AC37` | Otherwise request visibility and keep waiting. No local timeout or ID guard appears here. |
| `01:AC3D` | `F0 E0 08` | encoded | `08:E0F0` | `01:AC3C` | The shared effect service attempts allocation at the current integer position. The caller does not branch on allocation success. |
| `01:AC57` | `4B DB 00` | encoded | `00:DB4B` | `01:AC56` | The release service widens X and does not erase +$3D. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D1C3

Normal type 3 scan in the bank $80 mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C3  16   8   LDA #$0D18        ; REP #$20 at $D1C1 selects word A before loading the first enemy slot.
80:D1C6  16   8   TCD               ; Install the slot address as direct page.
80:D1C7  16   8   SEP #$30          ; Force byte accumulator and byte indexes for the active test and routine entry.
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0      ; Skip zero status.
80:D1CD   8   8   JSR $D211         ; Invoke the normal snapshot and dispatch path. Cleanup can leave X wide. The scanner uses no index-sensitive operand before the next SEP.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE      ; An altered $1F27 can switch to the alternate scan. Only normal admission is traced here.
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040        ; Add the $40-byte stride to D.
80:D1DB  16   8   CMP #$10D8
80:D1DE  16   8   BCC $80:D1C6      ; Stop before $10D8. Fifteen slots are available in this pool.
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 80:D211

Snapshot integer origin and dispatch by ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Store integer X in the previous-position word.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24           ; Store integer Y.
80:D21B  16   8   SEP #$20          ; Restore byte A before selecting the table offset.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear bit 7 in the previous admission marker.
80:D221   8   8   LDA $0A           ; Read the actor ID separately from the variant at +$0B.
80:D223   8   8   ASL A             ; Double the ID as a byte offset.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; For ID one read the near word at $80:FB90.
```

### 80:FC6B

Type 3 selector $01 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FC6B   8   8   JSL $01AA05       ; Call the bank $01 controller with the actor direct page.
80:FC6F   8   8   RTS               ; Return to the normal scanner after the long return.
```

### 01:AA05

Restore retained flags and select the actor routine.

```asm
; Source    M   X   Instruction       Interpretation
01:AA05   8   8   LDA $39
01:AA07   8   8   TSB $11           ; OR +$39 into +$11. The initializer eventually sets both bytes to $24.
01:AA09   8   8   LDX $01           ; Load the even byte offset from +$01.
01:AA0B   8   8   JSR ($AA0F,X)     ; Read a near subroutine word from $AA0F plus X in bank $01.
01:AA0E   8   8   RTL               ; Return through the long-call bridge.
```

### 01:AA15

Only the zero-argument root resets the shared chain.

```asm
; Source    M   X   Instruction       Interpretation
01:AA15   8   8   LDA $0B
01:AA17   8   8   BNE $01:AA3A      ; Every nonzero variant skips root setup and keeps the predecessor and anchor supplied by its creator.
01:AA19   8   8   STA $7FCD50       ; Zero the global count of successful child allocations.
01:AA1D   8   8   STA $7FCD51       ; Clear the shared retirement signal.
01:AA21   8   8   STA $7FCD52       ; Clear the cumulative response count.
01:AA25   8   8   STZ $3A           ; Clear the low predecessor byte.
01:AA27   8   8   STZ $3B           ; Clear the high predecessor byte.
01:AA29   8   8   STZ $3E           ; Clear the low angular-rate byte on the root only.
01:AA2B   8   8   STZ $3F           ; Clear the high angular-rate byte on the root only.
01:AA2D   8   8   JSR $ACA9         ; Fill all 32 angle samples with $10.
01:AA30   8   8   REP #$20
01:AA32  16   8   LDA $05
01:AA34  16   8   STA $35           ; Remember initial integer X as the root anchor.
01:AA36  16   8   LDA $08
01:AA38  16   8   STA $37           ; Remember initial integer Y.
```

### 01:AA3A

Initialize common slot state and initial radial offset.

```asm
; Source    M   X   Instruction       Interpretation
01:AA3A   8   8   REP #$20          ; A root arrives with word A. A child arrives with byte A. REP normalizes both before the immediate load.
01:AA3C  16   8   LDA #$BAB9
01:AA3F  16   8   STA $20           ; Use the centered receiver at DBR:$BAB9, half extents six by six under the normal bank $06.
01:AA41  16   8   STZ $1A           ; Zero VX.
01:AA43  16   8   STZ $1C           ; Zero VY.
01:AA45  16   8   SEP #$20
01:AA47   8   8   JSL $00DA22       ; Common defaults read ID one through $06:A34D and return M8/X8. They clear motion but leave the upper private fields intact.
01:AA4B   8   8   LDA #$07
01:AA4D   8   8   STA $16           ; Replace group $13 from the default row with $07.
01:AA4F   8   8   LDA #$01
01:AA51   8   8   JSL $08C690       ; Start selector one. This service preserves caller status.
01:AA55   8   8   LDA #$10
01:AA57   8   8   STA $1F           ; Initialize the heading to index sixteen.
01:AA59   8   8   STZ $1E           ; Clear its fractional byte.
01:AA5B   8   8   JSR $AC5B         ; Resolve the heading against the stored anchor. Pair sixteen is (0,+11).
01:AA5E   8   8   LDA #$24
01:AA60   8   8   STA $11           ; Install flags $24.
01:AA62   8   8   STA $39           ; Keep the same mask for the next dispatch.
01:AA64   8   8   LDA #$FF
01:AA66   8   8   STA $27           ; Initialize +$27 to $FF. The weapon check later masks this byte.
01:AA68   8   8   LDA #$01
01:AA6A   8   8   STA $26           ; Set contact damage to one.
01:AA6C   8   8   LDA #$01
01:AA6E   8   8   STA $2F           ; Set the local byte +$2F to one.
01:AA70   8   8   STZ $33           ; This record has not created a successor.
01:AA72   8   8   STZ $3D           ; Clear the retirement handoff flag.
01:AA74   8   8   LDA #$04
01:AA76   8   8   STA $12           ; Choose queue offset four.
01:AA78   8   8   LDA #$02
01:AA7A   8   8   STA $01           ; Set active routine two.
01:AA7C   8   8   STZ $02           ; Begin at phase zero.
01:AA7E   8   8   STZ $03           ; Begin at substate zero.
01:AA80   8   8   RTS
```

### 01:AA81

Check shared shutdown and root-only triggers.

```asm
; Source    M   X   Instruction       Interpretation
01:AA81   8   8   LDA $7FCD51
01:AA85   8   8   BNE $01:AAD6      ; Any existing signal sends every active segment to routine four before its phase runs.
01:AA87   8   8   LDA $0B
01:AA89   8   8   BNE $01:AAA3      ; Children skip the threshold and camera checks.
01:AA8B   8   8   LDA $7FCD52
01:AA8F   8   8   CMP #$20
01:AA91   8   8   BCS $01:AAD0      ; The root chooses ordered retirement on 32 or more recorded responses. This check precedes camera rejection.
01:AA93   8   8   JSL $00D813       ; Expanded bounds admit camera-relative X from -64 through 319 and Y from -64 through 287. This service returns byte A and preserves comparison carry.
01:AA97   8   8   BCC $01:AAA3      ; Carry clear means the root is in range.
01:AA99   8   8   STZ $3C           ; Clear the root's local countdown when outside.
01:AA9B   8   8   LDA #$FF
01:AA9D   8   8   STA $7FCD51       ; Set the shared negative signal $FF.
01:AAA1   8   8   BRA $01:AAD6      ; Schedule retirement immediately, bypassing the active tail.
```

### 01:AAA3

Run the phase, then update the script, visibility and contacts.

```asm
; Source    M   X   Instruction       Interpretation
01:AAA3   8   8   LDX $02
01:AAA5   8   8   JSR ($AADD,X)     ; Select a bank $01 near subroutine by +$02. The allocation path can return word indexes.
01:AAA8   8   8   SEP #$20          ; Restore byte A. The listing follows the byte-index path. No local index operand relies on X before the next width-setting service.
01:AAAA   8   8   JSL $08C673       ; The script service saves P, uses local widths and restores P.
01:AAAE   8   8   JSL $00D859       ; The camera service takes either index width. Admission selects byte indexes and rejection can retain the incoming width.
01:AAB2   8   8   LDA $02           ; Read the phase after the handler. A failed allocation can reach the phase-four contact test on this same pass.
01:AAB4   8   8   CMP #$04
01:AAB6   8   8   BNE $01:AACB      ; Other phases go straight to player contact.
01:AAB8   8   8   JSL $08D79A       ; The shared weapon service selects word indexes for its candidate scan and returns a byte result.
01:AABC   8   8   BEQ $01:AACB      ; Zero skips the shared count.
01:AABE   8   8   LDA #$0E
01:AAC0   8   8   TRB $11           ; Clear flag mask $0E on nonzero result.
01:AAC2   8   8   LDA $7FCD52
01:AAC6   8   8   INC A
01:AAC7   8   8   STA $7FCD52       ; Increment the global byte once per nonzero service result, not by the amount of damage.
01:AACB   8   8   JSL $08D752       ; Call player contact in all active phases. This service sets its own index width.
01:AACF   8   8   RTS
```

### 01:AAD0

Signal orderly shutdown or join common retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:AAD0   8   8   LDA #$01
01:AAD2   8   8   STA $7FCD51       ; Write positive signal one when the root sees the threshold.
01:AAD6   8   8   LDA #$04
01:AAD8   8   8   STA $01           ; Set routine four. Existing shared signals enter at $AAD6.
01:AADA   8   8   STZ $02           ; Start the retirement dispatcher at phase zero.
01:AADC   8   8   RTS
```

### 01:AAE3

Distinguish the stationary root from a newly spawned link.

```asm
; Source    M   X   Instruction       Interpretation
01:AAE3   8   8   LDA $0B
01:AAE5   8   8   BEQ $01:AAEC      ; The root skips the child-only travel interval.
01:AAE7   8   8   LDX $03
01:AAE9   8   8   JMP ($AAF3,X)     ; Children dispatch to either setup or timed travel using the raw substate offset.
```

### 01:AAEC

Advance the root to allocation.

```asm
; Source    M   X   Instruction       Interpretation
01:AAEC   8   8   LDA #$02
01:AAEE   8   8   STA $02           ; Set phase two without creating a child yet.
01:AAF0   8   8   STZ $03           ; Clear the substate.
01:AAF2   8   8   RTS
```

### 01:AAF7

Start child travel from the inherited anchor.

```asm
; Source    M   X   Instruction       Interpretation
01:AAF7   8   8   REP #$20
01:AAF9  16   8   LDA #$FF80
01:AAFC  16   8   STA $1C           ; Write native VY $FF80. The vertical integrator subtracts this signed word.
01:AAFE  16   8   STZ $1A           ; Clear VX.
01:AB00  16   8   LDA $35
01:AB02  16   8   STA $05           ; Undo the initializer's radial X placement.
01:AB04  16   8   LDA $37
01:AB06  16   8   STA $08           ; Restore the inherited integer Y, retaining slot fractions.
01:AB08  16   8   SEP #$20
01:AB0A   8   8   LDA #$16
01:AB0C   8   8   STA $3C           ; Set 22 movement updates.
01:AB0E   8   8   LDA #$02
01:AB10   8   8   STA $03           ; Enter travel substate two without moving on this dispatch.
01:AB12   8   8   RTS
```

### 01:AB13

Advance exactly half a pixel down per admitted movement pass.

```asm
; Source    M   X   Instruction       Interpretation
01:AB13   8   8   SEP #$20
01:AB15   8   8   LDA $3C
01:AB17   8   8   BEQ $01:AB21      ; Test before decrement. Zero advances on the subsequent pass.
01:AB19   8   8   DEC A
01:AB1A   8   8   STA $3C           ; Store the remaining count.
01:AB1C   8   8   JSL $00DA02       ; Subtract native VY from the fixed-point Y coordinate. Twenty-two calls add 11 pixels and restore the starting fraction.
01:AB20   8   8   RTS
```

### 01:AB21

Complete child travel.

```asm
; Source    M   X   Instruction       Interpretation
01:AB21   8   8   LDA #$10
01:AB23   8   8   STA $7FCD53       ; Seed the shared target-heading byte with sixteen.
01:AB27   8   8   STA $1F           ; Set the local whole heading to sixteen.
01:AB29   8   8   LDA #$02
01:AB2B   8   8   STA $02           ; Select allocation phase two.
01:AB2D   8   8   STZ $03           ; Reset the child travel substate.
01:AB2F   8   8   RTS
```

### 01:AB30

Create one successor in the same enemy pool.

```asm
; Source    M   X   Instruction       Interpretation
01:AB30   8   8   SEP #$20
01:AB32   8   8   REP #$10          ; Use word X for the destination record.
01:AB34   8  16   LDA $33
01:AB36   8  16   BNE $01:AB91      ; A previously successful creator advances to phase four on the next pass.
01:AB38   8  16   LDA $7FCD50
01:AB3C   8  16   CMP #$07
01:AB3E   8  16   BCS $01:AB91      ; Stop at seven successful child allocations. The original root is not counted.
01:AB40   8  16   JSL $00DAE5       ; The first-free allocator checks the status and routine word of each $40-byte slot, from $0D18 through $1098. It returns byte A, word X and Z set on success.
01:AB44   8  16   BNE $01:AB91      ; Failure advances directly to phase four. This phase has no retry loop.
01:AB46   8  16   LDA #$01
01:AB48   8  16   STA $33           ; Latch success in the creator.
01:AB4A   8  16   STA $000A,X       ; Use the creator's own actor ID $01.
01:AB4D   8  16   STA $0000,X       ; Set child status to one.
01:AB50   8  16   LDA #$10
01:AB52   8  16   STA $001F,X       ; Seed the child's whole heading.
01:AB55   8  16   REP #$20
01:AB57  16  16   TDC
01:AB58  16  16   STA $003A,X       ; Store creator D as the child's 16-bit predecessor pointer. This links each segment to its immediate predecessor.
01:AB5B  16  16   LDA $05
01:AB5D  16  16   STA $0035,X       ; Copy the creator's integer X into the child anchor.
01:AB60  16  16   STA $0005,X       ; Initialize the child's current integer X as well.
01:AB63  16  16   LDA $08
01:AB65  16  16   STA $0037,X       ; Copy the creator's integer Y into the child anchor.
01:AB68  16  16   STA $0008,X       ; Write current integer Y without replacing either fractional coordinate.
01:AB6B  16  16   SEP #$20
01:AB6D   8  16   LDA #$01
01:AB6F   8  16   STA $000B,X       ; Default the child variant to one.
01:AB72   8  16   LDA $7FCD50
01:AB76   8  16   INC A
01:AB77   8  16   STA $7FCD50       ; Increment the global success count.
01:AB7B   8  16   CMP #$07
01:AB7D   8  16   BNE $01:AB86      ; Ordinals one through six keep the intermediate-link variant.
01:AB7F   8  16   PHA
01:AB80   8  16   LDA #$FF
01:AB82   8  16   STA $000B,X       ; Ordinal seven receives $FF to select the steering branch.
01:AB85   8  16   PLA               ; Restore the ordinal before scaling it.
01:AB86   8  16   ASL A
01:AB87   8  16   ASL A
01:AB88   8  16   STA $0034,X       ; Store four times the ordinal. Only the six intermediate offsets are used as history indices.
01:AB8B   8  16   LDA #$00
01:AB8D   8  16   STA $0001,X       ; Force the new slot's routine to zero. Successful creation leaves the creator in phase two for one more dispatch.
01:AB90   8  16   RTS
```

### 01:AB91

Stop growing after a prior success, limit or failure.

```asm
; Source    M   X   Instruction       Interpretation
01:AB91   8  16   LDA #$04
01:AB93   8  16   STA $02           ; Enter phase four even when allocation failed before reaching the tip.
01:AB95   8  16   STZ $03           ; Clear the phase-local substate.
01:AB97   8  16   RTS
```

### 01:AB98

Phase four distinguishes the root, followers and the steering tip.

```asm
; Source    M   X   Instruction       Interpretation
01:AB98   8   8   LDA $0B
01:AB9A   8   8   BEQ $01:AC11      ; A zero variant leaves the root's position fixed.
01:AB9C   8   8   BPL $01:ABF4      ; Positive variants sample history. Only negative variants take the steering path.
01:AB9E   8   8   LDA $1F
01:ABA0   8   8   STA $7FCD74       ; Offer the old whole heading to the last byte of the shared history before steering.
01:ABA4   8   8   JSR $AC92         ; Shift 31 bytes toward lower addresses every tip pass.
01:ABA7   8   8   LDA $09CB
01:ABAA   8   8   BIT #$03
01:ABAC   8   8   BNE $01:ABFE      ; Skip correction unless both low bits of $09CB are zero. The history still shifted.
01:ABAE   8   8   JSL $08DD6A       ; Compute a direction from this segment to the player. The helper restores P and returns a byte from DBR:$B04F,X.
01:ABB2   8   8   STA $7FCD53       ; Store the target heading in the shared byte.
01:ABB6   8   8   SEC
01:ABB7   8   8   SBC $1F           ; Subtract the tip's current whole heading.
01:ABB9   8   8   AND #$1F          ; Reduce the difference modulo 32.
01:ABBB   8   8   CMP #$10
01:ABBD   8   8   BCS $01:ABCB      ; Differences 16..31 subtract $0040. The exact half turn chooses this negative branch.
01:ABBF   8   8   REP #$20
01:ABC1  16   8   LDA $3E
01:ABC3  16   8   CLC
01:ABC4  16   8   ADC #$0040        ; Add one quarter of an angle unit to the signed rate for differences 0..15. Equality has no separate dead zone.
01:ABC7  16   8   STA $3E           ; Store the wrapped intermediate rate.
01:ABC9  16   8   BRA $01:ABD5      ; Continue to the common clamp with word A.
```

### 01:ABCB

Turn the opposite way and clamp the positive side.

```asm
; Source    M   X   Instruction       Interpretation
01:ABCB   8   8   REP #$20
01:ABCD  16   8   LDA $3E
01:ABCF  16   8   SEC
01:ABD0  16   8   SBC #$0040        ; Subtract a quarter unit in 8.8 fixed point.
01:ABD3  16   8   STA $3E           ; Save the intermediate rate.
01:ABD5  16   8   LDA $3E
01:ABD7  16   8   BMI $01:ABE3      ; Use the sign bit of the resulting word.
01:ABD9  16   8   CMP #$0100
01:ABDC  16   8   BCC $01:ABEB      ; Keep nonnegative rates below $0100.
01:ABDE  16   8   LDA #$0100
01:ABE1  16   8   BRA $01:ABEB      ; Clamp at plus one heading unit per correction.
```

### 01:ABE3

Clamp the negative side and integrate on correction passes only.

```asm
; Source    M   X   Instruction       Interpretation
01:ABE3  16   8   CMP #$FF00
01:ABE6  16   8   BCS $01:ABEB      ; In the negative range, unsigned words $FF00..$FFFF are already within the lower bound.
01:ABE8  16   8   LDA #$FF00
01:ABEB  16   8   STA $3E           ; Write the final rate in the interval -$0100 through +$0100.
01:ABED  16   8   CLC
01:ABEE  16   8   ADC $1E           ; Add it to the current fractional heading.
01:ABF0  16   8   STA $1E           ; Save both angle bytes. The position lookup later masks the high byte to five bits.
01:ABF2  16   8   BRA $01:ABFE      ; Proceed to predecessor sampling, bypassing the follower read.
```

### 01:ABF4

Sample a delayed heading for each intermediate link.

```asm
; Source    M   X   Instruction       Interpretation
01:ABF4   8   8   SEP #$30
01:ABF6   8   8   LDX $34           ; Load the ordinal times four in byte X.
01:ABF8   8   8   LDA $7FCD55,X     ; Read history indices 4, 8, 12, 16, 20 or 24 for a normally grown chain.
01:ABFC   8   8   STA $1F           ; Replace the whole heading only.
```

### 01:ABFE

Follow the preceding slot's current integer position.

```asm
; Source    M   X   Instruction       Interpretation
01:ABFE   8   8   REP #$30          ; Corrected steering arrives M16, other paths M8. REP selects word A and indexes.
01:AC00  16  16   LDX $3A           ; Read the predecessor's direct-page address as an absolute index.
01:AC02  16  16   LDA $0005,X       ; Sample current X, not the outer scan's previous-position snapshot.
01:AC05  16  16   STA $35           ; Update this segment's X anchor.
01:AC07  16  16   LDA $0008,X       ; Read current predecessor Y.
01:AC0A  16  16   STA $37           ; Update the Y anchor.
01:AC0C  16  16   SEP #$30          ; Restore byte widths before the table lookup.
01:AC0E   8   8   JMP $AC5B         ; Tail-call the same offset routine used during initialization.
```

### 01:AC11

Stationary root return.

```asm
; Source    M   X   Instruction       Interpretation
01:AC11   8   8   RTS               ; No predecessor is dereferenced for variant zero.
```

### 01:AC12

Retirement dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:AC12   8   8   LDX $02
01:AC14   8   8   JMP ($AC17,X)     ; Use phase offsets zero, two and four for waiting, countdown and release.
```

### 01:AC1D

Bypass ordered retirement on a negative signal.

```asm
; Source    M   X   Instruction       Interpretation
01:AC1D   8   8   LDA $7FCD51
01:AC21   8   8   BPL $01:AC28      ; Nonnegative values enter the predecessor handoff path.
01:AC23   8   8   LDA #$04
01:AC25   8   8   STA $02           ; Schedule release phase four directly. This path skips the effect and countdown.
01:AC27   8   8   RTS
```

### 01:AC28

Wait for the preceding segment's completion flag.

```asm
; Source    M   X   Instruction       Interpretation
01:AC28   8   8   LDA $0B
01:AC2A   8   8   BEQ $01:AC3C      ; The root has no predecessor and starts immediately.
01:AC2C   8   8   REP #$10
01:AC2E   8  16   LDX $3A           ; Load the saved slot pointer in word X.
01:AC30   8  16   LDA $003D,X       ; Read predecessor +$3D through the low WRAM mirror.
01:AC33   8  16   SEP #$10          ; Restore byte indexes without modifying the tested Z flag.
01:AC35   8   8   BNE $01:AC3C      ; A nonzero flag starts this segment's effect.
01:AC37   8   8   JSL $00D859       ; Otherwise request visibility and keep waiting. No local timeout or ID guard appears here.
01:AC3B   8   8   RTS
```

### 01:AC3C

Start one retirement interval.

```asm
; Source    M   X   Instruction       Interpretation
01:AC3C   8   8   JSL $08E0F0       ; The shared effect service attempts allocation at the current integer position. The caller does not branch on allocation success.
01:AC40   8   8   LDA #$0A
01:AC42   8   8   STA $3C           ; Set ten admitted countdown passes.
01:AC44   8   8   LDA #$02
01:AC46   8   8   STA $02           ; Select retirement phase two.
01:AC48   8   8   RTS
```

### 01:AC49

Pass the release signal along the chain.

```asm
; Source    M   X   Instruction       Interpretation
01:AC49   8   8   DEC $3C
01:AC4B   8   8   BNE $01:AC55      ; Wait while the decremented countdown is nonzero.
01:AC4D   8   8   LDA #$01
01:AC4F   8   8   STA $3D           ; Set this slot's handoff byte so its successor can start.
01:AC51   8   8   LDA #$04
01:AC53   8   8   STA $02           ; Select cleanup on the next dispatch.
01:AC55   8   8   RTS
```

### 01:AC56

Release the actor.

```asm
; Source    M   X   Instruction       Interpretation
01:AC56   8   8   JSL $00DB4B       ; The release service widens X and does not erase +$3D.
```

### 01:AC5A

Return after cleanup.

```asm
; Source    M   X   Instruction       Interpretation
01:AC5A   8  16   RTS               ; Return to the actor entry with byte A and word indexes.
```

### 01:AC5B

Select the signed XY pair and extend nonnegative X.

```asm
; Source    M   X   Instruction       Interpretation
01:AC5B   8   8   PHP               ; Save status. Both reviewed callers have byte indexes.
01:AC5C   8   8   SEP #$20
01:AC5E   8   8   LDA $1F
01:AC60   8   8   ASL A
01:AC61   8   8   AND #$3E          ; Use twice the low five heading bits, an even offset from zero through $3E.
01:AC63   8   8   TAX
01:AC64   8   8   LDA $BABD,X       ; Load signed X from a two-byte pair at DBR:$BABD + X.
01:AC67   8   8   BMI $01:AC6E      ; Negative values require an $FF high byte.
01:AC69   8   8   XBA
01:AC6A   8   8   LDA #$00
01:AC6C   8   8   BRA $01:AC71      ; After XBA, zero is ready to become the high byte.
```

### 01:AC6E

Sign-extend X, add the anchor and begin signed Y lookup.

```asm
; Source    M   X   Instruction       Interpretation
01:AC6E   8   8   XBA               ; Move a negative X byte into the hidden high accumulator before loading $FF.
01:AC6F   8   8   LDA #$FF
01:AC71   8   8   XBA               ; Swap the original X byte back below its extension.
01:AC72   8   8   REP #$20
01:AC74  16   8   CLC
01:AC75  16   8   ADC $35
01:AC77  16   8   STA $05           ; Store the sum of the signed offset and anchor as integer X.
01:AC79  16   8   SEP #$20
01:AC7B   8   8   LDA $BABE,X       ; Read signed Y from the second byte of the same pair.
01:AC7E   8   8   BMI $01:AC85      ; Extend negative Y with $FF.
01:AC80   8   8   XBA
01:AC81   8   8   LDA #$00
01:AC83   8   8   BRA $01:AC88      ; Use zero as the high byte for nonnegative Y.
```

### 01:AC85

Complete integer Y without altering the fraction.

```asm
; Source    M   X   Instruction       Interpretation
01:AC85   8   8   XBA               ; Save the negative Y byte across the high-byte fill.
01:AC86   8   8   LDA #$FF
01:AC88   8   8   XBA               ; Reassemble the signed offset.
01:AC89   8   8   REP #$20
01:AC8B  16   8   CLC
01:AC8C  16   8   ADC $37
01:AC8E  16   8   STA $08           ; Write anchor Y plus offset, preserving +$07.
01:AC90  16   8   PLP               ; Restore the caller's status.
```

### 01:AC91

Return from placement.

```asm
; Source    M   X   Instruction       Interpretation
01:AC91   8   8   RTS               ; Return to initialization or the common active tail.
```

### 01:AC92

Shift the direction history in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
01:AC92   8   8   PHP
01:AC93   8   8   REP #$30          ; Use word A, X and Y for the block move. Save bank and indexes on the stack.
01:AC95  16  16   PHB
01:AC96  16  16   PHX
01:AC97  16  16   PHY
01:AC98  16  16   LDA #$001E        ; The MVN count is length minus one. $001E transfers 31 bytes.
01:AC9B  16  16   LDX #$CD56        ; Source starts at $7F:CD56.
01:AC9E  16  16   LDY #$CD55        ; Destination starts one byte earlier at $7F:CD55.
01:ACA1  16  16   MVN $7F,$7F       ; Copy up through source $CD74 and destination $CD73. The offered angle now occupies indices 30 and 31.
01:ACA4  16  16   PLY
01:ACA5  16  16   PLX
01:ACA6  16  16   PLB               ; Restore DBR after the block move.
01:ACA7  16  16   PLP               ; Restore the original widths.
```

### 01:ACA8

Return from the history shift.

```asm
; Source    M   X   Instruction       Interpretation
01:ACA8   8   8   RTS               ; The tip resumes with byte A and indexes.
```

### 01:ACA9

Initialize the complete 32-byte history.

```asm
; Source    M   X   Instruction       Interpretation
01:ACA9   8   8   PHP
01:ACAA   8   8   SEP #$30
01:ACAC   8   8   LDX #$1F          ; Start at index 31.
01:ACAE   8   8   LDA #$10
01:ACB0   8   8   STA $7FCD55,X     ; Store heading sixteen in the shared bank.
01:ACB4   8   8   DEX
01:ACB5   8   8   BPL $01:ACB0      ; Loop through index zero, stopping at byte index $FF.
01:ACB7   8   8   PLP               ; Restore caller status.
```

### 01:ACB8

Return from the root-only initializer.

```asm
; Source    M   X   Instruction       Interpretation
01:ACB8   8   8   RTS               ; The caller widens A for its anchor copy.
```

### 00:DB4B

Check exactly what the shared release erases.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10
00:DB4F   8  16   LDX $0C           ; Load the optional word at +$0C.
00:DB51   8  16   BEQ $00:DB5C      ; A null association bypasses the separate bank $7E write.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB
00:DB58   8  16   STZ $0000,X       ; Clear the associated byte in bank $7E when the pointer is nonzero.
00:DB5B   8  16   PLB
00:DB5C   8  16   REP #$20
00:DB5E  16  16   STZ $00           ; Clear actor status and routine together.
00:DB60  16  16   STZ $02           ; Clear phase and substate.
00:DB62  16  16   STZ $0E           ; Clear +$0E..+$0F. The handoff byte and angular rate survive this release.
00:DB64  16  16   SEP #$20          ; Return byte A with word indexes.
00:DB66   8  16   RTL
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/levels/x2-event-review.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-actor-mecha-arm.md`

## Open questions

- The 13-stage placement inventory contains no direct type 3 ID $01 record. The confirmed spawn code at $01:AB40 presupposes an existing segment and writes only nonzero variants. No external zero-variant initializer or runtime instance is established. The source is insufficient to assign an enemy name.
- Immediate ID-one writes at $08:C3F8 and $08:DFD9 are false leads for root creation. The surrounding calls allocate other pools at $0B48 and $1518, not the $0D18 type 3 pool. Indirect producers and other paths remain possible.
- The reviewed Mecha Arm code also uses part of $7F:CD50 onward. Its six cumulative angle words are a different layout. Shared addresses alone do not identify this actor or show that the controllers coexist.
- The tip reads +$3E before any explicit tip-local zeroing in this path. The root clears its own word and local cleanup leaves the upper slot fields intact. Initial rate on a reused slot and the lifetime of the predecessor handoff under slot reuse need live evidence.
- The response count tracks returned nonzero values, not a verified number of shots or points of damage. No emulator, per-stage timing, asset availability, rendering, or XSharp behavior comparison was run.
