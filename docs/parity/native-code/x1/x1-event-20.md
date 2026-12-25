# X1 — Storm Eagle room crossing, camera lock and slot retries

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Type 2 ID $20 is placed in stage 05 at record 105 ($85:94CC, 7040,160) and stage 10 at record 56 ($85:A21B, 4224,624). Both have subtype 0 and flags 4. Each entrance is 32 pixels right of its camera lock. A first sample past the boundary retires immediately. A later strict crossing sets bounds, holds the player, increments the pending byte and tests alignment on the same update. Alignment uses live camera left and its upper bound. A full enemy pool or misaligned camera retries the final phase without repeating the hold. Success activates enemy $52 and retires only the event. The body has its own dispatch.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 slot at direct page D | +$00 | 1 | Active byte. The scanner skips zero and the reset clears it with the phase byte. | `80:D3B9`, `82:839A` |
| Type 2 slot at direct page D | +$01 | 1 | Even byte offset into three words. Zero tests initial eligibility, 2 waits for crossing and 4 retries alignment and allocation. | `87:FD4F`, `87:FD5C`, `87:FDA5`, `82:839A` |
| Type 2 slot at direct page D | +$02 | 2 | Additional cleared slot bytes. No selector test on these bytes appears in this room handler. | `82:839C` |
| Type 2 slot at direct page D | +$05 | 2 | Unsigned integer crossing coordinate in pixels. The two placed values are 7040 and 4224. No local Y, subtype or placement-flag test occurs. | `87:FD60`, `87:FD6E` |
| Type 2 slot at direct page D | +$0A | 1 | Event ID $20. Used by the shared type 2 scanner and left intact by retirement. | `80:D3BD` |
| Type 2 slot at direct page D | +$0E | 2 | Trailing two bytes within a 16-byte slot. Reset together on retirement. | `82:839E` |
| Low WRAM | $0BAD | 2 | Integer player X in pixels, compared with an unsigned strict boundary on both entrance checks. | `87:FD62`, `87:FD70` |
| Low WRAM | $1F7A | 1 | Unsigned stage number. Values below 9 select the regular lock and values 9 or higher select the alternate lock. | `87:FD76`, `87:FD79` |
| Low WRAM | $1E4D | 2 | Current camera left in integer pixels. Only equality qualifies for a pool search. | `87:FDA9` |
| Low WRAM | $1E5E | 2 | Lower bound of camera left, set to the same value as the upper bound. | `87:FD83`, `87:FD97` |
| Low WRAM | $1E60 | 2 | Upper bound of camera left. Written once on crossing and read again on each alignment retry. | `87:FD80`, `87:FD94`, `87:FDAC` |
| Low WRAM | $1E68 | 2 | One vertical camera bound set to 47 on the regular path only. | `87:FD8C` |
| Low WRAM | $1E6E | 2 | The paired vertical camera bound also set to 47 on the regular path only. | `87:FD89` |
| Low WRAM | $0BAA | 1 | Player control value $1E written at room hold. | `84:9FE8` |
| Low WRAM | $0BAB | 1 | Adjacent control byte cleared during hold. | `84:9FEB` |
| Low WRAM | $0C16 | 1 | Additional player control byte written as $1E by this helper. | `84:9FEE` |
| Low WRAM | $1F49 | 1 | Room pending byte. Incremented on the crossing path, retained on either retry and zeroed on successful assignment. | `87:FDA0`, `87:FDBF` |
| Enemy slot at X | +$00 | 2 | Availability requires both initial bytes zero. Only the first byte is incremented on reservation. There are 15 slots from $0E68 in $40-byte steps. | `82:8323`, `82:8326`, `82:832D`, `82:8331`, `87:FDB7` |
| Enemy slot | +$0A | 1 | Enemy ID $52 stored through X and later read from the enemy direct page for body dispatch. | `87:FDBC`, `80:D556` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5F0` | `96 F6` | `80` | `80:F696` | `80:D3C1` | Word at $80:F5B0 plus twice event ID $20. Program bank $80 supplies the bank byte. |
| `80:F697` | `4F FD 87` | encoded | `87:FD4F` | `80:F696` | Long-call operand of the type 2 event veneer. |
| `87:FD54` | `5A FD` | `87` | `87:FD5A` | `87:FD51` | Initial eligibility at byte offset 0 in the three-word table in program bank $87. |
| `87:FD56` | `6C FD` | `87` | `87:FD6C` | `87:FD51` | Strict crossing at byte offset 2 in the three-word table in program bank $87. |
| `87:FD58` | `A7 FD` | `87` | `87:FDA7` | `87:FD51` | Alignment and retry at byte offset 4 in the three-word table in program bank $87. |
| `87:FD69` | `98 83 82` | encoded | `82:8398` | `87:FD68` | Tail jump when player X is already past the event on admission. |
| `87:FD9D` | `E6 9F 84` | encoded | `84:9FE6` | `87:FD9C` | One-time player hold on the strict crossing. |
| `87:FDB2` | `21 83 82` | encoded | `82:8321` | `87:FDB1` | First-free enemy search after horizontal alignment. |
| `87:FDC3` | `98 83 82` | encoded | `82:8398` | `87:FDC2` | Tail jump on successful activation of the boss. |
| `80:F997` | `61 FB` | `80` | `80:FB61` | `80:D55A` | Body directory word at $80:F8F3 plus twice enemy ID $52. |
| `80:FB62` | `5C D8 87` | encoded | `87:D85C` | `80:FB61` | Enemy veneer for Storm Eagle, independent of the room event veneer. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D3B1

Scan native type 2 event slots and call the selected veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20          ; Use a word accumulator to load the initial direct page.
80:D3B3  16   8   LDA #$1D08        ; Start at low RAM $1D08.
80:D3B6  16   8   TCD               ; Set D to the current event slot. The loop returns here with the next address in A.
80:D3B7  16   8   SEP #$30          ; Normalize both widths to bytes before every dispatch.
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; Skip the handler when the first slot byte is zero.
80:D3BD   8   8   LDA $0A           ; Read the event ID at slot offset $0A.
80:D3BF   8   8   ASL A             ; Convert the byte ID to a two-byte directory offset. ID $20 indexes $40.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; Call through the program-bank table. Entry $80:F5F0 selects the Storm Eagle veneer.
```

### 80:D3C4

Advance to the next 16-byte event slot regardless of return widths.

```asm
; Source    M   X   Instruction       Interpretation
80:D3C4   8   8   REP #$21          ; Force a word accumulator and clear carry. This example follows the skipped-slot path. Handler return widths can differ.
80:D3C6  16   8   TDC               ; Recover the current slot base from D.
80:D3C7  16   8   ADC #$0010        ; Advance by $10 bytes.
80:D3CA  16   8   CMP #$1E08        ; Compare to the exclusive end $1E08.
80:D3CD  16   8   BCC $80:D3B6      ; Loop through 16 slots. The next iteration normalizes the index width before using X.
80:D3CF  16   8   SEP #$30          ; Restore byte registers on loop exit.
80:D3D1   8   8   RTS
```

### 80:F696

Enter the Storm Eagle room event.

```asm
; Source    M   X   Instruction       Interpretation
80:F696   8   8   JSL $87FD4F       ; Long-call the event root with D on the slot and M8/X8 from the scanner.
```

### 80:F69A

Return to the type 2 scanner.

```asm
; Source    M   X   Instruction       Interpretation
80:F69A  16   8   RTS               ; RTS is independent of register widths. The illustrated M16/X8 path waits for a strict crossing.
```

### 87:FD4F

Select the event phase from three program-bank words.

```asm
; Source    M   X   Instruction       Interpretation
87:FD4F   8   8   LDX $01           ; Read the phase byte as a ready-made offset of 0, 2 or 4.
87:FD51   8   8   JMP ($FD54,X)     ; Jump within bank $87. No local range check precedes the lookup.
```

### 87:FD5A

Arm the crossing check or reject an already passed entrance.

```asm
; Source    M   X   Instruction       Interpretation
87:FD5A   8   8   LDA #$02
87:FD5C   8   8   STA $01           ; Install phase 2 before making the first comparison.
87:FD5E   8   8   REP #$20          ; Use full integer X words. X and Y registers stay narrow.
87:FD60  16   8   LDA $05
87:FD62  16   8   CMP $0BAD         ; Compare event X against player X as unsigned words.
87:FD65  16   8   BCC $87:FD68      ; Carry clear means the player is already strictly right of the event. Retire without taking control.
87:FD67  16   8   RTL               ; Equality or an earlier player position leaves phase 2 armed.
```

### 87:FD68

Retire an event that was already passed on its first update.

```asm
; Source    M   X   Instruction       Interpretation
87:FD68  16   8   JML $828398       ; Tail-call the shared slot reset. No hold, bounds or pending-counter writes occur on this path.
```

### 87:FD6C

Wait for the first strict crossing after admission.

```asm
; Source    M   X   Instruction       Interpretation
87:FD6C   8   8   REP #$20
87:FD6E  16   8   LDA $05           ; Read the current event integer X again.
87:FD70  16   8   CMP $0BAD         ; Compare against the current player X, independent of Y.
87:FD73  16   8   BCC $87:FD76      ; Only a strictly larger player X enters the camera and hold path.
87:FD75  16   8   RTL               ; Remain armed at equality or to the left.
```

### 87:FD76

Select the regular-stage camera lock for stage numbers below 9.

```asm
; Source    M   X   Instruction       Interpretation
87:FD76  16   8   LDX $1F7A         ; Load the stage as one byte while A remains 16-bit.
87:FD79  16   8   CPX #$09
87:FD7B  16   8   BCS $87:FD91      ; An unsigned stage number of 9 or greater uses the alternate horizontal lock.
87:FD7D  16   8   LDA #$1B60
87:FD80  16   8   STA $1E60         ; Write maximum camera left as 7008.
87:FD83  16   8   STA $1E5E         ; Write the same minimum camera left.
87:FD86  16   8   LDA #$002F
87:FD89  16   8   STA $1E6E         ; Set one vertical bound to 47.
87:FD8C  16   8   STA $1E68         ; Set the other vertical bound to 47.
87:FD8F  16   8   BRA $87:FD9A      ; Skip the alternate lock and converge on the player hold.
```

### 87:FD91

Lock the refight camera horizontally.

```asm
; Source    M   X   Instruction       Interpretation
87:FD91  16   8   LDA #$1060
87:FD94  16   8   STA $1E60         ; Set maximum camera left to 4192.
87:FD97  16   8   STA $1E5E         ; Set minimum camera left to 4192. Existing vertical bounds are untouched.
```

### 87:FD9A

Request the hold once, then enter alignment on the same update.

```asm
; Source    M   X   Instruction       Interpretation
87:FD9A  16   8   SEP #$20          ; Narrow the accumulator for player-state writes.
87:FD9C   8   8   JSL $849FE6       ; Call the player hold helper before marking the room pending.
87:FDA0   8   8   INC $1F49         ; Increment the pending byte modulo 256. This is not an unconditional store of 1.
87:FDA3   8   8   LDA #$04
87:FDA5   8   8   STA $01           ; Set phase 4 and fall straight into its checks. A retry begins there without a second hold.
```

### 84:9FE6

Set the three player control bytes used by this hold.

```asm
; Source    M   X   Instruction       Interpretation
84:9FE6   8   8   LDA #$1E
84:9FE8   8   8   STA $0BAA         ; Write the primary control byte as $1E.
84:9FEB   8   8   STZ $0BAB         ; Clear the adjacent byte.
84:9FEE   8   8   STA $0C16         ; Write $1E to the additional player control field. No release occurs in the event.
84:9FF1   8   8   RTL
```

### 87:FDA7

Test horizontal camera equality before looking for a boss slot.

```asm
; Source    M   X   Instruction       Interpretation
87:FDA7   8   8   REP #$20          ; Both the phase-4 dispatch and the initial fallthrough enter with byte registers.
87:FDA9  16   8   LDA $1E4D         ; Read the live integer camera left.
87:FDAC  16   8   CMP $1E60         ; Compare to the current upper horizontal bound, rather than recomputing a stage constant.
87:FDAF  16   8   BNE $87:FDC6      ; On any mismatch return with the event pending. No vertical alignment test or player recheck occurs.
87:FDB1  16   8   JSL $828321       ; Search the enemy pool. This call changes the widths to M8/X16 on both outcomes.
```

### 82:8321

Search the fifteen 64-byte enemy slots in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
82:8321  16   8   REP #$30          ; Widen the accumulator and both indices.
82:8323  16  16   LDX #$0E68        ; Start the candidate base at $0E68.
82:8326  16  16   LDA $0000,X       ; Check a complete word at candidate offsets 0 and 1.
82:8329  16  16   BEQ $82:833B      ; Only a zero word qualifies. X remains at the first qualifying base.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Skip a busy candidate by adding 64 bytes.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228        ; Stop before $1228, the first position outside this pool.
82:8334  16  16   BCC $82:8326      ; Repeat through the last candidate at $11E8.
82:8336  16  16   SEP #$20          ; Restore byte A, leaving X wide.
82:8338   8  16   LDA #$01          ; Signal exhaustion with A equal to 1 and Z clear.
82:833A   8  16   RTL
```

### 82:833B

Return a free slot without reserving it.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z while keeping X wide. The caller owns the actual activation write.
82:833D   8  16   RTL
```

### 87:FDB5

Activate enemy $52 only after a successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
87:FDB5   8  16   BNE $87:FDC6      ; A clear zero flag means the search failed. Retry in phase 4 on a later update.
87:FDB7   8  16   INC $0000,X       ; Increment the free slot active byte from zero to one using the 16-bit base in X.
87:FDBA   8  16   LDA #$52          ; Select enemy ID $52.
87:FDBC   8  16   STA $000A,X       ; Write the enemy ID at +$0A. The event does not copy its position into the enemy slot here.
87:FDBF   8  16   STZ $1F49         ; Clear the entire pending byte only after activation and ID assignment.
87:FDC2   8  16   JML $828398       ; Tail-call slot retirement with D still on the event, independent of the enemy base in X.
```

### 87:FDC6

Keep the event active while waiting.

```asm
; Source    M   X   Instruction       Interpretation
87:FDC6  16   8   RTL               ; RTL accepts either the camera mismatch path at M16/X8 or the exhausted pool path at M8/X16.
```

### 82:8398

Retire the current direct-page slot with three word clears.

```asm
; Source    M   X   Instruction       Interpretation
82:8398  16   8   REP #$20          ; Widen A regardless of the incoming path. Shown from the already-passed case.
82:839A  16   8   STZ $00           ; Clear the active and phase bytes together.
82:839C  16   8   STZ $02           ; Clear offsets 2 and 3.
82:839E  16   8   STZ $0E           ; Clear offsets $0E and $0F. Coordinates and event ID remain outside these writes.
82:83A0  16   8   SEP #$20          ; Narrow A before returning directly to the veneer.
82:83A2   8   8   RTL
```

### 80:D556

Resolve the installed enemy ID through the separate body table.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Read the activated body ID in the enemy dispatch context.
80:D558   8   8   ASL A             ; Double $52 to index the word at offset $A4.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Jump through the bank-$80 enemy directory to the body veneer. This is a separate dispatch from event execution.
```

### 80:FB61

Forward the enemy update to Storm Eagle.

```asm
; Source    M   X   Instruction       Interpretation
80:FB61   8   8   JSL $87D85C       ; Enter the actual boss body at $87:D85C. This call does not belong to the event handler itself.
80:FB65   8   8   RTS               ; Return to the enemy caller. RTS has no width-dependent operand.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/bosses/review/X1-StormEagle.md`
- `docs/bosses/encounters/X1-StormEagle.md`
- `XSharp.Bosses.X1/EagleRoom.cs`
- `XSharp.Bosses.X1/Controllers/StormEagleControl.cs`
- `XSharp.Tests/X1StormEagleControlTests.cs`
- `tests/XSharp.LevelSmoke/EagleSmoke.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/05.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/10.xlevel`

## Open questions

- The documented XSharp route requires the X1 boss module. EagleRoom checks the regular campaign clear condition before locking the player and initializes the actor using the event origin and slot fractions. This event handler itself has no clear check or coordinate copy. The body admission and later positioning are separate concerns.
- The native stage branch tests stage >= 9, while EagleRoom selects a refight only for stage 10. The two observed placements agree. StormEagleRoomControl compares against its requested constant while the native retry rereads $1E60. An externally changed bound could distinguish them.
- The room logic checks horizontal equality only. The event activation window before its first update, scheduling relative to the new body, the wider meaning of the hold bytes and effects of concurrent camera owners are not dynamically verified. No emulator or project tests were run.
