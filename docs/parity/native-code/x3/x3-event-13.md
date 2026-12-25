# X3 — Neon Tiger flag and one-shot camera limit request

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Type 2 ID $13 uses table word $80:F6F5 ($F6CF + 2*$13) to reach the sole veneer at $80:F761. The dispatcher uses 8-bit A and indices, and D points at a 16-byte slot in $1D18..$1E17. On the first visit, the event retires unless bit 6 of $1FC4 is set. Later visits skip that check. A strictly greater unsigned player X immediately requests both horizontal and both vertical bounds at the current scroll, increments byte $1F36 and retires without rearming the marker. Equality remains on the camera-range path. A separate Neon Tiger actor path reads the same bit and writes $FF to the same byte on ordinary completion. This establishes a shared flag, not a call from the boss to this event.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 slot at D | +$01 | 1 | Zero requires the initial progress test. One is retained while the slot stays in range. $02:D928 clears it as part of the word beginning at +$00. | `39:BF4B`, `39:BF4F`, `39:BF58` |
| Type 2 slot at D | +$05 | 2 | Integer event X in pixels, little-endian. Compared unsigned to the player's integer X. The camera reader stores the low byte and masks the high byte to five bits at $00:DF6B..DF72. | `39:BF5E`, `39:BF82` |
| Type 2 slot at D | +$08 | 2 | Integer event Y in pixels. Used indirectly by $02:D58A only after the comparison fails to activate the event. | `39:BF82` |
| Type 2 slot at D | +$0C | 2 | For camera-streamed records the loader stores the source marker address at $00:DF7C. A nonzero word is interpreted as a bank-$7E address by the rearm path. The direct clear paths bypass it. | `39:BF88`, `39:BF58`, `39:BF7C` |
| Low WRAM | $09DD | 2 | Integer player X in pixels. The trigger condition is strictly player X greater than event X, with no previous-X requirement. | `39:BF60`, `39:BF63` |
| Low WRAM | $1FC4 | 1 | Progress byte shared with the ordinary Neon Tiger completion path. Bit 6 alone is relevant to the type 2 gate. | `39:BF51`, `39:BF54`, `13:DCE6`, `13:E3AA` |
| Low WRAM | $1F36 | 1 | Transition byte. The type 2 activation and the ordinary actor completion each use byte INC. They are separate control paths. | `39:BF79`, `13:E3AD` |
| Low WRAM | $1FDA | 1 | The stage $0C rematch updates bit 3 here. This byte is not used to admit the type 2 event. | `13:E3B8` |
| Primary camera ($1E58) | +$05 | 2 | Current integer scroll X in pixels at $1E5D, copied into both requested X limits. | `39:BF65` |
| Primary camera ($1E58) | +$08 | 2 | Current integer scroll Y in pixels at $1E60, copied into both requested Y limits. | `39:BF6E` |
| Primary camera ($1E58) | +$16 | 2 | Requested left bound in pixels at $1E6E. The camera pass compares it to the effective left bound at $00:E379. | `39:BF6B` |
| Primary camera ($1E58) | +$18 | 2 | Requested right bound in pixels at $1E70, read at $00:E3B9. | `39:BF68` |
| Primary camera ($1E58) | +$20 | 2 | Requested top bound in pixels at $1E78, read at $00:E3F9. | `39:BF74` |
| Primary camera ($1E58) | +$26 | 2 | Requested bottom bound in pixels at $1E7E, read at $00:E43C. | `39:BF71` |
| Neon Tiger actor at D | +$02 | 1 | Even byte displacement into the room-entry table. Zero selects the separate actor progress check. | `13:DCD5`, `13:DCD7` |
| Neon Tiger actor at D | +$3A | 1 | Even byte displacement into the three-word defeat table. Four selects the progress-writing step. | `13:E38D`, `13:E38F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F762` | `4B BF 39` | encoded | `39:BF4B` | `80:F761` | Only long-call veneer for ID $13. The program-bank table word at $80:F6F5 resolves to this JSL's opcode at $80:F761. |
| `39:BF59` | `28 D9 02` | encoded | `02:D928` | `39:BF58` | Immediate retirement after failed admission, with no source marker write. |
| `39:BF7D` | `28 D9 02` | encoded | `02:D928` | `39:BF7C` | Retirement after the successful coordinate trigger, also without marker rearm. |
| `39:BF83` | `8A D5 02` | encoded | `02:D58A` | `39:BF82` | Camera-relative range check. The helper returns byte A and carries the comparison result. |
| `39:BF89` | `17 D9 02` | encoded | `02:D917` | `39:BF88` | Out-of-range tail transfer to marker rearm and slot retirement. |
| `13:DCE1` | `CF D8 04` | encoded | `04:D8CF` | `13:DCE0` | Room entry checks whether the actor belongs to the rematch stage. |
| `13:E3A3` | `CF D8 04` | encoded | `04:D8CF` | `13:E3A2` | The same stage comparison controls which progress byte changes. |
| `13:E3B3` | `E1 D8 04` | encoded | `04:D8E1` | `13:E3B2` | Rematch-only transition helper. No event allocation is implied. |
| `13:E3BC` | `28 D9 02` | encoded | `02:D928` | `13:E3BB` | The actor also uses the common retirement tail with its own D. |
| `13:DCDA` | `E0 DC` | `13` | `13:DCE0` | `13:DCD7` | First room-admission entry, offset zero in the bank-$13 word table. |
| `13:DCEC` | `A2 E3` | `13` | `13:E3A2` | `13:DCEB` | Jump within bank $13 when the progress bit was already set. |
| `13:E396` | `A2 E3` | `13` | `13:E3A2` | `13:E38F` | Final defeat entry at displacement four in the table based at $13:E392. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F761

Call the bank-$39 event and return to the slot scanner.

```asm
; Source    M   X   Instruction       Interpretation
80:F761   8   8   JSL $39BF4B       ; The 35-entry table at $80:F6CF has one word $F761 for ID $13. Both $80:DB6D and $80:DB8E use the doubled slot ID with 8-bit registers.
80:F765   8   8   RTS               ; RTS follows the long return. The shown byte index mode applies to the ordinary path. The rearm helper can return with 16-bit indices, which do not affect this instruction.
```

### 39:BF4B

Check the progress flag once per initialized slot.

```asm
; Source    M   X   Instruction       Interpretation
39:BF4B   8   8   LDA $01           ; Read the slot's local initialization byte. The dispatch loop sets M=X=8 at $80:DB63 or $80:DB84.
39:BF4D   8   8   BNE $39:BF5C      ; Any nonzero value proceeds straight to the coordinate comparison.
39:BF4F   8   8   INC $01           ; Advance from zero to one before testing progress.
39:BF51   8   8   LDA $1FC4         ; Read the same progress byte used by the Neon Tiger actor at $13:DCE6.
39:BF54   8   8   AND #$40          ; Only bit 6 gates this event. The source parameter at +$0B is not used.
39:BF56   8   8   BNE $39:BF5C      ; A set flag admits the coordinate check on this same visit.
39:BF58   8   8   JML $02D928       ; Clear the slot via $02:D928. This entry skips the marker rearm at $02:D917.
```

### 39:BF5C

Apply a strict horizontal threshold before considering camera range.

```asm
; Source    M   X   Instruction       Interpretation
39:BF5C   8   8   REP #$20          ; Use a 16-bit accumulator for the comparison and all four camera requests. Indices remain byte-sized.
39:BF5E  16   8   LDA $05           ; Read the event's integer X word, with no fractional component.
39:BF60  16   8   CMP $09DD         ; Compare event X against player X in that order.
39:BF63  16   8   BCS $39:BF80      ; Unsigned event X greater than or equal to player X goes to the range check. There is no Y test on the activation path.
39:BF65  16   8   LDA $1E5D         ; Take the current integer camera X, rather than the marker or player X.
39:BF68  16   8   STA $1E70         ; Request the right boundary first.
39:BF6B  16   8   STA $1E6E         ; Request the left boundary at the identical position.
39:BF6E  16   8   LDA $1E60         ; Read current integer camera Y.
39:BF71  16   8   STA $1E7E         ; Request the bottom boundary.
39:BF74  16   8   STA $1E78         ; Request the top boundary. These four stores leave the effective limits at $1E66..$1E6D untouched.
39:BF77  16   8   SEP #$20          ; Return to byte A before modifying the transition state.
39:BF79   8   8   INC $1F36         ; Increment $1F36 modulo 256. This is not a constant assignment. A nonzero value also bypasses command recognition at $04:A8C8.
39:BF7C   8   8   JML $02D928       ; Retire after the four requests and the increment, without clearing the source marker.
```

### 39:BF80

Retain a nearby marker or rearm an out-of-range one.

```asm
; Source    M   X   Instruction       Interpretation
39:BF80  16   8   SEP #$20          ; Arrive with word A from the comparison. Restore byte A before the long call.
39:BF82   8   8   JSL $02D58A       ; $02:D58A compares unsigned wrapped (slot X - scroll X + $40) against $0180 first, then (slot Y - scroll Y + $40) against $0160. Both must be strictly below their limits.
39:BF86   8   8   BCC $39:BF8C      ; Carry clear keeps the initialized slot. In signed pixel differences, X is in [-64, 320) and Y in [-64, 288).
39:BF88   8   8   JML $02D917       ; Carry set enters $02:D917, which clears one byte at $7E:(slot +$0C) for a nonzero marker word, then clears slot words at +$00, +$02 and +$0E through $02:D928.
```

### 39:BF8C

Keep the event resident.

```asm
; Source    M   X   Instruction       Interpretation
39:BF8C   8   8   RTL               ; Return to the veneer without changing the marker or clearing the slot. Subsequent visits skip the initial progress gate.
```

### 13:DCD5

Identify the separate actor's room admission path.

```asm
; Source    M   X   Instruction       Interpretation
13:DCD5   8   8   LDX $02           ; In the Neon Tiger actor, D is an actor record, not the 16-byte event slot. Its +$02 byte selects an entry subphase.
13:DCD7   8   8   JMP ($DCDA,X)     ; Index the three program-bank words at $DCDA with byte offsets $00, $02 or $04. The first entry selects $DCE0.
```

### 13:DCE0

Compare Neon Tiger admission with the event's bit test.

```asm
; Source    M   X   Instruction       Interpretation
13:DCE0   8   8   JSL $04D8CF       ; $04:D8CF compares the current stage byte at $1FAE with $0C and returns its flags.
13:DCE4   8   8   BEQ $13:DCEE      ; Stage $0C follows a different admission route, bypassing this BIT.
13:DCE6   8   8   BIT $1FC4         ; Byte BIT copies bit 6 of $1FC4 into V independently of the accumulator mask.
13:DCE9   8   8   BVC $13:DCFE      ; A clear bit continues toward the ordinary encounter at $DCFE.
13:DCEB   8   8   JMP $E3A2         ; A set bit skips to the actor's completion branch. This path does not invoke the type 2 veneer.
```

### 13:E38D

Identify the actor's final completion step.

```asm
; Source    M   X   Instruction       Interpretation
13:E38D   8   8   LDX $3A           ; Read the actor defeat subphase as a byte offset.
13:E38F   8   8   JMP ($E392,X)     ; The three words at $E392 select $E398, $E39E and $E3A2 for offsets $00, $02 and $04.
```

### 13:E3A2

Verify the ordinary writer of the progress byte.

```asm
; Source    M   X   Instruction       Interpretation
13:E3A2   8   8   JSL $04D8CF       ; Test stage $0C again, including when entered directly from $DCEB.
13:E3A6   8   8   BEQ $13:E3B2      ; The rematch bypasses the $1FC4 assignment and this increment.
13:E3A8   8   8   LDA #$FF
13:E3AA   8   8   STA $1FC4         ; Normal completion stores $FF, setting the event's bit 6 along with every other bit.
13:E3AD   8   8   INC $1F36         ; The actor separately increments the transition byte. This is not evidence that both increments occur in one playthrough.
13:E3B0   8   8   BRA $13:E3BB      ; Jump to the actor's retirement tail.
```

### 13:E3B2

Contrast the rematch progress write and shared tail.

```asm
; Source    M   X   Instruction       Interpretation
13:E3B2   8   8   JSL $04D8E1       ; The stage $0C helper sets $1F36 to $80 before returning.
13:E3B6   8   8   LDA #$08
13:E3B8   8   8   TSB $1FDA         ; Set bit 3 of the rematch byte instead of writing $1FC4.
13:E3BB   8   8   JML $02D928       ; Retire the current actor via the common clear entry. The type 2 slot is not the direct page on this path.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/native-event-handlers.md`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x3-event-review.md`
- `tools/parity/extract_native_event_handlers.py`
- `MegaEDXCore/Research/mmx3-neon-tiger.json`
- `docs/parity/native-code/x3/x3-camera-scroll.md`
- `docs/parity/native-code/x3/x3-vertical-dash.md`
- `XSharp/Engine/Entities/NativeCameraBoundsControl.cs`
- `XSharp/Engine/Entities/CameraEventSpawner.cs`
- `XSharp/Engine/Entities/Triggers/PlayerCrossingTrigger.cs`

## Open questions

- No direct placement was found. Regenerating the inventory in memory from all 14 X3 level packages matched the stored inventory exactly, with zero ID $13 rows among 673 type 2 records across 15 streams including the alternate Doppler II route. This leaves dynamic creation unresolved. The direct small-slot allocations at $05:A2AB and $39:C0A0 install IDs $20 and $1B respectively.
- The Neon Tiger actor and this event are distinct. Shared progression state does not prove a stage placement, a runtime ordering between them or an enabled stage-clear route. Bit 6 is sampled only at event initialization. The ordinary completion path also changes other bits of $1FC4.
- The XSharp camera controller separates requested and effective limits. CameraEventSpawner handles a bounded type 2 pool and PlayerCrossingTrigger tracks sides, but this handler tests the current X ordering without requiring an observed side change. No dedicated ID $13 runtime mapping was established. These findings come from static review and package inspection only.
