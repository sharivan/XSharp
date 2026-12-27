# X1 — Intro carrier activation, vehicle drops and passenger return

X1 USA 1.0. No direct type 3 $1A row appears among 1,147 default event tuples. Intro tuple (stage 0, index 87, type 2, ID $0E, parameter 0, X 6848, Y 384) allocates this controller dynamically after separate player and camera checks. The carrier owns one enemy slot through page setup, ordinary flight and a thirteen-step passenger sequence. The terminal phase retains that slot. A linked vehicle count and a separate scan of all active vehicles control different transitions. The USA 1.0 probe in test_x1_road_readers now follows the selected event through 788 ordinary flight samples with real vehicle delivery and camera changes. See x1-actor-11 for allocation outcomes and x1-actor-3c for the independent late portrait controls.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 event at $1D08 + 16 * slot | +$01 | 1 | Pending phase observed as a byte. The transition uses word INC at +1, so the adjacent high byte participates if the low byte wraps. The Intro row begins at $85:858B. | `82:FB2F`, `82:FB4E`, `82:FB69` |
| Carrier enemy slot | +$01 | 1 | Even-byte index for setup, active and retained phases. The parent event initially supplies only ID and active status. | `88:93A4`, `88:941D`, `88:9715` |
| Carrier enemy slot | +$02 | 1 | Even offset, reused between the three-entry page table and the six-entry active table. The encounter locks it to $0A. | `88:93AF`, `88:93BC`, `88:9404`, `88:941F`, `88:9452`, `88:9467` |
| Carrier enemy slot | +$03 | 1 | Encounter step, an even offset from 0 through $18. Zeroed when starting the encounter. | `88:9469`, `88:9558`, `88:959F`, `88:96E9` |
| Carrier enemy slot | +$04 | 3 | World X with one low fractional byte and a little-endian integer at +5. Clamps and passenger tracking change only the integer part. | `88:93D5`, `88:93E3`, `88:94F3`, `88:956D`, `88:9738`, `88:974B` |
| Carrier enemy slot | +$07 | 3 | World Y with one low fractional byte and an integer at +8. The even-tick bob changes only the integer. | `88:93D7`, `88:93E8`, `88:947E`, `88:94B3`, `88:959B` |
| Carrier enemy slot | +$0A | 1 | Enemy ID $1A. Two searches temporarily substitute $11. Each restores $1A before proceeding. | `82:FB66`, `88:9513`, `88:951B`, `88:958E`, `88:9596` |
| Carrier enemy slot | +$0E | 1 | Linked retirement counter, not a live count. The carrier enters the encounter when the byte exceeds one after an ordinary flight update. | `88:93CF`, `88:9461`, `88:9463`, `88:9467`, `81:DA80` |
| Carrier enemy slot | +$12 | 2 | Horizontal pivot used for the global scroll calculation. | `88:93ED`, `80:D564`, `80:D56E` |
| Carrier enemy slot | +$14 | 2 | Vertical pivot used for the global scroll calculation. | `88:93F2`, `80:D571`, `80:D57C` |
| Carrier enemy slot | +$1A | 2 | X velocity in signed 1/256 pixel units. Ordinary choices are +352 and -352, alignment uses +128 and -128. | `88:94AB`, `88:94DE`, `88:9602`, `88:973A` |
| Carrier enemy slot | +$1C | 2 | Signed vertical velocity subtracted from Y. Negative values descend. | `88:94B0`, `88:965D`, `88:9696`, `88:969A`, `88:96D9` |
| Carrier enemy slot | +$33 | 2 | Ordinary turn timer, later shared by encounter waits. Step 4 uses a low-byte decrement, step $0A decrements the whole word. | `88:94EB`, `88:94FA`, `88:95D9`, `88:95DC`, `88:964B`, `88:9656`, `88:966B`, `88:96E3` |
| Carrier enemy slot | +$35 | 2 | Vehicle drop timer. Loaded with 120 as a word. The zero countdown later reloads the low byte with 240 regardless of allocation outcome. | `88:94C7`, `88:9503`, `88:9551` |
| Carrier enemy slot | +$37 | 2 | Signed integer bob amount. Starts at -1 and negates after each eligible even tick. | `88:93DE`, `88:947C`, `88:9486` |
| Carrier enemy slot | +$39 | 1 | Periodic countdown. The number of eligible requests depends on incoming height, while reloading always occurs at zero. | `88:93D3`, `88:9439`, `88:943F`, `88:944A` |
| Carrier enemy slot | +$3A | 1 | Nonzero disables the ordinary horizontal limit check. Set to 4 at encounter step 2. Initialization of this byte was not located here. | `88:95A6`, `88:9719`, `88:971B` |
| Carrier enemy slot | +$3B | 2 | Encounter actor address. Cleared on entering phase $0A, populated by passenger allocation and read for tracking, recall, clamp replacement and boarding. | `88:946B`, `88:946D`, `88:955F`, `88:967A`, `88:96B4`, `88:96C5`, `88:9781` |
| Other enemy slot | +$0C | 2 | Vehicle $11 receives the carrier address. Passenger $32 receives an effect address here on its first delivery and again during pickup. | `88:953A`, `88:9795`, `88:96B9` |
| Linked passenger slot | +$10 | 1 | Bit 6 requests recall, bit 1 signals boarding. The respective handlers wait for set bits. | `88:967C`, `88:9681`, `88:96C7`, `88:96CA` |
| Low WRAM | $1F2E | 2 | Current background anchor slot address. The consumer reads this pointer and zeros it after calculating both scroll words. | `88:93F5`, `88:9495`, `80:D55F`, `80:D57F` |
| Low WRAM | $1F27 | 1 | Page request busy byte. Setup waits separately for the two transfers. | `88:93F8`, `88:93FC`, `88:9411`, `88:9415` |
| Low WRAM | $0040 | 1 | Object group task status. Step 8 waits until zero. | `88:962D`, `88:963C` |
| Bank $86 flight data | $CB06 + (random word AND 6) | 2 | Four little-endian durations in order, 200, 30, 100 and 60. Only bits 1 and 2 select a word. | `88:94E4`, `88:94E8`, `88:94EB` |
| Vehicle enemy slot | +$32 | 1 | An additional gate on the retirement callback after direct removal. The origin of the gate was not resolved. | `81:DA78`, `81:DA7A`, `81:DA80` |
| Camera state | $1E58 | 2 | Effective upper camera origin after $82:FB46 requests 7424 at $1E60. The request and the effective value are distinct on visit 200. The in-flight upper integer stop is 7743 while this ceiling applies. | `82:FB46`, `88:971D`, `88:9724`, `88:9738` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5CC` | `3C F6` | `80` | `80:F63C` | `80:D3C1` | Type 2 event $0E starts the carrier reservation logic. |
| `80:F927` | `49 FA` | `80` | `80:FA49` | `80:D55A` | Enemy $1A uses the word at $F8F3 + $34. |
| `88:93A9` | `AF 93` | `88` | `88:93AF` | `88:93A6` | Offset $00 dispatches page setup. |
| `88:93AB` | `39 94` | `88` | `88:9439` | `88:93A6` | Offset $02 updates flight and passenger control. |
| `88:93AD` | `18 97` | `88` | `88:9718` | `88:93A6` | Offset $04 returns without freeing the actor. |
| `88:93B4` | `BA 93` | `88` | `88:93BA` | `88:93B1` | Offset $00 starts the first page. |
| `88:93B6` | `FC 93` | `88` | `88:93FC` | `88:93B1` | Offset $02 waits and requests the second page. |
| `88:93B8` | `15 94` | `88` | `88:9415` | `88:93B1` | Offset $04 waits and enables flight. |
| `88:9499` | `A5 94` | `88` | `88:94A5` | `88:9454` | Offset $00 sets descent speed. |
| `88:949B` | `B3 94` | `88` | `88:94B3` | `88:9454` | Offset $02 descends until Y reaches 320. |
| `88:949D` | `CC 94` | `88` | `88:94CC` | `88:9454` | Offset $04 chooses heading and duration. |
| `88:949F` | `F8 94` | `88` | `88:94F8` | `88:9454` | Offset $06 advances flight counters. |
| `88:94A1` | `11 95` | `88` | `88:9511` | `88:9454` | Offset $08 attempts a vehicle drop. |
| `88:94A3` | `58 95` | `88` | `88:9558` | `88:9454` | Offset $0A runs the passenger sequence. |
| `88:9572` | `8C 95` | `88` | `88:958C` | `88:955A` | Offset $00 waits for the last vehicle. |
| `88:9574` | `A2 95` | `88` | `88:95A2` | `88:955A` | Offset $02 sets the encounter overrides. |
| `88:9576` | `DC 95` | `88` | `88:95DC` | `88:955A` | Offset $04 holds the camera. |
| `88:9578` | `14 96` | `88` | `88:9614` | `88:955A` | Offset $06 aligns and requests resources. |
| `88:957A` | `3C 96` | `88` | `88:963C` | `88:955A` | Offset $08 waits for the group task. |
| `88:957C` | `54 96` | `88` | `88:9654` | `88:955A` | Offset $0A times the delivery. |
| `88:957E` | `6B 96` | `88` | `88:966B` | `88:955A` | Offset $0C ascends. |
| `88:9580` | `78 96` | `88` | `88:9678` | `88:955A` | Offset $0E waits for recall. |
| `88:9582` | `8C 96` | `88` | `88:968C` | `88:955A` | Offset $10 delays descent. |
| `88:9584` | `A7 96` | `88` | `88:96A7` | `88:955A` | Offset $12 descends and assigns another clamp. |
| `88:9586` | `C3 96` | `88` | `88:96C3` | `88:955A` | Offset $14 waits for boarding. |
| `88:9588` | `E3 96` | `88` | `88:96E3` | `88:955A` | Offset $16 departs and requests dialogue. |
| `88:958A` | `0E 97` | `88` | `88:970E` | `88:955A` | Offset $18 waits for dialogue completion. |
| `80:F915` | `1C FA` | `80` | `80:FA1C` | `80:D55A` | Enemy ID $11 for the vehicle created by the carrier. |
| `81:D5C9` | `17 DA` | `81` | `81:DA17` | `81:D547` | Vehicle phase 8 selects the timed destruction and retirement logic. |
| `80:F63D` | `2F FB 82` | encoded | `82:FB2F` | `80:F63C` | Call the event with byte registers. The width-independent RTS also accepts the wide return paths. |
| `82:FB5C` | `21 83 82` | encoded | `82:8321` | `82:FB5B` | Scan 15 enemy headers, $0E68 through $11E8 with stride $40. X16 returns the free slot when Z is set. |
| `82:FB6A` | `98 83 82` | encoded | `82:8398` | `82:FB69` | Release the event without rearming it. |
| `80:FA4A` | `A4 93 88` | encoded | `88:93A4` | `80:FA49` | Long-call the carrier in bank $88. The following RTS accepts a word or byte return mode. |
| `88:93C1` | `11 A3 84` | encoded | `84:A311` | `88:93C0` | Initialize the shared transition request using the accumulator argument. |
| `88:93C7` | `A2 88 80` | encoded | `80:88A2` | `88:93C6` | Submit the approach command. |
| `88:93F9` | `2E E0 80` | encoded | `80:E02E` | `88:93F8` | Tail-call the shared page request. The service sets $1F27 while the page is pending. |
| `88:9412` | `2E E0 80` | encoded | `80:E02E` | `88:9411` | Request another page and leave the carrier dispatch. |
| `88:9432` | `1E E0 80` | encoded | `80:E01E` | `88:9431` | The hold service clears $1E88 and sets $1E89 to $0C. Its PLP restores word A. |
| `88:944F` | `A2 88 80` | encoded | `80:88A2` | `88:944E` | Submit the periodic command only for an eligible height. |
| `88:9472` | `19 97` | `88` | `88:9719` | `88:9471` | Clamp the integer X unless the encounter override is active. |
| `88:94B4` | `5D 82 82` | encoded | `82:825D` | `88:94B3` | Subtract the vertical word from the fractional coordinate before testing Y. |
| `88:94E1` | `86 90 84` | encoded | `84:9086` | `88:94E0` | Draw the shared random value. PHP and PLP preserve word mode. |
| `88:94F4` | `3E 82 82` | encoded | `82:823E` | `88:94F3` | Integrate X once on the choice dispatch. |
| `88:950D` | `3E 82 82` | encoded | `82:823E` | `88:950C` | Apply signed X velocity while both timers remain nonzero. |
| `88:9516` | `D0 A1 84` | encoded | `84:A1D0` | `88:9515` | The helper scans occupied enemy slots, excludes D from the count and returns twice the number of other matches in byte Y. |
| `88:9522` | `4D 95` | `88` | `88:954D` | `88:9521` | Even a suppressed drop resets the timer. |
| `88:9525` | `21 83 82` | encoded | `82:8321` | `88:9524` | Allocation returns byte A and word X with Z set on success. |
| `88:9591` | `D0 A1 84` | encoded | `84:A1D0` | `88:9590` | Return twice the number of other occupied matching records. |
| `88:95B1` | `CD 88 80` | encoded | `80:88CD` | `88:95B0` | Submit the shared command. |
| `88:95C1` | `11 80 82` | encoded | `82:8011` | `88:95C0` | Pass the low byte of $0BDB plus $0100 in word Y. The following SEP explicitly resets the widths. |
| `88:95CC` | `E6 9F 84` | encoded | `84:9FE6` | `88:95CB` | Invoke the shared player-state helper. |
| `88:95D4` | `7F 88 80` | encoded | `80:887F` | `88:95D3` | Submit the control request with byte Y set to two. |
| `88:95ED` | `A2 87 80` | encoded | `80:87A2` | `88:95EC` | Send the gated control request. |
| `88:962E` | `87 B0 80` | encoded | `80:B087` | `88:962D` | Register the group task in scheduler slot $40. Its wrapper restores the caller flags. |
| `88:9638` | `3E 82 82` | encoded | `82:823E` | `88:9637` | Apply one horizontal step even on a successful alignment. |
| `88:964E` | `50 97` | `88` | `88:9750` | `88:964D` | Request an effect $2D and publish its slot in absolute scratch. |
| `88:9651` | `73 97` | `88` | `88:9773` | `88:9650` | Request enemy $32 even if the effect allocation failed. |
| `88:9674` | `5D 82 82` | encoded | `82:825D` | `88:9673` | Integrate upward by half a pixel even on that last update. |
| `88:969F` | `A2 88 80` | encoded | `80:88A2` | `88:969E` | Submit the approach command. |
| `88:96B0` | `50 97` | `88` | `88:9750` | `88:96AF` | Attempt a new effect $2D. |
| `88:96BF` | `5D 82 82` | encoded | `82:825D` | `88:96BE` | Apply one pixel downward, including on the transfer update. |
| `88:9703` | `4A F7 83` | encoded | `83:F74A` | `88:9702` | Attempt window allocation. The helper sets the global busy bit on success. |
| `88:9707` | `9B 97` | `88` | `88:979B` | `88:9706` | Tail-jump to the two speaker allocations. |
| `88:970A` | `5D 82 82` | encoded | `82:825D` | `88:9709` | Subtract +$0080 from vertical position. |
| `88:9751` | `D3 82 82` | encoded | `82:82D3` | `88:9750` | Scan 31 records of 32 bytes at $1928 through $1CE8. The allocator returns word X and byte A. |
| `88:9774` | `21 83 82` | encoded | `82:8321` | `88:9773` | The allocator widens both registers then returns byte A and word X. |
| `88:97A1` | `21 83 82` | encoded | `82:8321` | `88:97A0` | Look for a free enemy slot. |
| `80:FA1D` | `41 D5 81` | encoded | `81:D541` | `80:FA1C` | Dispatch an ID $11 record using the enemy directory. |
| `81:DA20` | `07 8F 84` | encoded | `84:8F07` | `81:DA1F` | Install the destruction state. |
| `81:DA24` | `AB A4 84` | encoded | `84:A4AB` | `81:DA23` | Request the initial effect. |
| `81:DA56` | `62 A4 84` | encoded | `84:A462` | `81:DA55` | Request a position-based effect. |
| `81:DA5C` | `A2 88 80` | encoded | `80:88A2` | `81:DA5B` | Submit the corresponding command. |
| `81:DA66` | `7F A3 84` | encoded | `84:A37F` | `81:DA65` | Run the shared drop selector. |
| `81:DA6E` | `87 83 82` | encoded | `82:8387` | `81:DA6D` | Rearm the ordinary nonlinked placement. |
| `81:DA75` | `98 83 82` | encoded | `82:8398` | `81:DA74` | Release the vehicle directly, leaving its +$0C and +$32 available. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:CB06` | `034B06` | `88:94E8` | 4 | 2 | 2 | 8 | Turn delay in controller visits. With DBR $86 and M16/X16 the mask six supplies offsets 0, 2, 4 and 6. Corresponding words are 200, 30, 100 and 60. The controlled RNG inputs at the first turn cover each and the adjacent player-X samples distinguish a strict test from equality. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D3BD

Wait for the Intro event to be dispatched.

```asm
; Source    M   X   Instruction       Interpretation
80:D3BD   8   8   LDA $0A           ; The ordinary event pass sets byte registers and D to a 16-byte record in the pool at $1D08.
80:D3BF   8   8   ASL A
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; ID $0E selects word $F5CC in the type 2 directory.
```

### 80:F63C

Enter the reservation controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F63C   8   8   JSL $82FB2F       ; Call the event with byte registers. The width-independent RTS also accepts the wide return paths.
80:F640   8   8   RTS
```

### 82:FB2F

Set camera and checkpoint before reserving the carrier.

```asm
; Source    M   X   Instruction       Interpretation
82:FB2F   8   8   LDX $01
82:FB31   8   8   BNE $82:FB51      ; A nonzero event phase skips the player test.
82:FB33   8   8   REP #$20
82:FB35  16   8   LDA $0BAD
82:FB38  16   8   CMP #$1B60
82:FB3B  16   8   BCC $82:FB50      ; Wait for integer player X at least $1B60 (7008).
82:FB3D  16   8   LDA #$1B40
82:FB40  16   8   STA $1E5E         ; Minimum camera origin becomes $1B40.
82:FB43  16   8   LDA #$1D00
82:FB46  16   8   STA $1E60         ; Maximum camera origin becomes $1D00.
82:FB49  16   8   LDX #$02
82:FB4B  16   8   STX $1F81         ; Store checkpoint 2 as one byte.
82:FB4E  16   8   INC $01           ; Increment the word at +$01 after the word comparison. Return before trying allocation.
82:FB50  16   8   RTL               ; The waiting path returns here with word A. Camera and pool failures instead arrive with byte A and word indexes.
```

### 82:FB51

Retry the enemy reservation until successful.

```asm
; Source    M   X   Instruction       Interpretation
82:FB51   8   8   REP #$10
82:FB53   8  16   LDX $1E4D
82:FB56   8  16   CPX #$1AE0
82:FB59   8  16   BCC $82:FB50      ; Require camera X at least $1AE0 (6880).
82:FB5B   8  16   JSL $828321       ; Scan 15 enemy headers, $0E68 through $11E8 with stride $40. X16 returns the free slot when Z is set.
82:FB5F   8  16   BNE $82:FB50      ; A full pool retains the event for retry.
82:FB61   8  16   INC $0000,X       ; Activate the first empty slot.
82:FB64   8  16   LDA #$1A
82:FB66   8  16   STA $000A,X       ; Install enemy ID $1A. No marker coordinate or counter is copied here.
82:FB69   8  16   JML $828398       ; Release the event without rearming it.
```

### 80:D556

Select the ordinary enemy controller.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; The normal pass sets both widths to 8 before reading +$0A.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Double the ID and jump through the bank $80 directory.
```

### 80:FA49

Enter the carrier.

```asm
; Source    M   X   Instruction       Interpretation
80:FA49   8   8   JSL $8893A4       ; Long-call the carrier in bank $88. The following RTS accepts a word or byte return mode.
80:FA4D   8   8   RTS
```

### 88:93A4

Dispatch by carrier phase.

```asm
; Source    M   X   Instruction       Interpretation
88:93A4   8   8   LDX $01
88:93A6   8   8   JMP ($93A9,X)     ; The byte at +$01 already contains an even offset. The target returns to the veneer directly.
```

### 88:93AF

Dispatch the setup sequence.

```asm
; Source    M   X   Instruction       Interpretation
88:93AF   8   8   LDX $02
88:93B1   8   8   JMP ($93B4,X)     ; Index the second program-bank table with +$02.
```

### 88:93BA

Prepare the hidden first page and the carrier origin.

```asm
; Source    M   X   Instruction       Interpretation
88:93BA   8   8   LDA #$02
88:93BC   8   8   STA $02           ; Select the next setup step immediately.
88:93BE   8   8   LDA #$FA
88:93C0   8   8   JSL $84A311       ; Initialize the shared transition request using the accumulator argument.
88:93C4   8   8   LDA #$18
88:93C6   8   8   JSL $8088A2       ; Submit the approach command.
88:93CA   8   8   LDA #$11
88:93CC   8   8   STA $00C0         ; Set screen mask $11.
88:93CF   8   8   STZ $0E           ; Clear the vehicle retirement counter.
88:93D1   8   8   LDA #$1E
88:93D3   8   8   STA $39           ; Initialize the periodic countdown to 30.
88:93D5   8   8   STZ $04
88:93D7   8   8   STZ $07           ; Clear both fractional position bytes.
88:93D9   8   8   REP #$20
88:93DB  16   8   LDA #$FFFF
88:93DE  16   8   STA $37           ; Initial signed bob delta is -1.
88:93E0  16   8   LDA #$1B80
88:93E3  16   8   STA $05           ; Initialize X to 7040.
88:93E5  16   8   LDA #$0100
88:93E8  16   8   STA $08           ; Initialize Y to 256.
88:93EA  16   8   LDA #$0B20
88:93ED  16   8   STA $12           ; Horizontal scroll pivot is $0B20.
88:93EF  16   8   LDA #$0150
88:93F2  16   8   STA $14           ; Vertical pivot is 336.
88:93F4  16   8   TDC
88:93F5  16   8   STA $1F2E         ; Publish this slot address for the background scroll calculation.
88:93F8  16   8   JML $80E02E       ; Tail-call the shared page request. The service sets $1F27 while the page is pending.
```

### 88:93FC

Wait for the first page.

```asm
; Source    M   X   Instruction       Interpretation
88:93FC   8   8   LDA $1F27
88:93FF   8   8   BEQ $88:9402      ; Only zero in $1F27 advances the setup phase.
88:9401   8   8   RTL
```

### 88:9402

Queue the adjacent page.

```asm
; Source    M   X   Instruction       Interpretation
88:9402   8   8   LDA #$04
88:9404   8   8   STA $02           ; Select the second wait state.
88:9406   8   8   REP #$21
88:9408  16   8   LDA $1E8D
88:940B  16   8   ADC #$0100
88:940E  16   8   STA $1E8D         ; Increase the background X origin by 256 using cleared carry.
88:9411  16   8   JML $80E02E       ; Request another page and leave the carrier dispatch.
```

### 88:9415

Wait for the second page.

```asm
; Source    M   X   Instruction       Interpretation
88:9415   8   8   LDA $1F27
88:9418   8   8   BEQ $88:941B      ; Continue only once the request byte is clear.
88:941A   8   8   RTL
```

### 88:941B

Restore the background origin and activate flight.

```asm
; Source    M   X   Instruction       Interpretation
88:941B   8   8   LDA #$02
88:941D   8   8   STA $01           ; Select active outer phase 2.
88:941F   8   8   STZ $02           ; Reset the secondary state for its flight table.
88:9421   8   8   REP #$21
88:9423  16   8   LDA $1E8D
88:9426  16   8   ADC #$FF00
88:9429  16   8   STA $1E8D         ; Subtract 256 from the temporary background X origin.
88:942C  16   8   LDX #$13
88:942E  16   8   STX $00C0         ; Restore screen mask $13 using byte X.
88:9431  16   8   JSL $80E01E       ; The hold service clears $1E88 and sets $1E89 to $0C. Its PLP restores word A.
88:9435  16   8   INC $1E88         ; Increment the word at $1E88 after that service. Flight starts on a later dispatch.
88:9438  16   8   RTL
```

### 88:9439

Run the periodic gate and selected update before bob and scroll handoff.

```asm
; Source    M   X   Instruction       Interpretation
88:9439   8   8   DEC $39
88:943B   8   8   BNE $88:9452      ; Decrement before any motion. A nonzero counter skips the command.
88:943D   8   8   LDA #$1E
88:943F   8   8   STA $39           ; Reload 30 even when too high to submit the request.
88:9441   8   8   REP #$20
88:9443  16   8   LDA $08
88:9445  16   8   CMP #$0100
88:9448  16   8   SEP #$20
88:944A   8   8   BCC $88:9452      ; Skip if incoming integer Y is below 256.
88:944C   8   8   LDA #$19
88:944E   8   8   JSL $8088A2       ; Submit the periodic command only for an eligible height.
88:9452   8   8   LDX $02
88:9454   8   8   JSR ($9499,X)     ; Dispatch one active state. Some movement paths return word A, so SEP follows.
88:9457   8   8   SEP #$20
88:9459   8   8   LDA $02
88:945B   8   8   CMP #$0A
88:945D   8   8   BEQ $88:946F      ; An established passenger phase bypasses the retirement trigger.
88:945F   8   8   LDA #$01
88:9461   8   8   CMP $0E
88:9463   8   8   BCS $88:946F      ; Continue ordinary flight for a retired count of zero or one.
88:9465   8   8   LDA #$0A
88:9467   8   8   STA $02           ; Two or more select the passenger phase after the current flight operation.
88:9469   8   8   STZ $03
88:946B   8   8   STZ $3B
88:946D   8   8   STZ $3C           ; Clear +$03 and both bytes of the passenger link.
88:946F   8   8   REP #$20
88:9471  16   8   JSR $9719         ; Clamp the integer X unless the encounter override is active.
88:9474  16   8   LDA $0B9C
88:9477  16   8   LSR A
88:9478  16   8   BCS $88:9488      ; Odd stage ticks skip both the integer adjustment and sign change.
88:947A  16   8   LDA $08
88:947C  16   8   ADC $37
88:947E  16   8   STA $08           ; Carry is clear from the even tick test. Add the signed delta only to integer Y.
88:9480  16   8   LDA $37
88:9482  16   8   EOR #$FFFF
88:9485  16   8   INC A
88:9486  16   8   STA $37           ; Negate the delta for the next eligible tick.
88:9488  16   8   LDA $1E8D
88:948B  16   8   STA $1EAA         ; Preserve the previous horizontal scroll.
88:948E  16   8   LDA $1E90
88:9491  16   8   STA $1EAC         ; Preserve the previous vertical scroll.
88:9494  16   8   TDC
88:9495  16   8   STA $1F2E         ; Publish the slot for the scroll consumer even on the dispatch selecting terminal phase 4.
88:9498  16   8   RTL
```

### 88:94A5

Set vertical motion without moving yet.

```asm
; Source    M   X   Instruction       Interpretation
88:94A5   8   8   LDA #$02
88:94A7   8   8   STA $02           ; Advance to descent state 2.
88:94A9   8   8   REP #$20
88:94AB  16   8   STZ $1A           ; Clear X velocity.
88:94AD  16   8   LDA #$FF80
88:94B0  16   8   STA $1C           ; Set upward velocity to -128 in 1/256 pixel units. Subtracting it moves down half a pixel.
88:94B2  16   8   RTS
```

### 88:94B3

Descend until the first flight threshold.

```asm
; Source    M   X   Instruction       Interpretation
88:94B3   8   8   JSL $82825D       ; Subtract the vertical word from the fractional coordinate before testing Y.
88:94B7   8   8   REP #$20
88:94B9  16   8   LDA $08
88:94BB  16   8   CMP #$0140
88:94BE  16   8   BCC $88:94C9      ; Remain here below integer 320.
88:94C0  16   8   LDX #$04
88:94C2  16   8   STX $02           ; Select direction choice.
88:94C4  16   8   LDA #$0078
88:94C7  16   8   STA $35           ; Store 120 in the word drop countdown.
88:94C9  16   8   SEP #$20
88:94CB   8   8   RTS
```

### 88:94CC

Choose signed 11/8 pixel motion and a turn duration.

```asm
; Source    M   X   Instruction       Interpretation
88:94CC   8   8   REP #$31
88:94CE  16  16   LDX #$0160
88:94D1  16  16   LDA $05
88:94D3  16  16   ADC #$FFA0        ; Compute integer carrier X minus 96.
88:94D6  16  16   CMP $0BAD
88:94D9  16  16   BCC $88:94DE      ; If this value is strictly below player X keep +352. Equality picks -352.
88:94DB  16  16   LDX #$FEA0
88:94DE  16  16   STX $1A           ; Store the signed X velocity.
88:94E0  16  16   JSL $849086       ; Draw the shared random value. PHP and PLP preserve word mode.
88:94E4  16  16   AND #$0006        ; Mask bits 1 and 2 for the four even offsets.
88:94E7  16  16   TAX
88:94E8  16  16   LDA $CB06,X       ; Fetch a duration word from DB=$86.
88:94EB  16  16   STA $33           ; Load the turn countdown.
88:94ED  16  16   SEP #$10
88:94EF  16   8   LDX #$06
88:94F1  16   8   STX $02           ; Continue in timed flight.
88:94F3  16   8   JSL $82823E       ; Integrate X once on the choice dispatch.
88:94F7  16   8   RTS
```

### 88:94F8

Give the turn timer priority.

```asm
; Source    M   X   Instruction       Interpretation
88:94F8   8   8   REP #$20
88:94FA  16   8   DEC $33
88:94FC  16   8   BNE $88:9503      ; Decrement the turn word first. A zero result skips both the drop decrement and motion.
88:94FE  16   8   LDX #$04
88:9500  16   8   STX $02           ; Request another direction choice.
88:9502  16   8   RTS
```

### 88:9503

Advance the drop countdown only between turns.

```asm
; Source    M   X   Instruction       Interpretation
88:9503  16   8   DEC $35
88:9505  16   8   BNE $88:950C      ; Only a nonzero result moves the carrier this update.
88:9507  16   8   LDX #$08
88:9509  16   8   STX $02           ; Select the drop attempt for the next dispatch.
88:950B  16   8   RTS
```

### 88:950C

Continue horizontal flight.

```asm
; Source    M   X   Instruction       Interpretation
88:950C  16   8   JSL $82823E       ; Apply signed X velocity while both timers remain nonzero.
88:9510  16   8   RTS
```

### 88:9511

Count active enemy $11 records before a drop.

```asm
; Source    M   X   Instruction       Interpretation
88:9511   8   8   LDA #$11
88:9513   8   8   STA $0A           ; Temporarily use the vehicle selector for the shared search.
88:9515   8   8   JSL $84A1D0       ; The helper scans occupied enemy slots, excludes D from the count and returns twice the number of other matches in byte Y.
88:9519   8   8   LDA #$1A
88:951B   8   8   STA $0A           ; Restore the carrier ID.
88:951D   8   8   CPY #$04
88:951F   8   8   BNE $88:9524      ; Only exactly two matches skip allocation. This is an equality test, not an unsigned upper bound.
88:9521   8   8   JMP $954D         ; Even a suppressed drop resets the timer.
```

### 88:9524

Request the first free enemy record.

```asm
; Source    M   X   Instruction       Interpretation
88:9524   8   8   JSL $828321       ; Allocation returns byte A and word X with Z set on success.
```

### 88:9528

Link a newly allocated vehicle to the carrier.

```asm
; Source    M   X   Instruction       Interpretation
88:9528   8  16   BNE $88:954D      ; A full pool skips creation but still resets the timer.
88:952A   8  16   INC $0000,X       ; Activate the vacant record.
88:952D   8  16   LDA #$11
88:952F   8  16   STA $000A,X       ; Assign enemy ID $11.
88:9532   8  16   LDA #$80
88:9534   8  16   STA $000B,X       ; Set vehicle parameter $80.
88:9537   8  16   REP #$20
88:9539  16  16   TDC
88:953A  16  16   STA $000C,X       ; Store the carrier slot address in the vehicle at +$0C.
88:953D  16  16   LDA $05
88:953F  16  16   STA $0005,X       ; Copy integer X.
88:9542  16  16   LDA $08
88:9544  16  16   SEC
88:9545  16  16   SBC #$0030
88:9548  16  16   STA $0008,X       ; Set integer Y 48 pixels above the carrier.
88:954B  16  16   SEP #$20
```

### 88:954D

Return to timed flight after every drop outcome.

```asm
; Source    M   X   Instruction       Interpretation
88:954D   8  16   SEP #$10          ; Force byte indexes. The count shortcut already has byte indexes.
88:954F   8   8   LDA #$F0
88:9551   8   8   STA $35           ; Reload the low byte with 240. The word countdown reached zero on the triggering step.
88:9553   8   8   LDA #$06
88:9555   8   8   STA $02           ; Return to timed flight without changing heading.
88:9557   8   8   RTS
```

### 88:9558

Dispatch the encounter then optionally follow its linked actor.

```asm
; Source    M   X   Instruction       Interpretation
88:9558   8   8   LDX $03
88:955A   8   8   JSR ($9572,X)     ; Select one of thirteen bank $88 handlers.
88:955D   8   8   REP #$30
88:955F  16  16   LDX $3B
88:9561  16  16   BEQ $88:956F      ; Skip tracking if the pointer is zero.
88:9563  16  16   LDA $08
88:9565  16  16   CMP #$0100
88:9568  16  16   BCS $88:956F      ; Track the linked X only while integer Y is below 256.
88:956A  16  16   LDA $0005,X
88:956D  16  16   STA $05           ; Copy integer X while retaining the carrier fraction.
88:956F  16  16   SEP #$30
88:9571   8   8   RTS
```

### 88:958C

Wait for all active vehicle records to disappear.

```asm
; Source    M   X   Instruction       Interpretation
88:958C   8   8   LDA #$11
88:958E   8   8   STA $0A           ; Use ID $11 as the search key again.
88:9590   8   8   JSL $84A1D0       ; Return twice the number of other occupied matching records.
88:9594   8   8   LDA #$1A
88:9596   8   8   STA $0A           ; Restore the carrier ID.
88:9598   8   8   TYA
88:9599   8   8   BNE $88:95A1      ; Any nonzero count blocks the handoff, independently of +$0E.
88:959B   8   8   STZ $07           ; Discard the vertical fraction.
88:959D   8   8   LDA #$02
88:959F   8   8   STA $03           ; Advance the encounter step to 2.
88:95A1   8   8   RTS
```

### 88:95A2

Begin the encounter hold.

```asm
; Source    M   X   Instruction       Interpretation
88:95A2   8   8   LDA #$04
88:95A4   8   8   STA $03           ; Advance to step 4.
88:95A6   8   8   STA $3A           ; Set +$3A to 4, disabling the ordinary X clamp.
88:95A8   8   8   STZ $0C00
88:95AB   8   8   STZ $0C03         ; Clear $0C00 and $0C03 before the request.
88:95AE   8   8   LDA #$17
88:95B0   8   8   JSL $8088CD       ; Submit the shared command.
88:95B4   8   8   REP #$31
88:95B6  16  16   LDA $0BDB
88:95B9  16  16   AND #$00FF
88:95BC  16  16   ADC #$0100
88:95BF  16  16   TAY
88:95C0  16  16   JSL $828011       ; Pass the low byte of $0BDB plus $0100 in word Y. The following SEP explicitly resets the widths.
88:95C4  16  16   SEP #$30
88:95C6   8   8   LDA #$40
88:95C8   8   8   STA $0C11         ; Set $0C11 to $40.
88:95CB   8   8   JSL $849FE6       ; Invoke the shared player-state helper.
88:95CF   8   8   LDY #$02
88:95D1   8   8   LDA #$F6
88:95D3   8   8   JSL $80887F       ; Submit the control request with byte Y set to two.
88:95D7   8   8   LDA #$3C
88:95D9   8   8   STA $33           ; Set the low byte of the former turn timer to 60.
88:95DB   8   8   RTS
```

### 88:95DC

Choose approach speed and pin the camera for 60 updates.

```asm
; Source    M   X   Instruction       Interpretation
88:95DC   8   8   DEC $33
88:95DE   8   8   BNE $88:95F0      ; Decrement a byte here, despite the previous use as a word.
88:95E0   8   8   LDA #$06
88:95E2   8   8   STA $03           ; Select step 6 on expiration but still run alignment preparation.
88:95E4   8   8   LDA $001F26
88:95E8   8   8   BEQ $88:95F0      ; Skip the extra request if the global gate is zero.
88:95EA   8   8   LDA #$23
88:95EC   8   8   JSL $8087A2       ; Send the gated control request.
88:95F0   8   8   REP #$31
88:95F2  16  16   LDX #$0080
88:95F5  16  16   LDA $05
88:95F7  16  16   ADC #$FF4C
88:95FA  16  16   CMP $0BAD
88:95FD  16  16   BMI $88:9602      ; Use the sign of carrier X minus 180 minus player X to select +128 or -128.
88:95FF  16  16   LDX #$FF80
88:9602  16  16   STX $1A           ; Save half-pixel horizontal velocity without integrating here.
88:9604  16  16   LDA $0BAD
88:9607  16  16   SEC
88:9608  16  16   SBC #$0020
88:960B  16  16   STA $1E5E         ; Both horizontal bounds receive the current player X minus 32.
88:960E  16  16   STA $1E60         ; The maximum request equals the minimum.
88:9611  16  16   SEP #$30
88:9613   8   8   RTS
```

### 88:9614

Test alignment before applying the final X step.

```asm
; Source    M   X   Instruction       Interpretation
88:9614   8   8   REP #$21
88:9616  16   8   LDA $05
88:9618  16   8   ADC #$FF4C
88:961B  16   8   SEC
88:961C  16   8   SBC $0BAD
88:961F  16   8   CLC
88:9620  16   8   ADC #$0008
88:9623  16   8   CMP #$0010
88:9626  16   8   BCS $88:9635      ; The unsigned shifted difference must be below 16. This accepts carrier X minus 180 minus player X from -8 through +7.
88:9628  16   8   LDX #$08
88:962A  16   8   STX $1F08         ; Select object group 8.
88:962D  16   8   JSL $80B087       ; Register the group task in scheduler slot $40. Its wrapper restores the caller flags.
88:9631  16   8   LDX #$08
88:9633  16   8   STX $03           ; Advance to the group wait.
88:9635  16   8   SEP #$20
88:9637   8   8   JSL $82823E       ; Apply one horizontal step even on a successful alignment.
88:963B   8   8   RTS
```

### 88:963C

Wait for object data before creating the passenger.

```asm
; Source    M   X   Instruction       Interpretation
88:963C   8   8   LDA $0040
88:963F   8   8   BNE $88:9653      ; Any nonzero main task status holds this state.
88:9641   8   8   LDA #$0A
88:9643   8   8   STA $03           ; Select step $0A before either allocation.
88:9645   8   8   LDA #$E8
88:9647   8   8   STA $33
88:9649   8   8   LDA #$00
88:964B   8   8   STA $34           ; Load the full timer with 232 by writing both bytes.
88:964D   8   8   JSR $9750         ; Request an effect $2D and publish its slot in absolute scratch.
88:9650   8   8   JSR $9773         ; Request enemy $32 even if the effect allocation failed.
88:9653   8   8   RTS
```

### 88:9654

Time the passenger delivery.

```asm
; Source    M   X   Instruction       Interpretation
88:9654   8   8   REP #$20
88:9656  16   8   DEC $33
88:9658  16   8   BNE $88:9668      ; Decrement the full word.
88:965A  16   8   LDA #$0080
88:965D  16   8   STA $1C           ; On zero set upward speed to +128.
88:965F  16   8   LDA #$00B4
88:9662  16   8   STA $33           ; Load a word countdown of 180.
88:9664  16   8   LDX #$0C
88:9666  16   8   STX $03           ; Select step $0C, with no movement yet.
88:9668  16   8   SEP #$20
88:966A   8   8   RTS
```

### 88:966B

Rise for 180 updates.

```asm
; Source    M   X   Instruction       Interpretation
88:966B   8   8   DEC $33
88:966D   8   8   BNE $88:9673      ; Only the low countdown byte is decremented.
88:966F   8   8   LDA #$0E
88:9671   8   8   STA $03           ; Enter the recall wait on the final decrement.
88:9673   8   8   JSL $82825D       ; Integrate upward by half a pixel even on that last update.
88:9677   8   8   RTS
```

### 88:9678

Observe the passenger recall flag.

```asm
; Source    M   X   Instruction       Interpretation
88:9678   8   8   REP #$10
88:967A   8  16   LDX $3B           ; Read the word link directly without a local zero check.
88:967C   8  16   BIT $0010,X       ; Use byte BIT on passenger +$10 to copy its bit 6 into V.
88:967F   8  16   SEP #$10
88:9681   8   8   BVC $88:968B      ; Wait while V is clear.
88:9683   8   8   LDA #$10
88:9685   8   8   STA $03
88:9687   8   8   LDA #$B4
88:9689   8   8   STA $33           ; Step $10 begins with 180 more updates of waiting.
88:968B   8   8   RTS
```

### 88:968C

Prepare the return descent.

```asm
; Source    M   X   Instruction       Interpretation
88:968C   8   8   DEC $33
88:968E   8   8   BNE $88:96A6      ; Wait for the byte timer to expire.
88:9690   8   8   LDA #$12
88:9692   8   8   STA $03           ; Advance to step $12.
88:9694   8   8   LDA #$00
88:9696   8   8   STA $1C
88:9698   8   8   LDA #$FF
88:969A   8   8   STA $1D           ; Set the vertical velocity word to -256.
88:969C   8   8   LDA #$18
88:969E   8   8   JSL $8088A2       ; Submit the approach command.
88:96A2   8   8   LDA #$5A
88:96A4   8   8   STA $33           ; Load a 90-update descent.
88:96A6   8   8   RTS
```

### 88:96A7

Replace the passenger clamp at the end of the descent.

```asm
; Source    M   X   Instruction       Interpretation
88:96A7   8   8   DEC $33
88:96A9   8   8   BNE $88:96BE      ; Continue moving until the countdown reaches zero.
88:96AB   8   8   LDA #$14
88:96AD   8   8   STA $03           ; Select the boarding wait.
88:96AF   8   8   JSR $9750         ; Attempt a new effect $2D.
88:96B2   8   8   REP #$30
88:96B4  16  16   LDX $3B
88:96B6  16  16   LDA $0000
88:96B9  16  16   STA $000C,X       ; Replace passenger +$0C with absolute scratch $0000. The caller does not check allocation success here.
88:96BC  16  16   SEP #$30
88:96BE   8   8   JSL $82825D       ; Apply one pixel downward, including on the transfer update.
88:96C2   8   8   RTS
```

### 88:96C3

Wait for the linked passenger to board.

```asm
; Source    M   X   Instruction       Interpretation
88:96C3   8   8   REP #$10
88:96C5   8  16   LDX $3B
88:96C7   8  16   LDA $0010,X       ; Read the linked record at +$10.
88:96CA   8  16   BIT #$02
88:96CC   8  16   SEP #$10
88:96CE   8   8   BEQ $88:96E2      ; Bit 1 clear leaves the carrier waiting.
88:96D0   8   8   LDA #$16
88:96D2   8   8   STA $03           ; Advance to step $16.
88:96D4   8   8   REP #$20
88:96D6  16   8   LDA #$0080
88:96D9  16   8   STA $1C           ; Set upward speed to half a pixel.
88:96DB  16   8   LDA #$00B4
88:96DE  16   8   STA $33           ; Set the full timer to 180.
88:96E0  16   8   SEP #$20
88:96E2   8   8   RTS
```

### 88:96E3

Count departure and prepare the dialogue window.

```asm
; Source    M   X   Instruction       Interpretation
88:96E3   8   8   DEC $33
88:96E5   8   8   BNE $88:9709      ; Move only on nonzero countdown results. Starting at 180 produces 179 vertical integrations on this path.
88:96E7   8   8   LDA #$18
88:96E9   8   8   STA $03           ; Select step $18 on expiration.
88:96EB   8   8   LDA #$80
88:96ED   8   8   STA $0000
88:96F0   8   8   LDA #$50
88:96F2   8   8   STA $0002
88:96F5   8   8   LDA #$58
88:96F7   8   8   STA $0004
88:96FA   8   8   LDA #$30
88:96FC   8   8   STA $0006
88:96FF   8   8   STZ $0008         ; Complete the five byte arguments at absolute scratch offsets 0, 2, 4, 6 and 8.
88:9702   8   8   JSL $83F74A       ; Attempt window allocation. The helper sets the global busy bit on success.
88:9706   8   8   JMP $979B         ; Tail-jump to the two speaker allocations.
```

### 88:9709

Integrate departure before its last update.

```asm
; Source    M   X   Instruction       Interpretation
88:9709   8   8   JSL $82825D       ; Subtract +$0080 from vertical position.
88:970D   8   8   RTS
```

### 88:970E

Enter the retained phase after the dialogue gate clears.

```asm
; Source    M   X   Instruction       Interpretation
88:970E   8   8   LDA $1F2C
88:9711   8   8   BMI $88:9717      ; A negative status keeps waiting.
88:9713   8   8   LDA #$04
88:9715   8   8   STA $01           ; Select outer phase 4. This dispatch still returns through the tracking and scroll tail.
88:9717   8   8   RTS
```

### 88:9718

Retain the carrier slot.

```asm
; Source    M   X   Instruction       Interpretation
88:9718   8   8   RTL               ; No work, release or rearming occurs in the terminal phase.
```

### 88:9719

Apply the high horizontal limit unless overridden.

```asm
; Source    M   X   Instruction       Interpretation
88:9719  16   8   LDX $3A
88:971B  16   8   BNE $88:974F      ; Nonzero +$3A skips both limits.
88:971D  16   8   LDA $1E58
88:9720  16   8   CLC
88:9721  16   8   ADC #$0100
88:9724  16   8   STA $0000         ; Save $1E58 plus 256.
88:9727  16   8   LDA $05
88:9729  16   8   CLC
88:972A  16   8   ADC #$FFC0
88:972D  16   8   CMP $0000
88:9730  16   8   BCC $88:973D      ; If integer X minus 64 is below this reference, check the lower limit.
88:9732  16   8   LDA $0000
88:9735  16   8   SBC #$FFC1        ; Carry remains set after CMP, so subtracting $FFC1 adds 63.
88:9738  16   8   STA $05           ; Cap X at $1E58 plus 319 and leave its fractional byte intact.
88:973A  16   8   STZ $1A           ; Stop horizontal motion.
88:973C  16   8   RTS
```

### 88:973D

Apply the low limit.

```asm
; Source    M   X   Instruction       Interpretation
88:973D  16   8   LDA $05
88:973F  16   8   CLC
88:9740  16   8   ADC #$FF80
88:9743  16   8   CMP #$1B00
88:9746  16   8   BCS $88:974F      ; Within ordinary flight coordinates, accept X at least $1B80.
88:9748  16   8   LDA #$1B80
88:974B  16   8   STA $05           ; Snap only integer X to 7040.
88:974D  16   8   STZ $1A           ; Zero horizontal speed.
88:974F  16   8   RTS
```

### 88:9750

Find an effect slot for the passenger clamp.

```asm
; Source    M   X   Instruction       Interpretation
88:9750   8   8   JSL $8282D3       ; Scan 31 records of 32 bytes at $1928 through $1CE8. The allocator returns word X and byte A.
```

### 88:9754

Create the clamp in the effect pool.

```asm
; Source    M   X   Instruction       Interpretation
88:9754   8  16   BNE $88:9770      ; A full pool skips all writes, including publication to scratch.
88:9756   8  16   INC $0000,X
88:9759   8  16   LDA #$2D
88:975B   8  16   STA $000A,X       ; Install effect ID $2D.
88:975E   8  16   STX $0000         ; Publish the allocated address as a word at absolute $0000.
88:9761   8  16   REP #$21
88:9763  16  16   LDA $08
88:9765  16  16   ADC #$FFE0
88:9768  16  16   STA $0008,X       ; Its integer Y is carrier Y minus 32.
88:976B  16  16   LDA $05
88:976D  16  16   STA $0005,X       ; Copy carrier X.
88:9770  16  16   SEP #$30          ; Restore byte registers on either path.
88:9772   8   8   RTS
```

### 88:9773

Find an enemy slot for the passenger.

```asm
; Source    M   X   Instruction       Interpretation
88:9773   8   8   JSL $828321       ; The allocator widens both registers then returns byte A and word X.
```

### 88:9777

Create the linked passenger.

```asm
; Source    M   X   Instruction       Interpretation
88:9777   8  16   BNE $88:9798      ; Failure skips creation and leaves +$3B unchanged.
88:9779   8  16   INC $0000,X
88:977C   8  16   LDA #$32
88:977E   8  16   STA $000A,X       ; Install enemy $32.
88:9781   8  16   STX $3B           ; Keep its slot address in the carrier.
88:9783   8  16   REP #$21
88:9785  16  16   LDA $08
88:9787  16  16   ADC #$FFC0
88:978A  16  16   STA $0008,X       ; Its initial integer Y is carrier Y minus 64.
88:978D  16  16   LDA $05
88:978F  16  16   STA $0005,X       ; Copy integer X.
88:9792  16  16   LDA $0000
88:9795  16  16   STA $000C,X       ; Link passenger +$0C to the clamp address in absolute scratch.
88:9798  16  16   SEP #$30          ; Narrow both registers even after failure.
88:979A   8   8   RTS
```

### 88:979B

Request two speaker actors in reverse variant-table order.

```asm
; Source    M   X   Instruction       Interpretation
88:979B   8   8   REP #$10
88:979D   8  16   LDY #$0001        ; Initialize word Y to 1.
88:97A0   8  16   JSL $828321       ; Look for a free enemy slot.
88:97A4   8  16   BNE $88:97B7      ; Stop on the first failure. A previous allocation is retained.
88:97A6   8  16   INC $0000,X
88:97A9   8  16   LDA #$3C
88:97AB   8  16   STA $000A,X       ; Install ID $3C.
88:97AE   8  16   LDA $CB0E,Y       ; Read variant 2 and then 0 at $86:CB0E indexed by Y.
88:97B1   8  16   STA $000B,X       ; Store that variant at child +$0B.
88:97B4   8  16   DEY
88:97B5   8  16   BPL $88:97A0      ; Repeat once while decremented Y is nonnegative.
88:97B7   8  16   SEP #$10          ; Restore byte indexes and return to the encounter caller.
88:97B9   8   8   RTS
```

### 80:D55D

Consume the published scroll anchor.

```asm
; Source    M   X   Instruction       Interpretation
80:D55D   8   8   REP #$31
80:D55F  16  16   LDX $1F2E         ; Read the slot address with word indexes. REP also cleared carry.
80:D562  16  16   BEQ $80:D582      ; A zero pointer leaves the background unchanged.
80:D564  16  16   LDA $0012,X
80:D567  16  16   ADC $1E4D
80:D56A  16  16   SEC
80:D56B  16  16   SBC $0005,X
80:D56E  16  16   STA $1E8D         ; Background X becomes the slot pivot plus camera left minus carrier integer X.
80:D571  16  16   LDA $0014,X
80:D574  16  16   CLC
80:D575  16  16   ADC $1E50
80:D578  16  16   SEC
80:D579  16  16   SBC $0008,X
80:D57C  16  16   STA $1E90         ; Background Y becomes its vertical pivot plus camera top minus carrier integer Y.
80:D57F  16  16   STZ $1F2E         ; Clear the global pointer after use. The carrier must publish it again.
80:D582  16  16   SEP #$30
80:D584   8   8   RTS
```

### 80:FA1C

Enter the linked vehicle controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FA1C   8   8   JSL $81D541       ; Dispatch an ID $11 record using the enemy directory.
80:FA20   8   8   RTS
```

### 81:D541

Select the linked vehicle phase.

```asm
; Source    M   X   Instruction       Interpretation
81:D541   8   8   LDA $3D
81:D543   8   8   TSB $11           ; Merge saved flag bits before the local call.
81:D545   8   8   LDX $01
81:D547   8   8   JSR ($D5C1,X)     ; Use the even phase offset from +$01. Phase 8 performs the retirement callback.
```

### 81:DA17

Resolve the vehicle destruction phase.

```asm
; Source    M   X   Instruction       Interpretation
81:DA17   8   8   LDA $02
81:DA19   8   8   BNE $81:DA2F      ; On subsequent visits skip the initial setup.
81:DA1B   8   8   INC $02
81:DA1D   8   8   LDA #$11
81:DA1F   8   8   JSL $848F07       ; Install the destruction state.
81:DA23   8   8   JSL $84A4AB       ; Request the initial effect.
81:DA27   8   8   LDA #$05
81:DA29   8   8   STA $35
81:DA2B   8   8   LDA #$03
81:DA2D   8   8   STA $36           ; Set three intervals of five updates, counting the first decrement immediately.
81:DA2F   8   8   DEC $35
81:DA31   8   8   BNE $81:DA83      ; Nothing more until this interval ends.
81:DA33   8   8   DEC $36
81:DA35   8   8   LDA #$05
81:DA37   8   8   STA $35           ; Reload the five-dispatch counter.
81:DA39   8   8   LDA $36
81:DA3B   8   8   ASL A
81:DA3C   8   8   TAX
81:DA3D   8   8   REP #$20
81:DA3F  16   8   LDA #$0508
81:DA42  16   8   STA $0004
81:DA45  16   8   LDA $C90D,X       ; Use the remaining interval index times two to select a signed X adjustment.
81:DA48  16   8   CLC
81:DA49  16   8   ADC $05
81:DA4B  16   8   STA $0000
81:DA4E  16   8   LDA $08
81:DA50  16   8   STA $0002
81:DA53  16   8   SEP #$20
81:DA55   8   8   JSL $84A462       ; Request a position-based effect.
81:DA59   8   8   LDA #$23
81:DA5B   8   8   JSL $8088A2       ; Submit the corresponding command.
81:DA5F   8   8   LDA $36
81:DA61   8   8   BNE $81:DA83      ; Return until the final interval ends.
81:DA63   8   8   LDA #$01
81:DA65   8   8   JSL $84A37F       ; Run the shared drop selector.
81:DA69   8   8   LDA $0B
81:DA6B   8   8   BMI $81:DA74      ; The carrier supplied parameter $80. Its sign bypasses normal placement rearm.
81:DA6D   8   8   JSL $828387       ; Rearm the ordinary nonlinked placement.
```

### 81:DA71

Return from ordinary vehicle removal.

```asm
; Source    M   X   Instruction       Interpretation
81:DA71   8  16   SEP #$10          ; Restore byte indexes after the rearm call.
81:DA73   8   8   RTS
```

### 81:DA74

Signal a linked retirement conditionally.

```asm
; Source    M   X   Instruction       Interpretation
81:DA74   8   8   JSL $828398       ; Release the vehicle directly, leaving its +$0C and +$32 available.
81:DA78   8   8   LDA $32
81:DA7A   8   8   BEQ $81:DA83      ; If +$32 is zero then no carrier notification occurs here.
81:DA7C   8   8   REP #$10
81:DA7E   8  16   LDX $0C           ; Reload the raw parent pointer.
81:DA80   8  16   INC $000E,X       ; Increment the carrier retirement byte using byte A and a 16-bit address.
81:DA83   8  16   SEP #$10          ; Both initial and repeated destruction updates restore byte indexes here.
81:DA85   8   8   RTS
```

## Sources

- `docs/parity/x1-intro/carrier-slot.md`
- `docs/parity/x1-intro/event-reservations.md`
- `XSharp.Enemies.X1/Enemies/Functional/RoadAttackerCarrier.cs`
- `XSharp.Tests/X1CarrierEngineTimerTests.cs`
- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `tools/parity/test_x1_road_readers.py`
- `tools/parity/native_road_carrier_bound.py`

## Open questions

- X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The bounded setup selects stage $00 marker 87 at $85:858B (file $02858B), type 2 ID $0E. At age zero it supplies the real foreground, checkpoint 1 limits at $86:A80F, player (6720,432), camera (6592,256) and seed $1234. Right is held on the isolated movement path of test_x1_bomb_slot_order. Later motion and camera coordinates come from the scheduler. This does not time an emulator, an entire playthrough, Rev 1 or the sequels.
- RoadCarrierMotion models group 8 with a transfer duration and tracks a latched camera origin. Here the CPU polls the live task byte and recomputes both bounds from the current player X during the hold. Their equivalence depends on the actual player lock and scheduler.
- The passenger and clamp allocations have no local retry. Later steps use the saved pointer or shared scratch without proving allocation success. Full-pool outcomes and execution order with retired or reused slots were not tested. Sound and dialogue calls are recorded only as CPU control transfers.
- The linked vehicle phase 8 callback is confirmed, including the nonzero +$32 requirement. No exhaustive survey of every vehicle termination path or every writer of +$32 was performed.
- Age counts logic visits. At 199 player X is 7007 and the event waits. At 200 player X is 7008, camera left 6880 and checkpoint becomes 2. At 201 the camera ceiling changes from 6912 to 7424 and slot $0E68 is reserved. A fork confirms camera 6879 waits, 6880 with all 15 headers occupied retries and a free header then suffices. The two CPU-side page requests occupy 202–218 and 219–235. Phase 2 starts at 236, first flight tick at 237 and the descent ends at 365.
- At $88:94E8 (file $0414E8), offsets 4,4,0,6,6,0 occur at visits 366,467,569,771,832,893. The four-word table starts at file $034B06. The 30-visit path is covered separately using a state copy. At integer X 7200, supplied player X 7103 and 7104 give velocity −352/256, 7105 gives +352/256. Command pulses recur every 30 visits starting at 266. No playback content is used.
- The managed comparison native_road_carrier_bound.py supplies those six observed player and selector pairs to RoadCarrierMotion.Advance and records its callback before allocation. At visit 695, $88:9719 keeps X 7488.25 and VX +1.375 while the measured method clamps to 7487.875 and stops. The two upper native stores at 885 and 893 retain fractions 0 and 3/8. The managed horizontal clamp is independent of the camera limit. An artificial 7168 ceiling matches the integer upper edge while isolating the fractional difference. Lower-bound overshoot retains 5/8 in the native single-step control.
- The ROM requests integer (7206,272), (7536,271), (7743,271) at visits 489,732,979. Managed origins are (7206,272), (7487,271), (7487,271). The comparison measures motion and requests only. World admission, managed camera and actor ordering still require a joint run. The native sample ends at 1024 before a projectile reaches $84:9D07 during visit 1025. The later $88:96E3 control starts independently with an injected countdown.
