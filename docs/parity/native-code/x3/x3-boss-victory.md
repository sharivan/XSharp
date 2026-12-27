# X3 — Blizzard Buffalo, the stage $0D window and the two stage exit timers

X3 USA review, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Blizzard Buffalo reports ordinary completion by incrementing $1F36 after the shared defeat worker posts a negative status. The stage $0C route writes $80 directly and marks a rematch bit instead. Under the normal active-stage gates, a positive byte starts a 480-count stage deadline and can request player action $1A. Its grounded branch sets facing and a signed speed but substate 4 unconditionally skips the center walk. The player delay is 32 or 248 dispatches. The intervening substate 6 leaves its value intact. The optional route requires nonzero $1F39, $1FAF different from 5, a stage other than $0C, and either stage ID at least 9 or zero $1FD5. Three separate evaluations control the timer, command and optional animation. The player rises only after a marker, then reports $FF outside the extended viewport. Either a negative status during stage selector 8 or expiry of its independent deadline advances to selector $0A. In stage $0D the completion store at $03:B970 (headerless offset $01B970) precedes the player. The same visit installs action $1A, then starts the deadline. Both tested histories reach $00:9D72 (file $001D72) 44 calls later with 436 remaining.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Blizzard Buffalo direct page | +$01 | 1 | Primary routine offset. A zero HP byte at the reviewed combat check selects routine 4. | `03:CA1C`, `03:CA36`, `03:C861` |
| Blizzard Buffalo direct page | +$02 | 1 | After defeat this byte selects the bank $3F worker action. Offsets 0, 2 and 4 control the inner delay, external event and final countdown. | `03:CA38`, `3F:E1CE`, `3F:E204`, `3F:E263` |
| Blizzard Buffalo direct page | +$03 | 1 | Nested worker selector. Worker 0 consumes offsets 0 and 2. Worker 2 consumes offsets 0, 2 and 4. | `03:CA3A`, `3F:E1D9`, `3F:E1F7`, `3F:E206`, `3F:E209`, `3F:E221`, `3F:E241`, `3F:E265` |
| Blizzard Buffalo direct page | +$0B | 1 | Cleared at Blizzard Buffalo defeat initialization. A zero value suppresses the two late global clears but allows the completion store. | `03:CD85`, `3F:E273` |
| Blizzard Buffalo direct page | +$27 | 1 | Boss HP. Tested as a complete byte on this branch. | `03:CA1A` |
| Blizzard Buffalo direct page | +$34 | 1 | Local completion status. Initialized to zero. Positive one is an intermediate state. The outer caller requires bit 7 set, satisfied by $FF at final expiry. | `02:E0C5`, `3F:E23D`, `3F:E28B`, `02:E0F2`, `02:E0F4` |
| Blizzard Buffalo direct page | +$35 | 1 | Countdown of 60 worker visits reused first in action 0 and then in action 4. Both loops decrement before testing the result. | `3F:E1F3`, `3F:E1FA`, `3F:E25F`, `3F:E268` |
| Blizzard Buffalo direct page | +$39 | 1 | Initial 60-count wait. Unlike +$35, zero is checked before decrementing. The Blizzard Buffalo initializer returns into that first check. | `02:E0CD`, `02:E0E6`, `02:E0EA`, `03:CD87`, `03:CD8B` |
| Blizzard Buffalo direct page | +$3A | 1 | Defeat selector separate from combat action and worker action. The shared helpers increment it in pairs from 0 to 2 and then 4. | `03:CA3C`, `03:CD7A`, `02:E0C7`, `02:E0C9`, `02:E0F6`, `02:E0F8` |
| Low WRAM | $0058 | 1 | External event status. Worker action 2 waits first for exactly 5 and later for any negative byte. Its producer and time base are untraced. | `3F:E22A`, `3F:E22D`, `3F:E258`, `3F:E25B` |
| Low WRAM | $1FC8 | 1 | Normal Blizzard Buffalo completion byte written to $FF outside stage $0C. | `03:CD9C` |
| Low WRAM | $1FDA | 1 | Alternate completion mask. Blizzard Buffalo sets bit 1 with TSB on stage $0C. | `03:CDAA` |
| Low WRAM | $1FB5 | 1 | Checkpoint selector forced to 1 by the alternate stage helper. | `04:D8EA` |
| Low WRAM | $1F36 | 1 | Shared stage status. Zero holds active play. Positive signed values request player exit. $80 takes the alternate route from active play. $FF from the rising player satisfies the negative test in the waiting route. | `03:CD9F`, `04:D8EF`, `04:81D0`, `00:9C7B`, `04:9E97`, `00:9D6D` |
| Low WRAM | $1F24 | 1 | A nonzero value blocks the player update at $00:D98B. The stage routine clears it on either nonzero status path. | `00:D986`, `00:D989`, `00:9C86`, `00:9C8E` |
| Low WRAM | $1F39 | 1 | Long-address gate byte in bank zero. Read independently at timer selection, optional command and countdown expiry. | `04:9DB7`, `04:9DF4`, `04:9E20` |
| Low WRAM | $1FAF | 1 | Progression byte. Exactly 5 suppresses each optional decision. Stage $0D stores 5 at $03:B975 on the same visit as the positive status. | `04:9DBD`, `04:9DFA`, `04:9E26` |
| Low WRAM | $1FAE | 1 | Stage ID. Zero bypasses the grounded facing calculation. Stage $0C selects the rematch gate and independently suppresses the player optional phase. | `04:D8CF`, `04:9D5A`, `04:9DC4`, `04:9E01`, `04:9E2D` |
| Low WRAM | $1FD5 | 1 | Nonzero suppresses the optional phase only for stage IDs below 9. Stage zero also consults this byte. | `04:9DCF`, `04:9E0C`, `04:9E3B` |
| Low WRAM | $1E5D | 2 | Integer camera X in pixels used by the initial direction comparison and final bounds test. | `04:9D67`, `02:D58F` |
| Low WRAM | $1E60 | 2 | Integer camera Y copied to $1E78 and $1E7E at initialization and subtracted again for the final bounds test. | `04:9D14`, `04:9D17`, `04:9D1A`, `02:D59E` |
| Low WRAM | $1E80 | 8 | Four consecutive words loaded with -32, 288, -32 and 288. The consumers are outside this trace. | `04:9D20`, `04:9D29`, `04:9D23`, `04:9D2C` |
| Player at $09D8 | +$01 | 1 | Primary phase. Offset 2 enters the player handler with the exit gate. | `04:8054`, `04:8056` |
| Player at $09D8 | +$02 | 1 | Action byte. $1A runs the victory sequence. After leaving the viewport the player changes to $18. | `04:81D7`, `04:823F`, `04:A86E`, `04:B900`, `04:A857` |
| Player at $09D8 | +$03 | 1 | Even byte offset for eight substates of action $1A. Ground setup selects 4. The next dispatch bypasses walking and selects 6. | `04:B902`, `04:9CFD`, `04:9D46`, `04:9D56`, `04:9D90`, `04:9DB5`, `04:9DF2`, `04:9E42`, `04:9E50`, `04:9E6E` |
| Player at $09D8 | +$05 | 2 | Integer X sampled before the facing decision and after rising movement. Auxiliary records copy this word without the preceding fractional byte. | `04:9D64`, `02:D58D`, `04:B155` |
| Player at $09D8 | +$08 | 2 | Integer Y used for the final viewport test and the optional actor position. | `02:D59C`, `04:B15A` |
| Player at $09D8 | +$0F | 1 | Animation flags. Bit 7 terminates a phase before any bit 0 side effect. | `04:9E4A`, `04:9E4C`, `04:9E59`, `04:9E68`, `04:9E6A` |
| Player at $09D8 | +$1A | 2 | Signed 8.8 horizontal velocity. The grounded branch stores plus or minus 376 subpixels per update. The final marker clears the word before rising. | `04:9D7D`, `04:AF7F`, `04:9E7A` |
| Player at $09D8 | +$1C | 2 | Signed 8.8 vertical velocity. An upward value of 2726 is subtracted from Y by the rise integrator on the following call. | `04:AF84`, `04:9E7F`, `04:9E8C` |
| Player at $09D8 | +$1E | 1 | Airborne acceleration from the fifth byte of the six-byte motion record. At DBR $06 the row for $1A starts at $06:B2C0 and gives $40. | `04:AF71`, `04:AF88`, `04:AF8B` |
| Player at $09D8 | +$27 | 1 | Health at $09FF. Stage processing and player entry check a full byte. Defeat preparation masks off bit 7 separately. | `00:9C60`, `04:81DD`, `04:D1CA`, `04:D1CD` |
| Player at $09D8 | +$2B | 1 | Contact flags read by themselves during substate 2. Bit 2 restarts grounded setup. | `04:800E`, `04:9D8A`, `04:9D8C` |
| Player at $09D8 | +$2C | 1 | Second contact byte ORed with +$2B on the regular player entry. | `04:8010` |
| Player at $09D8 | +$31 | 2 | Descriptor offset initialized to $CE45. The subsequent setup reloads either $CE45 or $D6A8 from the usual data bank. | `04:9D82`, `04:A645`, `04:A64A`, `04:A65F`, `04:A664` |
| Player at $09D8 | +$5E | 1 | Combined contact flags used by substate 0. Floor bit 2 from either original mask suffices at this point. | `04:8012`, `04:9D3E`, `04:9D40` |
| Player at $09D8 | +$64 | 1 | Progress value set to $0C before the departure animation and incremented on the rising transition. | `04:9E52`, `04:9E70` |
| Player at $09D8 | +$69 | 1 | Direction byte. Bit 6 controls the sign of the provisional horizontal speed. Stage zero skips the store. | `04:9D60`, `04:9D71`, `04:9D76`, `04:9D78` |
| Player at $09D8 | +$8B | 2 | Player delay word at $0A63. The only values loaded by this path are $0020 and $00F8. Substate 8 decrements it. | `04:9DD6`, `04:9DD8`, `04:9DDE`, `04:9DE2`, `04:9E1A` |
| Player at $09D8 | +$AD | 1 | Animation selector cached by the shared wrapper before the long setup call. | `04:B8F4` |
| Player at $09D8 | +$B6 | 1 | Nonzero selects the alternate grounded setup and group $4A. | `04:A63E`, `04:A640` |
| Reserved auxiliary slot in X | +$00 | 2 | Both header bytes must be zero. Success increments only the first byte to mark activity. | `02:D85E`, `02:D861`, `04:B133` |
| Reserved auxiliary slot in X | +$0A | 2 | Type and subtype installed separately as $10 and $22 on the optional nonterminal marker. | `04:B138`, `04:B13D` |
| Reserved auxiliary slot in X | +$11 | 1 | Only bits 4 through 6 of the player attributes are copied. | `04:B142`, `04:B144` |
| Bank-zero stage controller | +$D1 | 1 | Outer mode selector. Offset 4 enters the stage controller. | `00:99F9`, `00:99FB` |
| Bank-zero stage controller | +$D2 | 1 | Stage selector. Active 4 tests health before transition status. Offset 8 polls for a negative status with a timeout. Offset $0A dispatches after either condition. | `00:9AD6`, `00:9C67`, `00:9C84`, `00:9C8C`, `00:9D74` |
| Bank-zero stage controller | +$D3 | 1 | Nested selector cleared on entry to offset $0A before the new table is indexed. | `00:9D76`, `00:9D79` |
| Bank-zero stage controller | +$D6 | 2 | Independent stage deadline initialized to 480 by the positive completion path. The zero-health branch writes only the low byte for a different state. The first decrement follows the status visit. With one remaining neither the fixed slot nor the player runs before selector $0A. | `00:9C6B`, `00:9C93`, `00:9C97`, `00:9D61` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:9A02` | `D6 9A` | `00` | `00:9AD6` | `00:99FB` | Stage mode 4 indexes the bank-zero outer table at $99FE + 4. |
| `00:9ADF` | `28 9C` | `00` | `00:9C28` | `00:9AD8` | Stage offset 4 enters the active update where completion is sampled. |
| `00:9AE1` | `DE 9C` | `00` | `00:9CDE` | `00:9AD8` | Stage offset 6 enters the separate zero-health path. |
| `00:9AE3` | `5F 9D` | `00` | `00:9D5F` | `00:9AD8` | Stage offset $08 enters the separate deadline loop. |
| `00:9AE5` | `79 9D` | `00` | `00:9D79` | `00:9AD8` | Stage offset $0A begins the next nested dispatch after the deadline or exit signal. |
| `00:9AE9` | `1B 9F` | `00` | `00:9F1B` | `00:9AD8` | Stage offset $0E enters the alternate path on an already negative transition. |
| `00:9C3E` | `99 9C` | `00` | `00:9C99` | `00:9C3D` | Return without running the ordinary stage checks. |
| `00:9C52` | `57 D9` | `00` | `00:D957` | `00:9C51` | Shared service also called by stage offset 8. |
| `00:9C5B` | `59 DD` | `00` | `00:DD59` | `00:9C5A` | Shared update service before the health check. |
| `00:9D68` | `57 D9` | `00` | `00:D957` | `00:9D67` | First service before the status reread. |
| `00:9D6B` | `59 DD` | `00` | `00:DD59` | `00:9D6A` | Second service before the status reread. |
| `00:9D7E` | `A2 9D` | `00` | `00:9DA2` | `00:9D7B` | Nested selector zero after positive-request completion or timeout. |
| `00:D98C` | `00 80 04` | encoded | `04:8000` | `00:D98B` | Conditional player update from the stage service. |
| `00:DD5A` | `A0 8D 03` | encoded | `03:8DA0` | `00:DD59` | Last shared call before the stage checks. |
| `00:FCA2` | `61 C8 03` | encoded | `03:C861` | `00:FCA1` | Long call from the bank-zero veneer to Blizzard Buffalo. |
| `02:E0D6` | `CA D1 04` | encoded | `04:D1CA` | `02:E0D5` | Shared service during initialization. |
| `02:E0E3` | `36 D6 02` | encoded | `02:D636` | `02:E0E2` | Shared long tail transfer within bank $02. |
| `02:E0EF` | `C9 E1 3F` | encoded | `3F:E1C9` | `02:E0EE` | CPU-side service polled after the delay. |
| `03:C86A` | `7A CD` | `03` | `03:CD7A` | `03:C863` | Primary offset 4 enters the three-way defeat dispatch. |
| `03:CA41` | `67 B9 04` | encoded | `04:B967` | `03:CA40` | Set the defeat animation after clearing all three local selectors. |
| `03:CD7F` | `85 CD` | `03` | `03:CD85` | `03:CD7C` | Offset 0 initializes defeat. |
| `03:CD81` | `8B CD` | `03` | `03:CD8B` | `03:CD7C` | Offset 2 waits for completion. |
| `03:CD83` | `8F CD` | `03` | `03:CD8F` | `03:CD7C` | Offset 4 commits completion. |
| `03:CD88` | `BA E0 02` | encoded | `02:E0BA` | `03:CD87` | Long call to the common defeat initializer. |
| `03:CD8C` | `E6 E0 02` | encoded | `02:E0E6` | `03:CD8B` | Long jump to the countdown and completion helper. |
| `03:CD95` | `CF D8 04` | encoded | `04:D8CF` | `03:CD94` | Return the stage comparison. |
| `03:CDA5` | `E1 D8 04` | encoded | `04:D8E1` | `03:CDA4` | Alternate completion helper for stage $0C. |
| `03:CDAE` | `28 D9 02` | encoded | `02:D928` | `03:CDAD` | Boss slot release. |
| `04:80C1` | `D0 81` | `04` | `04:81D0` | `04:8056` | Player phase $02 at table $80BF enters the transition gate. |
| `04:81E2` | `6C A8` | `04` | `04:A86C` | `04:81E1` | The positive exit gate diverts before ordinary player preparation. |
| `04:8263` | `64 93` | `04` | `04:9364` | `04:8241` | Offset $18 selects a single RTS at $04:9364. |
| `04:8265` | `FD 9C` | `04` | `04:9CFD` | `04:8241` | Selector $1A indexes $824B + $1A in program bank $04. |
| `04:9D02` | `12 9D` | `04` | `04:9D12` | `04:9CFF` | Substate 0. Initialize the victory sequence. |
| `04:9D04` | `8A 9D` | `04` | `04:9D8A` | `04:9CFF` | Substate 2. Check for landing. |
| `04:9D06` | `98 9D` | `04` | `04:9D98` | `04:9CFF` | Substate 4. Bypass the nearby center comparison and set up the delay. |
| `04:9D08` | `F0 9D` | `04` | `04:9DF0` | `04:9CFF` | Substate 6. Advance without decrementing and test the command gate. |
| `04:9D0A` | `18 9E` | `04` | `04:9E18` | `04:9CFF` | Substate 8. Count down and reevaluate the optional phase. |
| `04:9D0C` | `4A 9E` | `04` | `04:9E4A` | `04:9CFF` | Substate 10. Check the optional marker and secondary effect. |
| `04:9D0E` | `68 9E` | `04` | `04:9E68` | `04:9CFF` | Substate 12. Select the rising state on the departure marker. |
| `04:9D10` | `8C 9E` | `04` | `04:9E8C` | `04:9CFF` | Substate 14. Move and test completion. |
| `04:9D34` | `D6 B6` | `04` | `04:B6D6` | `04:9D33` | Shared setup call before the first floor decision. |
| `04:9D4B` | `67 AF` | `04` | `04:AF67` | `04:9D4A` | Read player motion parameters for an airborne entry. |
| `04:9D52` | `F4 B8` | `04` | `04:B8F4` | `04:9D51` | Select the airborne animation without falling through to grounded setup. |
| `04:9D87` | `3C A6` | `04` | `04:A63C` | `04:9D86` | Refresh player state after selecting facing. |
| `04:9D96` | `6C B8` | `04` | `04:B86C` | `04:9D95` | Airborne movement when ground contact is absent. |
| `04:9DE7` | `F4 B8` | `04` | `04:B8F4` | `04:9DE6` | Common animation entry for both delay seeds. |
| `04:9E14` | `BC 84 00` | encoded | `00:84BC` | `04:9E13` | Optional CPU-side command before the delay loop. |
| `04:9E47` | `F4 B8` | `04` | `04:B8F4` | `04:9E46` | Select the optional animation when the final gate succeeds. |
| `04:9E57` | `F4 B8` | `04` | `04:B8F4` | `04:9E56` | Begin the departure animation after either branch. |
| `04:9E63` | `27 B1` | `04` | `04:B127` | `04:9E62` | Auxiliary request from the nonterminal bit 0 branch. |
| `04:9E66` | `FB B8` | `04` | `04:B8FB` | `04:9E65` | Advance the optional pose once. |
| `04:9E86` | `F4 B8` | `04` | `04:B8F4` | `04:9E85` | Install the rising animation. |
| `04:9E89` | `FB B8` | `04` | `04:B8FB` | `04:9E88` | Advance the current animation. |
| `04:9E8D` | `71 B8` | `04` | `04:B871` | `04:9E8C` | Movement wrapper called during the final rise. |
| `04:9E90` | `8A D5 02` | encoded | `02:D58A` | `04:9E8F` | Viewport bounds test after movement. |
| `04:9E9B` | `55 A8` | `04` | `04:A855` | `04:9E9A` | Final player action request. |
| `04:A85A` | `00 B9` | `04` | `04:B900` | `04:A859` | Reset substate and store action $18. |
| `04:A871` | `00 B9` | `04` | `04:B900` | `04:A870` | Install player action $1A. |
| `04:B12A` | `2F 87 00` | encoded | `00:872F` | `04:B129` | Queue a graphics transfer before attempting the allocation. |
| `04:B12E` | `59 D8 02` | encoded | `02:D859` | `04:B12D` | Find a free auxiliary actor record. |
| `04:B86D` | `F8 D6 02` | encoded | `02:D6F8` | `04:B86C` | Shared accelerated motion. |
| `04:B872` | `8E D7 02` | encoded | `02:D78E` | `04:B871` | Shared velocity integration. |
| `04:B8F7` | `67 B9 04` | encoded | `04:B967` | `04:B8F6` | Long pointer to animation setup in the same bank. |
| `04:B8FC` | `4A B9 04` | encoded | `04:B94A` | `04:B8FB` | Long pointer to the animation clock in the same bank. |
| `3F:E1D3` | `D9 E1` | `3F` | `3F:E1D9` | `3F:E1D0` | Worker action 0 enters the second countdown. |
| `3F:E1D5` | `09 E2` | `3F` | `3F:E209` | `3F:E1D0` | Worker action 2 dispatches on +$03. |
| `3F:E1D7` | `68 E2` | `3F` | `3F:E268` | `3F:E1D0` | Worker action 4 decrements the last timer and sets the completion byte. |
| `3F:E1DF` | `93 E3` | `3F` | `3F:E393` | `3F:E1DE` | Common presentation path for worker action zero. |
| `3F:E1E1` | `E5 E1` | `3F` | `3F:E1E5` | `3F:E1DB` | Worker substate 0 initializes the local timer. |
| `3F:E1E3` | `FA E1` | `3F` | `3F:E1FA` | `3F:E1DB` | Worker substate 2 consumes the local timer. |
| `3F:E1E6` | `8E E2 3F` | encoded | `3F:E28E` | `3F:E1E5` | Same-bank long call to the preparation helper. |
| `3F:E1FF` | `BA E2 3F` | encoded | `3F:E2BA` | `3F:E1FE` | Same-bank long call at expiration. |
| `3F:E20E` | `14 E2` | `3F` | `3F:E214` | `3F:E20B` | Worker action 2, substate 0 starts the next event. |
| `3F:E210` | `2A E2` | `3F` | `3F:E22A` | `3F:E20B` | Worker action 2, substate 2 waits for a value of 5. |
| `3F:E212` | `58 E2` | `3F` | `3F:E258` | `3F:E20B` | Worker action 2, substate 4 waits for a negative byte. |
| `3F:E21C` | `AF 81 00` | encoded | `00:81AF` | `3F:E21B` | External event setup. |
| `3F:E228` | `93 E3` | `3F` | `3F:E393` | `3F:E227` | Shared presentation path. |
| `3F:E253` | `FC E2` | `3F` | `3F:E2FC` | `3F:E252` | Optional service during the continuing path. |
| `3F:E256` | `4A E3` | `3F` | `3F:E34A` | `3F:E255` | Separate continuing path when the event value is not 5. |
| `3F:E3A2` | `36 D6 02` | encoded | `02:D636` | `3F:E3A1` | Common presentation helper after the worker step. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:FCA1

Blizzard Buffalo entry veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FCA1   8   8   JSL $03C861       ; Use the long handler in bank $03, then return to the local dispatcher.
00:FCA5   8   8   RTS
```

### 03:C861

Blizzard Buffalo uses routine offsets as byte indices.

```asm
; Source    M   X   Instruction       Interpretation
03:C861   8   8   LDX $01           ; The victory entry requires +$01 = 4.
03:C863   8   8   JMP ($C866,X)     ; Resolve the word at $03:C866 plus the routine offset.
```

### 03:CA1A

The boss combat path branches to the defeat initializer after a zero scan result.

```asm
; Source    M   X   Instruction       Interpretation
03:CA1A   8   8   LDA $27           ; Load the full boss HP byte.
03:CA1C   8   8   BEQ $03:CA34      ; Zero branches to $03:CA34, before the body contact checks.
```

### 03:CA34

A defeated Blizzard Buffalo enters routine 4 with a fresh defeat selector.

```asm
; Source    M   X   Instruction       Interpretation
03:CA34   8   8   LDA #$04
03:CA36   8   8   STA $01           ; Request primary routine 4.
03:CA38   8   8   STZ $02           ; Clear combat action and its substate.
03:CA3A   8   8   STZ $03
03:CA3C   8   8   STZ $3A           ; Clear the independent selector +$3A before the first defeat dispatch.
03:CA3E   8   8   LDA #$0D
03:CA40   8   8   JSL $04B967       ; Initialize the defeat animation.
```

### 03:CD7A

Select a defeat step independently of the old combat action.

```asm
; Source    M   X   Instruction       Interpretation
03:CD7A   8   8   LDX $3A           ; Load the byte offset set to zero at defeat.
03:CD7C   8   8   JMP ($CD7F,X)     ; Read one of three pointers in program bank $03.
```

### 03:CD85

Blizzard Buffalo calls the shared initialization before falling into the waiting tail.

```asm
; Source    M   X   Instruction       Interpretation
03:CD85   8   8   STZ $0B           ; Clear the local variant.
03:CD87   8   8   JSL $02E0BA       ; Use JSL for this boss. Return resumes at the adjacent tail call.
03:CD8B   8   8   JML $02E0E6       ; Tail jump to the wait helper on the initialization update and on later dispatches with offset 2.
```

### 02:E0BA

Prepare a shared defeat delay of 60 and select the next boss substate.

```asm
; Source    M   X   Instruction       Interpretation
02:E0BA   8   8   SEP #$30          ; Normalize accumulator and index widths.
02:E0BC   8   8   STZ $00CB         ; Clear three consecutive shared bytes at $00CB through $00CD.
02:E0BF   8   8   STZ $00CC
02:E0C2   8   8   STZ $00CD
02:E0C5   8   8   STZ $34           ; Clear the local byte later polled for a negative value.
02:E0C7   8   8   INC $3A           ; Increment +$3A twice to move from offset zero to two.
02:E0C9   8   8   INC $3A
02:E0CB   8   8   LDA #$3C
02:E0CD   8   8   STA $39           ; Write 60 to the local countdown.
02:E0CF   8   8   STZ $1F1F         ; Clear two shared bytes at $1F1F and $1F20.
02:E0D2   8   8   STZ $1F20
02:E0D5   8   8   JSL $04D1CA       ; Adjust player request and control flags if the low seven health bits are nonzero.
02:E0D9   8   8   LDA #$7F
02:E0DB   8   8   STA $1F4F         ; Set the shared byte $1F4F to $7F.
02:E0DE   8   8   LDA $38
02:E0E0   8   8   TSB $11           ; Merge the saved attribute byte into the live flags.
02:E0E2   8   8   JML $02D636       ; Tail jump to the common presentation service.
```

### 04:D1CA

The common defeat initializer can also request a player state change.

```asm
; Source    M   X   Instruction       Interpretation
04:D1CA   8   8   LDA $09FF
04:D1CD   8   8   AND #$7F          ; Mask health to the low seven bits, unlike the later stage and player transition gates.
04:D1CF   8   8   BEQ $04:D1EE      ; A zero result returns without touching player flags.
04:D1D1   8   8   LDA $0A7D
04:D1D4   8   8   BIT #$10
04:D1D6   8   8   BNE $04:D1E9      ; Existing bit 4 of $0A7D selects the alternate flag write.
04:D1D8   8   8   LDA #$9E
04:D1DA   8   8   STA $0A7B         ; Otherwise place $9E at player +$A3.
04:D1DD   8   8   LDA #$80
04:D1DF   8   8   TRB $0A7D         ; Clear bit 7 of $0A7D.
04:D1E2   8   8   STA $0A46         ; Store $80 at player +$6E.
04:D1E5   8   8   STZ $0A08         ; Clear player +$30.
04:D1E8   8   8   RTL
```

### 04:D1E9

Alternate player flag branch.

```asm
; Source    M   X   Instruction       Interpretation
04:D1E9   8   8   LDA #$20
04:D1EB   8   8   TSB $0A7D         ; Set bit 5 without changing the other bits in $0A7D.
04:D1EE   8   8   RTL               ; The zero-health branch joins at this RTL.
```

### 02:E0E6

Check the remaining delay before decrementing it.

```asm
; Source    M   X   Instruction       Interpretation
02:E0E6   8   8   LDA $39
02:E0E8   8   8   BEQ $02:E0EE      ; Only a zero on entry calls the next service.
02:E0EA   8   8   DEC $39           ; The last decrement to zero still follows the ordinary wait path.
02:E0EC   8   8   BRA $02:E0E2      ; Use the same presentation tail as the initializer.
```

### 02:E0EE

A negative local completion byte advances to the boss-specific final entry.

```asm
; Source    M   X   Instruction       Interpretation
02:E0EE   8   8   JSL $3FE1C9       ; Call the shared service once the countdown was already zero.
02:E0F2   8   8   LDA $34
02:E0F4   8   8   BPL $02:E0FA      ; Bit 7 clear leaves the selector at two.
02:E0F6   8   8   INC $3A           ; Increment twice to select offset four on the next boss dispatch.
02:E0F8   8   8   INC $3A
02:E0FA   8   8   RTL
```

### 3F:E1C9

The defeat worker dispatches on boss +$02 after the initial wait.

```asm
; Source    M   X   Instruction       Interpretation
3F:E1C9   8   8   LDA #$7F
3F:E1CB   8   8   STA $1F4F         ; Refresh $1F4F with $7F on each call.
3F:E1CE   8   8   LDX $02           ; Read the boss action byte, cleared at defeat.
3F:E1D0   8   8   JMP ($E1D3,X)     ; Select one of three program-bank words. The boss-level selector +$3A remains separate.
```

### 3F:E1D9

Worker action zero uses another table and then a common return path.

```asm
; Source    M   X   Instruction       Interpretation
3F:E1D9   8   8   LDX $03
3F:E1DB   8   8   JSR ($E1E1,X)     ; Choose setup or countdown by the boss substate +$03.
3F:E1DE   8   8   JMP $E393         ; Both return into the same presentation tail.
```

### 3F:E1E5

Initialize a second independent 60-count delay.

```asm
; Source    M   X   Instruction       Interpretation
3F:E1E5   8   8   JSL $3FE28E       ; Invoke the shared preparation step.
3F:E1E9   8   8   LDA #$F6
3F:E1EB   8   8   LDY #$03
3F:E1ED   8   8   JSL $00856D       ; Issue the CPU-side setup request before the countdown.
3F:E1F1   8   8   LDA #$3C
3F:E1F3   8   8   STA $35           ; The second countdown uses +$35. The earlier wait used +$39.
3F:E1F5   8   8   LDA #$02
3F:E1F7   8   8   STA $03           ; Set the worker substate to two.
3F:E1F9   8   8   RTS
```

### 3F:E1FA

Decrement the second delay before evaluating expiration.

```asm
; Source    M   X   Instruction       Interpretation
3F:E1FA   8   8   DEC $35
3F:E1FC   8   8   BNE $3F:E208      ; A nonzero remainder returns to the presentation tail immediately.
3F:E1FE   8   8   JSL $3FE2BA       ; Only on the decrement from one to zero run the follow-up helper.
3F:E202   8   8   LDA #$02
3F:E204   8   8   STA $02           ; Select worker action 2.
3F:E206   8   8   STZ $03           ; Reset the worker substate to zero.
3F:E208   8   8   RTS
```

### 3F:E209

Worker action 2 has three branches selected by substate.

```asm
; Source    M   X   Instruction       Interpretation
3F:E209   8   8   LDX $03
3F:E20B   8   8   JMP ($E20E,X)     ; Use the direct byte offset into the second worker table.
```

### 3F:E214

Set up the external event watched by worker action 2.

```asm
; Source    M   X   Instruction       Interpretation
3F:E214   8   8   LDA #$96
3F:E216   8   8   XBA
3F:E217   8   8   LDA #$F6
3F:E219   8   8   LDX #$20
3F:E21B   8   8   JSL $0081AF       ; Pass the combined accumulator and X argument to the external service. Its completion timing is not inferred here.
3F:E21F   8   8   LDA #$02
3F:E221   8   8   STA $03           ; Move the worker to substate 2.
3F:E223   8   8   LDA #$01
3F:E225   8   8   STA $36           ; Set the local marker to one.
3F:E227   8   8   JMP $E393         ; Use the shared presentation tail.
```

### 3F:E22A

The worker waits for the exact byte value 5 before signaling the intermediate milestone.

```asm
; Source    M   X   Instruction       Interpretation
3F:E22A   8   8   LDA $0058
3F:E22D   8   8   CMP #$05
3F:E22F   8   8   BNE $3F:E249      ; Every value other than 5 takes the continuing path.
3F:E231   8   8   LDA $1EAA
3F:E234   8   8   BEQ $3F:E23B      ; A zero $1EAA leaves $00C1 unchanged.
3F:E236   8   8   LDA #$02
3F:E238   8   8   TRB $00C1         ; Otherwise clear only bit 1 of $00C1.
3F:E23B   8   8   LDA #$01
3F:E23D   8   8   STA $34           ; The first write is positive one. This is insufficient for the caller at $02:E0F4 to advance.
3F:E23F   8   8   LDA #$04
3F:E241   8   8   STA $03           ; Select substate 4.
3F:E243   8   8   LDA #$29
3F:E245   8   8   JML $018000       ; Tail jump to the command service.
```

### 3F:E249

Continue polling without committing the negative completion status.

```asm
; Source    M   X   Instruction       Interpretation
3F:E249   8   8   CMP #$03
3F:E24B   8   8   BCS $3F:E255      ; Values at least 3, other than the handled value 5, skip the optional helper.
3F:E24D   8   8   LDA $1FAE
3F:E250   8   8   BEQ $3F:E255      ; Stage zero also skips the local helper.
3F:E252   8   8   JSR $E2FC         ; The helper only runs for lower values and a nonzero stage.
3F:E255   8   8   JMP $E34A         ; Use the separate continuation tail.
```

### 3F:E258

A negative value of the same external byte starts the final 60-count delay.

```asm
; Source    M   X   Instruction       Interpretation
3F:E258   8   8   LDA $0058
3F:E25B   8   8   BPL $3F:E267      ; Nonnegative values return without starting the final countdown.
3F:E25D   8   8   LDA #$3C
3F:E25F   8   8   STA $35           ; Reuse +$35 for another 60-count interval.
3F:E261   8   8   LDA #$04
3F:E263   8   8   STA $02           ; Switch the worker action to 4.
3F:E265   8   8   STZ $03           ; Reset the worker substate.
3F:E267   8   8   RTL
```

### 3F:E268

The final worker countdown publishes a negative completion byte even when the global clears are bypassed.

```asm
; Source    M   X   Instruction       Interpretation
3F:E268   8   8   DEC $35
3F:E26A   8   8   BNE $3F:E28D      ; A nonzero count skips the completion store.
3F:E26C   8   8   LDA $09FF
3F:E26F   8   8   AND #$7F
3F:E271   8   8   BEQ $3F:E289      ; No low health bits skips the shared clears but still commits completion.
3F:E273   8   8   LDA $0B
3F:E275   8   8   BEQ $3F:E289      ; A zero boss variant, as initialized by Blizzard Buffalo, also bypasses the clears.
3F:E277   8   8   LDA $1FAE
3F:E27A   8   8   CMP #$0B
3F:E27C   8   8   BNE $3F:E283      ; A stage other than $0B proceeds to the clears.
3F:E27E   8   8   LDA $0CC8
3F:E281   8   8   BNE $3F:E289      ; For stage $0B a nonzero byte at $0CC8 suppresses both clears.
3F:E283   8   8   STZ $1F45         ; Clear $1F45 and $1F4F only for the admitted conditions.
3F:E286   8   8   STZ $1F4F
3F:E289   8   8   LDA #$FF
3F:E28B   8   8   STA $34           ; Write $FF to +$34 for the caller at $02:E0F2.
3F:E28D   8   8   RTL
```

### 3F:E393

Choose between two presentation tails or an immediate return.

```asm
; Source    M   X   Instruction       Interpretation
3F:E393   8   8   LDA $1F72
3F:E396   8   8   BNE $3F:E3A5      ; When $1F72 is nonzero, return immediately.
3F:E398   8   8   LDA $1EAA
3F:E39B   8   8   BEQ $3F:E3A1      ; Otherwise zero at $1EAA chooses the normal presentation path.
```

### 3F:E39D

Alternative presentation path.

```asm
; Source    M   X   Instruction       Interpretation
3F:E39D   8   8   JML $00E480       ; Tail jump when $1F72 is zero and $1EAA is nonzero.
```

### 3F:E3A1

Normal presentation path.

```asm
; Source    M   X   Instruction       Interpretation
3F:E3A1   8   8   JML $02D636       ; Use the shared visibility helper also called during the initial wait.
```

### 3F:E3A5

Immediate worker return.

```asm
; Source    M   X   Instruction       Interpretation
3F:E3A5   8   8   RTL               ; The outer caller checks the completion byte after this return.
```

### 03:CD8F

Blizzard Buffalo completes the ordinary-stage route.

```asm
; Source    M   X   Instruction       Interpretation
03:CD8F   8   8   LDA #$80
03:CD91   8   8   TRB $1F3F         ; Clear bit 7 of $1F3F before testing the stage.
03:CD94   8   8   JSL $04D8CF       ; Compare stage ID against $0C.
03:CD98   8   8   BEQ $03:CDA4      ; Equality selects the separate rematch branch.
03:CD9A   8   8   LDA #$FF
03:CD9C   8   8   STA $1FC8         ; Mark $1FC8 with $FF.
03:CD9F   8   8   INC $1F36         ; Increment the shared transition byte. From zero the result is positive and eligible for the player request.
03:CDA2   8   8   BRA $03:CDAD      ; Both routes eventually release the current slot.
```

### 03:CDA4

The stage $0C branch uses the rematch helper and a different completion mask.

```asm
; Source    M   X   Instruction       Interpretation
03:CDA4   8   8   JSL $04D8E1       ; Enter the alternate completion service.
03:CDA8   8   8   LDA #$02
03:CDAA   8   8   TSB $1FDA         ; OR bit 1 into $1FDA while preserving the other completion bits.
03:CDAD   8   8   JML $02D928       ; Retire the boss slot.
```

### 04:D8CF

Return the stage comparison in Z.

```asm
; Source    M   X   Instruction       Interpretation
04:D8CF   8   8   LDA $1FAE         ; Read the current stage ID as a byte.
04:D8D2   8   8   CMP #$0C          ; Equality with $0C selects the alternate completion path.
04:D8D4   8   8   RTL
```

### 04:D8E1

The alternate boss completion path sets a negative transition status directly.

```asm
; Source    M   X   Instruction       Interpretation
04:D8E1   8   8   LDA $8917
04:D8E4   8   8   JSL $0084BC       ; Issue the shared command before writing the two global values.
04:D8E8   8   8   LDA #$01
04:D8EA   8   8   STA $1FB5         ; Write checkpoint selector 1.
04:D8ED   8   8   LDA #$80
04:D8EF   8   8   STA $1F36         ; Set $1F36 to $80. The player request gate rejects this negative byte.
04:D8F2   8   8   RTL
```

### 02:D928

Retire the active slot by clearing three words.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Clear activity and primary routine together.
02:D92C  16   8   STZ $02           ; Clear action and phase together.
02:D92E  16   8   STZ $0E           ; Clear the two presentation bytes without resetting the entire slot.
02:D930  16   8   SEP #$20
02:D932   8   8   RTL
```

### 00:99F9

The outer selector distinguishes stage processing from other modes.

```asm
; Source    M   X   Instruction       Interpretation
00:99F9   8   8   LDX $D1           ; Use the byte offset in $D1.
00:99FB   8   8   JMP ($99FE,X)     ; Selector 4 reaches the nested stage dispatcher in bank zero.
```

### 00:9AD6

The bank-zero stage controller dispatches on byte offset $D2.

```asm
; Source    M   X   Instruction       Interpretation
00:9AD6   8   8   LDX $D2           ; Read the stage selector, separate from player +$02.
00:9AD8   8   8   JMP ($9ADB,X)     ; Look up the destination word in program bank zero. The active, wait and transition selectors share this table.
```

### 00:9C28

Stage selector 4 checks whether to skip the active pass before checking health or completion.

```asm
; Source    M   X   Instruction       Interpretation
00:9C28   8   8   LDA $1F32
00:9C2B   8   8   BPL $00:9C40      ; With bit 7 clear continue directly.
00:9C2D   8   8   INC $1F32
00:9C30   8   8   LDA #$80
00:9C32   8   8   TSB $1F32         ; Otherwise increment the byte and force its high bit back on.
00:9C35   8   8   LDA $1F32
00:9C38   8   8   AND $1F33
00:9C3B   8   8   BEQ $00:9C40      ; Only a zero intersection with $1F33 proceeds.
00:9C3D   8   8   JMP $9C99         ; A nonzero intersection returns before the status sample.
```

### 00:9C40

Alternative control flow and zero player health take precedence over the normal completion sample.

```asm
; Source    M   X   Instruction       Interpretation
00:9C40   8   8   LDA $1F24
00:9C43   8   8   BNE $00:9C48      ; A nonzero $1F24 skips the first helper.
00:9C45   8   8   JSR $E49E
00:9C48   8   8   LDA $1F37
00:9C4B   8   8   BNE $00:9C9A      ; An active $1F37 selects a separate route before the regular calls.
00:9C4D   8   8   JSL $04BE35       ; Run the long helper before the stage update calls.
00:9C51   8   8   JSR $D957         ; The victory waiting path also calls this service.
00:9C54   8   8   JSR $DE3A
00:9C57   8   8   JSR $A2FA
00:9C5A   8   8   JSR $DD59         ; This is the last call before the health and completion checks.
00:9C5D   8   8   STZ $1F71
00:9C60   8   8   LDA $09FF
00:9C63   8   8   BNE $00:9C7B      ; Only nonzero player health reaches the $1F36 test. The raw byte is tested, including its high bit.
00:9C65   8   8   LDA #$06
00:9C67   8   8   STA $D2           ; Zero health selects stage offset 6 instead.
00:9C69   8   8   LDA #$F0
00:9C6B   8   8   STA $D6           ; Seed its separate byte timer with $F0.
00:9C6D   8   8   REP #$20
00:9C6F  16   8   STZ $0A0E         ; Clear three consecutive player control words before returning.
00:9C72  16   8   STZ $0A10
00:9C75  16   8   STZ $0A12
00:9C78  16   8   SEP #$20
00:9C7A   8   8   RTS
```

### 00:9C7B

A nonzero transition status selects one of two stage-controller routes.

```asm
; Source    M   X   Instruction       Interpretation
00:9C7B   8   8   LDA $1F36         ; After the player and $00:DD59. In the two $0D histories $1F36 is already positive and $09DA already holds action $1A.
00:9C7E   8   8   BEQ $00:9C99      ; Zero returns without changing the selector.
00:9C80   8   8   BPL $00:9C8A      ; A positive byte selects the waiting path.
00:9C82   8   8   LDA #$0E
00:9C84   8   8   STA $D2           ; Negative status goes directly to selector $0E.
00:9C86   8   8   STZ $1F24         ; Clear $1F24. The status itself is still negative here.
00:9C89   8   8   RTS
```

### 00:9C8A

A positive request sets a separate 480-count deadline.

```asm
; Source    M   X   Instruction       Interpretation
00:9C8A   8   8   LDA #$08
00:9C8C   8   8   STA $D2           ; Install stage-control selector 8.
00:9C8E   8   8   STZ $1F24         ; Clear $1F24. In the $0D case $1F36 remains one until the next window pass.
00:9C91   8   8   LDA #$E0
00:9C93   8   8   STA $D6           ; Write low byte $E0.
00:9C95   8   8   LDA #$01
00:9C97   8   8   STA $D7           ; Write high byte 1 to form $01E0, distinct from the player timer at +$8B.
00:9C99   8   8   RTS
```

### 00:9D5F

Stage selector 8 has a deadline independent of the player animation.

```asm
; Source    M   X   Instruction       Interpretation
00:9D5F   8   8   REP #$20
00:9D61  16   8   DEC $D6           ; Decrement the stage word before any update service.
00:9D63  16   8   SEP #$20
00:9D65   8   8   BEQ $00:9D72      ; Expiry skips both calls and advances unconditionally.
00:9D67   8   8   JSR $D957         ; Run the first stage service only with time remaining.
00:9D6A   8   8   JSR $DD59         ; Run the second before sampling the transition status.
00:9D6D   8   8   LDA $1F36         ; Sample after both services. The window clears the previous signal first, so the player can publish $FF later in the same pass.
00:9D70   8   8   BPL $00:9D78      ; While status is nonnegative and time remains, keep the current stage selector.
00:9D72   8   8   LDA #$0A
00:9D74   8   8   STA $D2           ; Either a negative status or timeout sets selector $0A.
00:9D76   8   8   STZ $D3           ; Reset the nested stage selector for its next dispatch.
00:9D78   8   8   RTS
```

### 00:9D79

The completion handoff dispatches on the newly reset byte.

```asm
; Source    M   X   Instruction       Interpretation
00:9D79   8   8   LDX $D3           ; Selector $0A reads the nested selector that $00:9D76 reset.
00:9D7B   8   8   JMP ($9D7E,X)     ; The first word points at $00:9DA2. Later selection and stage routing are outside this handoff.
```

### 00:D983

The update service gates the player call explicitly.

```asm
; Source    M   X   Instruction       Interpretation
00:D983   8   8   STZ $0CF4
00:D986   8   8   LDX $1F24         ; Load $1F24 after the earlier service work.
00:D989   8   8   BNE $00:D98F      ; A nonzero value skips this player call.
00:D98B   8   8   JSL $048000       ; Run the long player handler before the stage completion checks.
```

### 00:DD59

The last common wrapper returns before either transition sample.

```asm
; Source    M   X   Instruction       Interpretation
00:DD59   8   8   JSL $038DA0       ; Transfer to the bank $03 service and return to the bank-zero caller.
00:DD5D   8   8   RTS
```

### 04:8000

Establish player direct page and synthesize the contact mask used on entry.

```asm
; Source    M   X   Instruction       Interpretation
04:8000   8   8   PHP
04:8001   8   8   PHD
04:8002   8   8   SEP #$30          ; Force A8 X8 before collecting the flags, independent of the caller widths.
04:8004   8   8   PEA $09D8
04:8007   8   8   PLD               ; Set D to $09D8.
04:8008   8   8   JSL $04CAFB       ; Call the player helper before reading contacts.
04:800C   8   8   STA $65
04:800E   8   8   LDA $2B
04:8010   8   8   ORA $2C           ; Combine the two contact bytes.
04:8012   8   8   STA $5E           ; Save the result for the initialization branch at $04:9D3E.
```

### 04:8049

The active player phase dispatch precedes the positive transition check.

```asm
; Source    M   X   Instruction       Interpretation
04:8049   8   8   SEP #$20          ; Use byte A for the preparation services.
04:804B   8   8   JSR $AFBF
04:804E   8   8   JSR $B753
04:8051   8   8   JSR $B7C5
04:8054   8   8   LDX $01           ; Read the primary player phase.
04:8056   8   8   JSR ($80BF,X)     ; Offset 2 reaches $04:81D0 via a program-bank word. The initial request returns to the outer player caller.
```

### 04:81D0

The active player handler checks the full exit byte before ordinary actions.

```asm
; Source    M   X   Instruction       Interpretation
04:81D0   8   8   LDA $1F36
04:81D3   8   8   BEQ $04:81E4      ; Zero continues with the regular player services.
04:81D5   8   8   BMI $04:81E4      ; Negative values also bypass this request. Only $01 through $7F qualify.
04:81D7   8   8   LDA $02
04:81D9   8   8   CMP #$1A
04:81DB   8   8   BEQ $04:81E4      ; An existing action $1A keeps its substate. Reinitializing on every call would prevent progress.
04:81DD   8   8   LDA $27
04:81DF   8   8   BEQ $04:81E4      ; Test the entire health byte without masking the high bit.
04:81E1   8   8   JMP $A86C         ; Tail jump out of the regular action path.
```

### 04:A86C

Set up the victory request in byte mode.

```asm
; Source    M   X   Instruction       Interpretation
04:A86C   8   8   SEP #$30          ; Both register widths are eight bits. The $0D fixed slot ran before this player dispatch. Request only, no initialization until the next visit.
04:A86E   8   8   LDA #$1A
04:A870   8   8   JMP $B900         ; Tail jump to the shared store with A = $1A.
```

### 04:B900

Replace the action and clear its entry selector.

```asm
; Source    M   X   Instruction       Interpretation
04:B900   8   8   STA $02           ; Write the action requested by the caller.
04:B902   8   8   STZ $03           ; Reset the substate, leaving the outer phase intact.
04:B904   8   8   RTS               ; Return without calling the newly selected action.
```

### 04:823C

The ordinary path reads the final action only after earlier request handling.

```asm
; Source    M   X   Instruction       Interpretation
04:823C   8   8   JSR $A9E0         ; One more helper precedes the final action read.
04:823F   8   8   LDX $02           ; The action is already a byte offset.
04:8241   8   8   JSR ($824B,X)     ; Call a little-endian word in program bank $04. An action handler can reach its substate by tail jump and return here.
04:8244   8   8   LDA #$29
04:8246   8   8   TRB $AC           ; Clear mask $29 in +$AC after the action.
04:8248   8   8   JMP $A600         ; Tail call the common player cleanup.
```

### 04:9CFD

Dispatch the eight victory substates.

```asm
; Source    M   X   Instruction       Interpretation
04:9CFD   8   8   LDX $03           ; Read +$03 as an even byte offset. The observed entries span $00 to $0E.
04:9CFF   8   8   JMP ($9D02,X)     ; Jump through the word table at $04:9D02 without a local range check.
```

### 04:9D12

Substate 0 sets the vertical camera values and tests the combined floor flags.

```asm
; Source    M   X   Instruction       Interpretation
04:9D12   8   8   REP #$20
04:9D14  16   8   LDA $1E60         ; Read camera integer Y in word mode.
04:9D17  16   8   STA $1E78         ; Set $1E78 to the current integer camera Y. The next store also writes $1E7E.
04:9D1A  16   8   STA $1E7E
04:9D1D  16   8   LDA #$FFE0
04:9D20  16   8   STA $1E80         ; The first and third values in the adjacent four-word block become -32.
04:9D23  16   8   STA $1E84
04:9D26  16   8   LDA #$0120
04:9D29  16   8   STA $1E82         ; The second and fourth become +288.
04:9D2C  16   8   STA $1E86
04:9D2F  16   8   SEP #$20
04:9D31   8   8   INC $30           ; Increment +$30 on each initialization, including a restart after landing.
04:9D33   8   8   JSR $B6D6         ; Refresh the palette. The common exit at $04:B71A resets both widths to byte mode.
04:9D36   8   8   LDA #$03
04:9D38   8   8   JSL $01802B       ; Issue a CPU command before the floor check.
04:9D3C   8   8   STZ $5B           ; Clear +$5B.
04:9D3E   8   8   LDA $5E
04:9D40   8   8   BIT #$04
04:9D42   8   8   BNE $04:9D54      ; Unlike the landing poll, this branch uses the combined flags at +$5E. Bit 2 enters grounded setup.
04:9D44   8   8   LDA #$02
04:9D46   8   8   STA $03           ; No floor selects substate 2.
04:9D48   8   8   REP #$20
04:9D4A  16   8   JSR $AF67         ; Call the motion-record helper in A16 X8 mode.
```

### 04:9D4D

Finish airborne initialization with the falling pose.

```asm
; Source    M   X   Instruction       Interpretation
04:9D4D   8   8   SEP #$20          ; The motion helper has already narrowed A. Reassert byte mode locally.
04:9D4F   8   8   LDA #$57
04:9D51   8   8   JMP $B8F4         ; Tail jump to select animation $57. Movement is deferred to substate 2.
```

### 04:9D54

Prepare facing and a horizontal velocity without integrating it.

```asm
; Source    M   X   Instruction       Interpretation
04:9D54   8   8   LDA #$04
04:9D56   8   8   STA $03           ; Set substate 4 for the next dispatch.
04:9D58   8   8   REP #$20
04:9D5A  16   8   LDA $1FAE
04:9D5D  16   8   AND #$00FF        ; Keep only the stage byte.
04:9D60  16   8   BEQ $04:9D73      ; Stage zero skips the relative X test and the facing write. The velocity sign then uses the previous direction.
04:9D62  16   8   LDX #$00          ; X stays eight bits. The default candidate is zero.
04:9D64  16   8   LDA $05
04:9D66  16   8   SEC
04:9D67  16   8   SBC $1E5D         ; Subtract camera X from player integer X.
04:9D6A  16   8   CMP #$0080
04:9D6D  16   8   BPL $04:9D71      ; At screen X of at least 128 in the visible range keep the zero candidate.
04:9D6F  16   8   LDX #$40
04:9D71  16   8   STX $69           ; Store bit 6 for the left half and zero for the right half.
04:9D73  16   8   LDA #$0178
04:9D76  16   8   BIT $68           ; Word BIT at +$68 reads bit 6 of +$69 into V.
04:9D78  16   8   BVS $04:9D7D      ; Set bit 6 keeps +$0178, otherwise load -$0178.
04:9D7A  16   8   LDA #$FE88
04:9D7D  16   8   STA $1A           ; Store the signed velocity magnitude 376 subpixels per update. No position write accompanies it.
04:9D7F  16   8   LDA #$CE45
04:9D82  16   8   STA $31           ; Set +$31 to $CE45 before the following helper, which can replace this value.
04:9D84  16   8   SEP #$20
04:9D86   8   8   JSR $A63C         ; Call the player setup service and return. No walk integration occurs on this path.
04:9D89   8   8   RTS
```

### 04:9D8A

Substate 2 tests the existing floor bit before any motion.

```asm
; Source    M   X   Instruction       Interpretation
04:9D8A   8   8   LDA $2B
04:9D8C   8   8   BIT #$04
04:9D8E   8   8   BEQ $04:9D95      ; With bit 2 clear, take the movement path.
04:9D90   8   8   STZ $03           ; On contact reset +$03 so initialization runs on the next dispatch.
04:9D92   8   8   STZ $2F           ; Clear +$2F and return without selecting the delay on this call.
04:9D94   8   8   RTS
```

### 04:9D95

The unsupported path uses the common player movement service.

```asm
; Source    M   X   Instruction       Interpretation
04:9D95   8   8   JMP $B86C         ; Tail jump while the existing floor flag remains clear.
```

### 04:9D98

Substate 4 unconditionally bypasses the center test.

```asm
; Source    M   X   Instruction       Interpretation
04:9D98   8   8   BRA $04:9DB3      ; An unconditional relative jump of $19 bytes selects $04:9DB3. The center comparison at $04:9D9A and position update at $04:9DEA are not executed via this edge.
```

### 04:9DB3

Advance to substate 6 and choose the timer by testing three stage conditions after a global gate.

```asm
; Source    M   X   Instruction       Interpretation
04:9DB3   8   8   LDA #$06
04:9DB5   8   8   STA $03           ; Store 6 before choosing either timer.
04:9DB7   8   8   LDA $001F39
04:9DBB   8   8   BEQ $04:9DD4      ; A zero long-address gate forces the short delay.
04:9DBD   8   8   LDA $1FAF
04:9DC0   8   8   CMP #$05
04:9DC2   8   8   BEQ $04:9DD4      ; The exact byte value 5 also forces the short delay.
04:9DC4   8   8   LDA $1FAE
04:9DC7   8   8   CMP #$0C
04:9DC9   8   8   BEQ $04:9DD4      ; Stage $0C takes the short delay before the wider unsigned comparison.
04:9DCB   8   8   CMP #$09
04:9DCD   8   8   BCS $04:9DDC      ; Other IDs at least 9 use the long delay independently of $1FD5.
04:9DCF   8   8   LDA $1FD5
04:9DD2   8   8   BEQ $04:9DDC      ; For IDs below 9, only a zero $1FD5 admits the long delay.
```

### 04:9DD4

Select 32 decrements.

```asm
; Source    M   X   Instruction       Interpretation
04:9DD4   8   8   LDA #$20
04:9DD6   8   8   STA $8B           ; Load low byte $20.
04:9DD8   8   8   STZ $8C           ; Clear the old high byte.
04:9DDA   8   8   BRA $04:9DE4      ; Join the common animation setup.
```

### 04:9DDC

Select 248 decrements.

```asm
; Source    M   X   Instruction       Interpretation
04:9DDC   8   8   LDA #$F8
04:9DDE   8   8   STA $8B           ; Low byte $F8 is an unsigned count.
04:9DE0   8   8   LDA #$00
04:9DE2   8   8   STA $8C           ; Write a zero high byte explicitly. The complete word is $00F8.
```

### 04:9DE4

Finish the timer setup before the stage-dependent command.

```asm
; Source    M   X   Instruction       Interpretation
04:9DE4   8   8   LDA #$50
04:9DE6   8   8   JSR $B8F4         ; Both delay cases start animation $50 here. The counter remains at its seed.
04:9DE9   8   8   RTS
```

### 04:9DF0

Substate 6 advances the selector and tests the command gate independently.

```asm
; Source    M   X   Instruction       Interpretation
04:9DF0   8   8   LDA #$08
04:9DF2   8   8   STA $03           ; Set substate 8 before any gate. There is no counter decrement in this substate.
04:9DF4   8   8   LDA $001F39
04:9DF8   8   8   BEQ $04:9E17      ; Zero gate skips the request.
04:9DFA   8   8   LDA $1FAF
04:9DFD   8   8   CMP #$05
04:9DFF   8   8   BEQ $04:9E17      ; A value of 5 skips the request.
04:9E01   8   8   LDA $1FAE
04:9E04   8   8   CMP #$0C
04:9E06   8   8   BEQ $04:9E17      ; Stage $0C skips it too.
04:9E08   8   8   CMP #$09
04:9E0A   8   8   BCS $04:9E11      ; Other stages at least 9 admit it.
04:9E0C   8   8   LDA $1FD5
04:9E0F   8   8   BNE $04:9E17      ; On lower stages a nonzero suppression byte skips the call.
04:9E11   8   8   LDA #$24
04:9E13   8   8   JSL $0084BC       ; Issue the optional CPU command. Its processing is outside this controller.
04:9E17   8   8   RTS
```

### 04:9E18

Substate 8 decrements the complete word, then resamples the optional gate at zero.

```asm
; Source    M   X   Instruction       Interpretation
04:9E18   8   8   REP #$20
04:9E1A  16   8   DEC $8B           ; A16 decrements both bytes starting at +$8B.
04:9E1C  16   8   SEP #$20
04:9E1E   8   8   BNE $04:9E49      ; SEP changes width without altering Z. Nonzero returns immediately.
04:9E20   8   8   LDA $001F39
04:9E24   8   8   BEQ $04:9E4E      ; A zero gate skips the optional phase.
04:9E26   8   8   LDA $1FAF
04:9E29   8   8   CMP #$05
04:9E2B   8   8   BEQ $04:9E4E      ; The value 5 skips the optional phase.
04:9E2D   8   8   LDA $1FAE
04:9E30   8   8   CMP #$0C
04:9E32   8   8   BEQ $04:9E4E      ; Stage $0C goes directly to the shared departure setup.
04:9E34   8   8   LDA $1FAE
04:9E37   8   8   CMP #$09
04:9E39   8   8   BCS $04:9E40      ; Other stages at least 9 enter the optional phase.
04:9E3B   8   8   LDA $1FD5
04:9E3E   8   8   BNE $04:9E4E      ; For lower stages a nonzero $1FD5 bypasses it.
04:9E40   8   8   LDA #$0A
04:9E42   8   8   STA $03           ; Commit substate $0A.
04:9E44   8   8   LDA #$84
04:9E46   8   8   JSR $B8F4         ; Start animation $84 before returning. A subsequent dispatch checks its marker.
04:9E49   8   8   RTS
```

### 04:9E4A

Substate $0A checks the terminal marker first. The timer bypass enters at $04:9E4E.

```asm
; Source    M   X   Instruction       Interpretation
04:9E4A   8   8   LDA $0F
04:9E4C   8   8   BPL $04:9E59      ; A clear bit 7 allows the bit 0 test. A set bit 7 takes priority.
04:9E4E   8   8   LDA #$0C
04:9E50   8   8   STA $03           ; Select substate $0C, shared with the optional-phase bypass.
04:9E52   8   8   STA $64           ; Write the same value to the separate progress byte.
04:9E54   8   8   LDA #$7F
04:9E56   8   8   JMP $B8F4         ; Select animation $7F by tail jump.
```

### 04:9E59

Process the optional side effect only on nonterminal updates.

```asm
; Source    M   X   Instruction       Interpretation
04:9E59   8   8   LSR A
04:9E5A   8   8   BCC $04:9E65      ; Bit 0 of the original flag byte must be set to issue either request.
04:9E5C   8   8   LDA #$1D
04:9E5E   8   8   JSL $01802B       ; Call the CPU command entry.
04:9E62   8   8   JSR $B127         ; Issue the auxiliary helper request.
04:9E65   8   8   JMP $B8FB         ; Advance the animation in both cases.
```

### 04:9E68

Substate $0C switches to the rising state on a negative animation flag.

```asm
; Source    M   X   Instruction       Interpretation
04:9E68   8   8   LDA $0F
04:9E6A   8   8   BPL $04:9E88      ; When bit 7 is clear only advance the animation.
04:9E6C   8   8   LDA #$0E
04:9E6E   8   8   STA $03           ; Set the next selector to $0E.
04:9E70   8   8   INC $64           ; Increment the progress byte just written as $0C during departure setup.
04:9E72   8   8   LDA #$11
04:9E74   8   8   JSL $01802B       ; Send the CPU-side transition request.
04:9E78   8   8   REP #$20
04:9E7A  16   8   STZ $1A           ; Clear both bytes of the earlier horizontal velocity.
04:9E7C  16   8   LDA #$0AA6
04:9E7F  16   8   STA $1C           ; Store native upward velocity $0AA6, or 2726 subpixels per update. No position change here.
04:9E81  16   8   SEP #$20
04:9E83   8   8   LDA #$7D
04:9E85   8   8   JSR $B8F4         ; Start animation $7D.
04:9E88   8   8   JSR $B8FB         ; Step the animation once, including the update that installs the new selector.
04:9E8B   8   8   RTS
```

### 04:9E8C

Substate $0E moves before sampling the extended viewport.

```asm
; Source    M   X   Instruction       Interpretation
04:9E8C   8   8   JSR $B871         ; Integrate the stored velocity first.
04:9E8F   8   8   JSL $02D58A       ; Check both integer coordinates.
04:9E93   8   8   BCC $04:9E8B      ; An in-bounds result returns via the preceding RTS.
04:9E95   8   8   LDA #$FF
04:9E97   8   8   STA $1F36         ; Write $FF on exit. With stage $0D and camera Y=1536 the first upper exit is integer Y=1471 or lower. A later position adjustment cannot retract this write.
04:9E9A   8   8   JMP $A855         ; Tail jump to the post-departure action request.
```

### 04:A855

Install an inert player action after viewport exit.

```asm
; Source    M   X   Instruction       Interpretation
04:A855   8   8   SEP #$30          ; Use byte registers.
04:A857   8   8   LDA #$18
04:A859   8   8   JSR $B900         ; Action $18 and substate zero replace the departure action.
04:A85C   8   8   RTS
```

### 04:9364

Player action $18 returns immediately.

```asm
; Source    M   X   Instruction       Interpretation
04:9364   8   8   RTS               ; This handler performs no movement. Common post-action work still runs in the caller.
```

### 04:AF67

Read the airborne velocity row with the exact widths used by victory initialization.

```asm
; Source    M   X   Instruction       Interpretation
04:AF67  16   8   LDA $02           ; A16 reads $021A from action and substate together.
04:AF69  16   8   STA $0000
04:AF6C  16   8   ASL A
04:AF6D  16   8   CLC
04:AF6E  16   8   ADC $0000         ; Compute three times that word.
04:AF71  16   8   TAX               ; X8 retains only $4E. Thus the existing phase byte does not enter the row offset.
04:AF72  16   8   REP #$20
04:AF74  16   8   LDA $B272,X       ; At DBR $06 the row begins at $06:B2C0. Its horizontal word is zero.
04:AF77  16   8   BIT $68
04:AF79  16   8   BVS $04:AF7F      ; Bit 6 of +$69 selects the optional sign reversal, immaterial for this zero magnitude.
04:AF7B  16   8   EOR #$FFFF
04:AF7E  16   8   INC A
04:AF7F  16   8   STA $1A           ; Store the initial horizontal speed.
04:AF81  16   8   LDA $B274,X
04:AF84  16   8   STA $1C           ; The following vertical word is also zero.
04:AF86  16   8   SEP #$20
04:AF88   8   8   LDA $B276,X
04:AF8B   8   8   STA $1E           ; The fifth byte supplies $40 as the acceleration magnitude. A8 is retained at return.
04:AF8D   8   8   RTS
```

### 04:A63C

The grounded helper replaces the provisional descriptor when player +$B6 is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
04:A63C   8   8   SEP #$30
04:A63E   8   8   LDA $B6
04:A640   8   8   BEQ $04:A65C      ; Zero takes the other setup branch.
04:A642   8   8   LDA $B26A
04:A645   8   8   STA $31           ; Install the low descriptor byte from $B26A.
04:A647   8   8   LDA $B26B
04:A64A   8   8   STA $32           ; The high byte comes from $B26B. Under DBR $06 the result is $D6A8.
04:A64C   8   8   LDA #$4A
04:A64E   8   8   STA $16           ; Select group $4A.
04:A650   8   8   LDA #$FF
04:A652   8   8   STA $0AE9         ; Set the same $FF byte in three records separated by $20.
04:A655   8   8   STA $0B09
04:A658   8   8   STA $0B29
04:A65B   8   8   RTS
```

### 04:A65C

The other grounded setup branch reloads the base descriptor and tests the equipment byte.

```asm
; Source    M   X   Instruction       Interpretation
04:A65C   8   8   LDA $B268
04:A65F   8   8   STA $31           ; Read the base pointer low byte from $B268.
04:A661   8   8   LDA $B269
04:A664   8   8   STA $32           ; Complete $CE45 under DBR $06.
04:A666   8   8   SEP #$20
04:A668   8   8   LDX #$00
04:A66A   8   8   LDA $1FD1
04:A66D   8   8   BIT #$01
04:A66F   8   8   BEQ $04:A673      ; Bit 0 clear keeps X at zero, otherwise select $18.
04:A671   8   8   LDX #$18
04:A673   8   8   STX $16           ; Write the selected group.
04:A675   8   8   LDA #$5D
04:A677   8   8   STA $0AF8         ; Mark three records with $5D.
04:A67A   8   8   STA $0B18
04:A67D   8   8   STA $0B38
04:A680   8   8   STZ $0AE9         ; Clear the three bytes set to $FF by the alternate path.
04:A683   8   8   STZ $0B09
04:A686   8   8   STZ $0B29
04:A689   8   8   RTS
```

### 04:B86C

Bridge airborne movement to the common long-call service.

```asm
; Source    M   X   Instruction       Interpretation
04:B86C   8   8   JSL $02D6F8       ; Pass the player direct page to the acceleration and displacement service.
04:B870   8   8   RTS
```

### 04:B871

Bridge the rise to the unaccelerated position integrator.

```asm
; Source    M   X   Instruction       Interpretation
04:B871   8   8   JSL $02D78E       ; Pass the current velocity words without first applying acceleration.
04:B875   8   8   RTS
```

### 04:B8F4

Install an animation selector.

```asm
; Source    M   X   Instruction       Interpretation
04:B8F4   8   8   STA $AD           ; Cache the selector in the player slot.
04:B8F6   8   8   JSL $04B967       ; Use the long animation setup call even though its entry is also in bank $04.
04:B8FA   8   8   RTS
```

### 04:B8FB

Advance an active animation.

```asm
; Source    M   X   Instruction       Interpretation
04:B8FB   8   8   JSL $04B94A       ; Call the animation clock. The marker checks precede this call in the victory controller.
04:B8FF   8   8   RTS
```

### 02:D58A

Check the new integer position against the extended viewport.

```asm
; Source    M   X   Instruction       Interpretation
02:D58A   8   8   REP #$20
02:D58C  16   8   SEC
02:D58D  16   8   LDA $05
02:D58F  16   8   SBC $1E5D         ; Subtract camera X.
02:D592  16   8   CLC
02:D593  16   8   ADC #$0040
02:D596  16   8   CMP #$0180        ; Adding 64 before the unsigned comparison admits screen X from -64 through 319.
02:D599  16   8   BCS $02:D5A8      ; On horizontal failure return with carry set.
02:D59B  16   8   SEC
02:D59C  16   8   LDA $08
02:D59E  16   8   SBC $1E60         ; Subtract camera Y for the second check.
02:D5A1  16   8   CLC
02:D5A2  16   8   ADC #$0040
02:D5A5  16   8   CMP #$0160        ; The vertical interval is -64 through 287 inclusive.
02:D5A8  16   8   SEP #$20          ; Return byte A while preserving the carry from the relevant axis.
02:D5AA   8   8   RTL
```

### 04:B127

The optional marker requests a transfer before trying to allocate an auxiliary actor.

```asm
; Source    M   X   Instruction       Interpretation
04:B127   8   8   LDY #$16
04:B129   8   8   JSL $00872F       ; Request a resource transfer using the byte offset in Y.
04:B12D   8   8   JSL $02D859       ; Try to reserve an actor. X is a word on return.
```

### 04:B131

Initialize only a successful reservation with two selectors and integer position.

```asm
; Source    M   X   Instruction       Interpretation
04:B131   8  16   BNE $04:B15F      ; Nonzero means no slot. Skip both the record and WRAM writes.
04:B133   8  16   INC $0000,X       ; Activate the free slot.
04:B136   8  16   LDA #$10
04:B138   8  16   STA $000A,X       ; Write type $10.
04:B13B   8  16   LDA #$22
04:B13D   8  16   STA $000B,X       ; Write subtype $22.
04:B140   8  16   LDA $11
04:B142   8  16   AND #$70
04:B144   8  16   STA $0011,X       ; Copy only bits 4 through 6 of the live player attribute byte.
04:B147   8  16   LDA #$30
04:B149   8  16   STA $7F839B       ; Write $30 to bank $7F on success.
04:B14D   8  16   LDA #$10
04:B14F   8  16   STA $7F829B       ; Write $10 to the second bank $7F address.
04:B153   8  16   REP #$21
04:B155  16  16   LDA $05
04:B157  16  16   STA $0005,X       ; Copy integer X only.
04:B15A  16  16   LDA $08
04:B15C  16  16   STA $0008,X       ; Copy integer Y only.
04:B15F  16  16   SEP #$30          ; Both success and failure restore A8 X8.
04:B161   8   8   RTS
```

### 02:D859

Reserve an auxiliary actor by checking both leading bytes.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8   8   REP #$30          ; Widen accumulator and indices together.
02:D85B  16  16   LDX #$1818        ; First candidate is $1818.
02:D85E  16  16   LDA $0000,X
02:D861  16  16   BEQ $02:D8C1      ; Only a zero word selects this candidate.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Advance by 32 bytes.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18
02:D86C  16  16   BCC $02:D85E      ; Scan 40 entries below $1D18, last base $1CF8.
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Exhaustion returns nonzero A8 with X16.
02:D872   8  16   RTL
```

### 02:D8C1

Report a successful reservation.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; SEP sets both M and Z. X remains a word holding the free slot address.
02:D8C3   8  16   RTL
```

## Sources

- `XSharp.Tests/BossVictoryTests.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp/Engine/Players/PlayerProfile.cs`
- `XSharp/Engine/StageProgress.cs`
- `XSharpShared/Engine/MegaManX3PhysicsProfile.cs`
- `XSharpShared/Engine/PlayerPhysicsProfile.cs`
- `docs/parity/native-code/x3/x3-boss-damage.md`
- `docs/parity/native-code/x3/x3-checkpoint-loader.md`
- `docs/parity/native-code/x3/x3-doppler-route.md`
- `docs/parity/native-code/x3/x3-fortress-boss.md`
- `docs/parity/native-code/x3/x3-frost-shield.md`
- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-toxic-seahorse.md`
- `docs/parity/native-code/x3/x3-vertical-dash.md`
- `docs/parity/native-code/x3/x3-shared-03b6c8.md`
- `docs/parity/native-code/x3/x3-shared-03b89f.md`
- `docs/parity/native-code/x3/x3-shared-0095dc.md`
- `docs/parity/native-code/x3/x3-shared-04b4bc.md`
- `docs/parity/native-code/x3/x3-shared-04a09e.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `docs/parity/native-code/x3/x3-shared-00abde.md`
- `tools/parity/test_x3_final_intervention.py`
- `tools/parity/test_x3_player_requests.py`
- `tools/parity/test_x2_scripted_actions.py`
- `tools/parity/test_x1_sigma_handoff.py`
- `XSharp/Engine/Entities/PlayerX3Victory.cs`
- `XSharp.Tests/X3VictoryTimingTests.cs`
- `XSharp.Tests/X3BossVictoryTests.cs`

## Open questions

- All instructions here are at X3 USA ROM bus addresses. The ordinary data bank $06 is assumed for the motion and setup rows. Direct page is $09D8 in the player handler and the current slot during actor processing. The stage dispatch uses the low-page convention. Local normalization and saved-status wrappers support the byte entry widths. The original Blizzard Buffalo reading is static. The new stage $0D controls run the CPU in Probe with supplied stage services and clocks. No live video or managed execution is inferred from those controls.
- The common worker observes $0058 at exactly 5 and later with bit 7 set. Its external producer, the timing of auxiliary updates and the durations until each animation marker are not resolved. The three 60-count phases and two exit counters measure handler visits. They alone do not predict elapsed frames.
- The no-walk finding applies to the table entry at $04:9D06. Its destination branches over the center-distance test directly to timer selection. This establishes the sequence through that entry without claiming that unrelated callers can never move the player. The facing and velocity writes still matter.
- In XSharp, BaseEngine.IsX3VictoryRoom selects the X3-specific handler for stages 1 through 8 with UsesX3Defeat and the X3 player profile. PlayerX3Victory has a 480-count deadline and separate request, pose and departure phases. Stage $0D falls outside that predicate. The host fallback in BeginBossVictory uses 390 updates. Neither that fallback nor a room test establishes which host path, if any, consumes the fixed slot signal for $0D. Verify the order of the fixed slot relative to the player before reusing the ordinary room clock. A custom manager can choose its own path.
- The example boss and ordinary health gates do not prove identical entry conditions for every boss. The alternate $1F37 handler, zero-health recovery, rematch continuation beyond selection, command consumers, final level routing and offscreen presentation remain outside this note.
- Regression. test_x3_last_window.py starts with isolated owner coordinates and a free or saturated actor pool. D=$0CC8, DBR=$06 and byte A/X at the window. Mode $12 has selector $18 or $2C and +$0C points to $0D18. Start at t=0 when $03:B867 first runs. With body (2702,1651) or (2683,1679) the horizontal phase ends at t=36 or 33. The vertical phase ends at t=71 or 69 with all four bounds 0,255,0,255 and byte +$3C=240. Failure to allocate the linked $64/$01 child leaves both deadlines unchanged in this fixed-slot control.
- The first $03:B965 is one visit later. Each visit sets bit 7 of $1F5F, decrements the byte and tail-calls $04:B4BC. On zero, $03:B970 stores 1 in $1F36 and $03:B975 stores 5 in $1FAF. The next $03:B867 clears the signal and the next decrement wraps to 255. The positive visit S runs $04:A86C, $00:DD59 and $00:9C7B in that order. Subsequent stage calls enter $00:9D5F with D=0. At S+1, +2 and +3 player +$03 becomes 4, 6 and 8. Delay 32 survives +3. Progress 5 suppresses the optional phase despite $1F39=1. Departure starts at +35 and the marker launches at +43.
- Optional --complete resumes the placement 19 histories of test_x3_final_intervention.py at actor passes 2783 and 2618. The common approach starts at (2032,1695) with supplied camera bounds. Hold $1FB2 bit 0, change only bit 6 at the second timer boundary and supply mapped bit 7 only to the text worker. Save a fresh pre-pass context before entering the window. Supply normal stage state with $00:9A40, $1F39=1 and the test health limit. Run the full $00:9C28 and $00:9D5F calls from there, draining the modeled queues. These are CPU visits with no duration assigned in video frames.
- The earlier action $34 has already switched to $18 at Y=1471 by t=63 or 28. Its separate exit path at $04:A0F8 can consume bit 5 of $1F5F without publishing $FF. S is t=311 or 309. The first motion after the later launch takes Y from 1471 to 1460, sets $1F36=$FF and reaches selector $0A at t=355 or 353. A supplied last-count visit with the player still standing at Y=1695 instead takes 21 integrations, exits at S+64 with Y=1471 and leaves 416 counts. A one-subpixel boundary test isolates the integer comparison from the subsequent $04:B58A adjustment.
- Keep the three progress fields separate. test_x1_sigma_handoff.py follows the X1 $1F7B=4 transition. test_x2_scripted_actions.py tests X2 $1FAE=5 and stage 5 checkpoint 7. Here $1FAE is still $0D and $1FAF becomes 5. The subsequent X3 redirect to stage zero is a separate checkpoint edge. This test stops at selector $0A.
