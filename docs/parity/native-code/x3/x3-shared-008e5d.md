# X3 — Title player preparation, menu cursor and acceptance shot

$00:8E5D (headerless file offset $000E5D). A Start diversion reaches the title task in test_x3_boot_tail.py. D=0, DBR=$06, M=X=8. Local selector $39 addresses the word table at $00:8E19 through $00:8E16, with offsets 0, 2 and 4. The setup continuation follows the three memory clears in x3-shared-00b297. It runs the actual player dispatcher twice and gives that actor screen coordinates before the four actor scans in x3-actor-07. A cursor change translates both the player Y byte and a background transfer list. State four consumes a queued shot and only then the countdown. The earlier reset delay and menu exits are kept separate.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Main task | $39 | 1 | Title state 0 setup, 2 cursor, 4 shot and exit. The table is already reviewed in x3-shared-0081c0. | `00:8E5D`, `00:8F52`, `00:8FA4` |
| Main task | $3B | 1 | Cursor reload 240. The earlier acceptance site sets 60. An extra Start changes the countdown after actor processing. | `00:8F65`, `00:8FBD`, `00:8FC1`, `00:8FCA` |
| Main task | $3C | 1 | Cursor index shared by the Y and transfer selectors. | `00:8F52`, `00:8F5B` |
| WRAM | $1FAE | 1 | Temporary stage $11, restored to zero before the first player visit. | `00:8E7D`, `00:8E96` |
| WRAM | $0040 | 1 | Deferred object task activity. | `00:8E89` |
| Player | $09D9 | 1 | Player phase. The title also initializes it to two through the ordinary dispatcher. | `00:8E8E`, `00:8E9C`, `00:8EB3` |
| Player | $09DD | 2 | Title player X integer, 32. | `00:8EC9` |
| Player | $09E0 | 2 | Title player Y integer. Navigation only updates its low byte. | `00:8ECF`, `00:8F58` |
| Player | $09FF | 1 | HP value 30 before the second player call. | `00:8EB0` |
| Player | $0A03 | 1 | Supplied floor contact bit. | `00:8EAB`, `00:8FA6` |
| WRAM | $00AD | 1 | Bit 4 can clear the acceptance countdown early. | `00:8FC3`, `00:8FC6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:830A` | `6E 81` | `00` | `00:816E` | `00:8309` | Multi-grant delay. |
| `00:8E62` | `4A 80 01` | encoded | `01:804A` | `00:8E61` | Palette with offset. |
| `00:8E68` | `5B 80 01` | encoded | `01:805B` | `00:8E67` | Palette from index zero. |
| `00:8E70` | `4A 80 01` | encoded | `01:804A` | `00:8E6F` | Palette with offset. |
| `00:8E76` | `7A B4` | `00` | `00:B47A` | `00:8E75` | Resource loader. |
| `00:8E79` | `62 81` | `00` | `00:8162` | `00:8E78` | Single grant. |
| `00:8E84` | `E0 B1` | `00` | `00:B1E0` | `00:8E83` | Deferred object worker. |
| `00:8E87` | `62 81` | `00` | `00:8162` | `00:8E86` | Wait for the worker. |
| `00:8E9D` | `00 80 04` | encoded | `04:8000` | `00:8E9C` | Player initialization. |
| `00:8EB4` | `00 80 04` | encoded | `04:8000` | `00:8EB3` | Player grounded visit. |
| `00:8EEB` | `59 DD` | `00` | `00:DD59` | `00:8EEA` | Presentation service. |
| `00:8EFB` | `91 86` | `00` | `00:8691` | `00:8EFA` | List four. |
| `00:8F00` | `91 86` | `00` | `00:8691` | `00:8EFF` | First selection. |
| `00:8F61` | `91 86` | `00` | `00:8691` | `00:8F60` | Selection plus $10. |
| `00:8F6A` | `2B 80 01` | encoded | `01:802B` | `00:8F69` | Command producer. |
| `00:8FAA` | `00 80 04` | encoded | `04:8000` | `00:8FA9` | Update the player before processing its shot. |
| `00:8FB0` | `9F DB` | `00` | `00:DB9F` | `00:8FAF` | Weapon walker. |
| `00:8FB3` | `07 DB` | `00` | `00:DB07` | `00:8FB2` | Small effects. |
| `00:8FB6` | `C0 DC` | `00` | `00:DCC0` | `00:8FB5` | Main actors. |
| `00:8FBB` | `59 DD` | `00` | `00:DD59` | `00:8FBA` | Presentation service. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:87F8` | `0307F8` | `00:8F55` | 3 | 1 | 1 | 3 | Three title player Y values. Indexing is not doubled here. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8307

Reset fallback, file $000307. Continue after the descending 27-byte default copy.

```asm
; Source    M   X   Instruction       Interpretation
00:8307   8   8   LDA #$1E          ; A=$1E is a grant count for $00:816E. A valid binding set skips these instructions via $00:82F8.
00:8309   8   8   JSR $816E         ; The scheduler suspends the caller for 30 additional grants before continuing at $00:830C.
```

### 00:8E5D

Prepare the title player, after the caller has cleared both the scene and the layouts.

```asm
; Source    M   X   Instruction       Interpretation
00:8E5D   8   8   LDX #$10
00:8E5F   8   8   LDY #$00
00:8E61   8   8   JSL $01804A       ; Copy palette list zero with starting color index $10.
00:8E65   8   8   LDY #$12
00:8E67   8   8   JSL $01805B       ; List $12 uses zero starting offset.
00:8E6B   8   8   LDX #$30
00:8E6D   8   8   LDY #$40
00:8E6F   8   8   JSL $01804A       ; List $40 starts at index $30.
00:8E73   8   8   LDY #$20
00:8E75   8   8   JSR $B47A         ; Run resource list $20 and yield once after the loader returns.
00:8E78   8   8   JSR $8162
00:8E7B   8   8   LDA #$11
00:8E7D   8   8   STA $1FAE         ; Temporary stage $11 with selector zero is for the object worker.
00:8E80   8   8   STZ $1F18
00:8E83   8   8   JSR $B1E0
00:8E86   8   8   JSR $8162
00:8E89   8   8   LDA $0040
00:8E8C   8   8   BNE $00:8E86      ; Poll slot $10 on successive grants.
00:8E8E   8   8   STZ $09D9         ; Clear the player phase and set bit 4 of $0A56.
00:8E91   8   8   LDA #$10
00:8E93   8   8   TSB $0A56
00:8E96   8   8   STZ $1FAE         ; Restore stage and checkpoint to zero before either player call.
00:8E99   8   8   STZ $1FB5
00:8E9C   8   8   JSL $048000       ; First visit. The title uses the normal dispatcher.
00:8EA0   8   8   INC $09E6         ; Increment player +$0E, clear action and step, then supply ground bit 2.
00:8EA3   8   8   STZ $09DA
00:8EA6   8   8   STZ $09DB
00:8EA9   8   8   LDA #$04
00:8EAB   8   8   STA $0A03
00:8EAE   8   8   LDA #$1E
00:8EB0   8   8   STA $09FF         ; Install 30 HP for this presentation.
00:8EB3   8   8   JSL $048000       ; Second visit. The resulting player phase is two.
00:8EB7   8   8   LDA #$40
00:8EB9   8   8   STA $0A41
00:8EBC   8   8   ORA #$32
00:8EBE   8   8   STA $09E9         ; Install $72 on the player after the dispatcher, independent of its previous value.
00:8EC1   8   8   STZ $0A07
00:8EC4   8   8   REP #$20          ; Widen A only for the word writes.
```

### 00:8EC6

Player world integers, input and foreground origin.

```asm
; Source    M   X   Instruction       Interpretation
00:8EC6  16   8   LDA #$0020
00:8EC9  16   8   STA $09DD         ; X=32. The preceding fraction is not part of either integer store.
00:8ECC  16   8   LDA #$00A6
00:8ECF  16   8   STA $09E0         ; Initial Y=166 matches the first menu row.
00:8ED2  16   8   STZ $0A0E
00:8ED5  16   8   STZ $0A0F         ; Overlapping STZ instructions at $0A0E and $0A0F clear three bytes.
00:8ED8  16   8   STZ $1E5D         ; Both camera integers become zero.
00:8EDB  16   8   STZ $1E60
00:8EDE  16   8   SEP #$20
```

### 00:8EE0

Prime the presentation queues before the actor setup at $00:8F02.

```asm
; Source    M   X   Instruction       Interpretation
00:8EE0   8   8   LDA #$04
00:8EE2   8   8   STA $1F22
00:8EE5   8   8   LDA #$04
00:8EE7   8   8   STA $1F23
00:8EEA   8   8   JSR $DD59         ; Run $03:8DA0 through this wrapper with both HUD selectors four.
00:8EED   8   8   STZ $00E4
00:8EF0   8   8   STZ $00E6
00:8EF3   8   8   LDA #$08          ; After clearing $E4 and $E6, advance the first HUD selector to eight.
00:8EF5   8   8   STA $1F22
00:8EF8   8   8   LDA #$04
00:8EFA   8   8   JSR $8691         ; List four, followed by list $10 for the first choice.
00:8EFD   8   8   LDA #$10
00:8EFF   8   8   JSR $8691         ; Continuation and four yielded actor passes are in x3-shared-009043 and x3-actor-07.
```

### 00:8F52

Cursor move from state two, file $000F52.

```asm
; Source    M   X   Instruction       Interpretation
00:8F52   8   8   STA $3C           ; The predecessor wraps to choices 0..2. Bit $08 wins over $24.
00:8F54   8   8   TAX
00:8F55   8   8   LDA $87F8,X
00:8F58   8   8   STA $09E0         ; Replace only Y low with $A6, $B6 or $C6.
00:8F5B   8   8   LDA $3C
00:8F5D   8   8   CLC
00:8F5E   8   8   ADC #$10
00:8F60   8   8   JSR $8691         ; Submit list $10 plus choice through $00:8691.
00:8F63   8   8   LDA #$F0
00:8F65   8   8   STA $3B           ; Reload 240 before checking Start at $00:8F6D.
00:8F67   8   8   LDA #$1C
00:8F69   8   8   JSL $01802B       ; Post cue $1C even when the same input accepts the new choice.
```

### 00:8FA4

State four, file $000FA4. Run the cursor player and three families before polling the timer.

```asm
; Source    M   X   Instruction       Interpretation
00:8FA4   8   8   LDA #$04
00:8FA6   8   8   STA $0A03         ; Supply ground bit 2 every visit.
00:8FA9   8   8   JSL $048000       ; The first visit consumes the earlier $0A31=$08 request.
00:8FAD   8   8   PHP               ; Preserve the post-player P and D across the walkers.
00:8FAE   8   8   PHD
00:8FAF   8   8   JSR $DB9F         ; First the player weapon slots from $10D8.
00:8FB2   8   8   JSR $DB07         ; Then small effects from $1818.
00:8FB5   8   8   JSR $DCC0         ; Finally type-three actors, including $07.
00:8FB8   8   8   PLD
00:8FB9   8   8   PLP               ; Restore P from PHP at $00:8FAD.
```

### 00:8FBA

Schedule the exit only when the timer was already zero at the test.

```asm
; Source    M   X   Instruction       Interpretation
00:8FBA   8   8   JSR $DD59         ; Submit presentation state through $03:8DA0.
00:8FBD   8   8   LDA $3B
00:8FBF   8   8   BEQ $00:8FCD      ; Zero on entry reaches $00:8FCD. The first pass schedules $00:8687 and later passes wait for it.
00:8FC1   8   8   DEC $3B           ; A timer of one becomes zero here but still takes the RTS below.
00:8FC3   8   8   LDA $00AD
00:8FC6   8   8   BIT #$10
00:8FC8   8   8   BEQ $00:8FCC      ; BIT immediate sets Z from the raw high input byte AND $10.
00:8FCA   8   8   STZ $3B           ; A second Start clears the timer. The next invocation still runs the player and walkers before leaving.
00:8FCC   8   8   RTS               ; Return without scheduling the exit worker this visit.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-00e49e.md`
- `docs/parity/native-code/x3/x3-shared-00816e.md`
- `docs/parity/native-code/x3/x3-shared-0084ca.md`
- `docs/parity/native-code/x3/x3-actor-07.md`
- `docs/parity/native-code/x3/x3-shared-0081c0.md`
- `docs/parity/native-code/x3/x3-shared-00b297.md`
- `docs/parity/native-code/x3/x3-shared-008669.md`
- `docs/parity/native-code/x3/x3-shared-008b7c.md`
- `docs/parity/native-code/x3/x3-shared-03807d.md`
- `docs/parity/native-code/x3/x3-shared-009043.md`
- `docs/parity/native-code/x3/x3-service-00b1dc.md`
- `docs/parity/native-code/x3/x3-service-01802b.md`
- `tools/parity/test_x3_boot_tail.py`
- `XSharp/Engine/Demos/BizHawkStart.cs`
- `XSharp/Engine/Demos/BizHawkImport.cs`

## Open questions

- Regression. test_x3_title_player.py grants scheduler scans on the native slot-zero stack. Invalid bindings reach $00:830C after 31 admissions including the initial one. Valid bindings arrive on the initial admission. A separate title run begins at $00:8E5D after the preceding clears. It observes $09D8=$0200 as a word, $09DA=$0200, X=32, Y=166, HP=30 and HUD selectors 8,4 at $00:8F35.
- A cursor change queues 74 bytes at an empty cursor, including 22, 18 and 22 data bytes for destinations $0A8A, $0ACA and $0B0A. Simultaneously accepting still performs the move. The controls supply $AD directly, empty the prior packet and run both slot-$40 workers serially. With normal timing t0 is acceptance, t1 creates shot three at (46, cursor Y minus four) in $10D8. It remains through t5, advances eight pixels per visit through t36, and clears at t37. The timer reaches zero at t60. The worker posts at t61. A second Start on t1 or t5 shortens that delay without bypassing the current shot visit.
- After the worker retires, $00:90DE clears the player before choices zero through two reach $00:8FF2, $00:8FFE and $00:9031. The tests stop before those commands. No input polling, PPU frame or duration in seconds is inferred.
- XSharp. BizHawkStart.PlayerInitialized checks $09D9=2, which is also true for this title actor. That flag alone cannot distinguish a playable stage. BizHawkImport separately rejects HP above the recorded capacity. Keep those checks distinct when diagnosing a title-state movie. This is a comparison of predicates, not a demonstrated successful import.
