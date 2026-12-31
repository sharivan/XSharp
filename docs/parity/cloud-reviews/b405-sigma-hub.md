# B405 · X2 Sigma dialogue and explosions in the rematch hub

**Start the burst clock on the next event visit after requesting dialogue.**
The first actual burst uses the next even logic tick. Keep that same clock
through the end of the text, the closing window and the player's departure.
The three measured input schedules all produce **46 bursts before the text
task starts** and **33 from positive completion through the last scene scan**.
The number during the task depends on how quickly the player advances it.

This extends the [gate tests](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/tools/parity/test_x2_rematch_clear.py) and
[earlier all-clear review](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/docs/parity/cloud-reviews/x2-rematch-clear.md).
Those already test the eight-bit mask, floor gate, failed request and a
supplied clear of the busy flag. Here the native message task releases the
window through its own termination and the small actor's closing sequence.

## Entry and time base

Use X2 USA `637079014421563283cded6aeaa0604597b2e33c`. The
[existing stage route](../../../tools/parity/test_x2_crab_rematch.py) makes
the two map confirmation decisions, enters stage 12, and reaches transporter
one on its visit 394. Supply the completed mask $1FD9=$FF immediately before
the transfer. The visit numbers below start at **t0**, the first gameplay
pass after the transfer returns with X at (512,768), camera (384,768),
$09CC=139 and checkpoint one. The eight earlier boss fights are outside
this fixture. The gate is the type zero ID $0E event at
`29:FD82` / `14FD82`, row 11, parameter zero. Its stage slot at $1518
contains the center (512,896).

Release all stage buttons. Dispatch the message worker separately after
each stage visit using the register file and stack of slot three. The two
stack tops $013F and $01FF come from entries zero and three of
`06:8067` / `030067`. The CPU follows the real scheduling, suspensions,
stack returns and ordered reads of all 244 bytes selected through
`27:D860` / `13D860`. Only while the worker runs, use these input controls.

* `start` presents $1000 to the text routine.
* `advance` presents $0080 there.
* `page` presents zero except for a single $0080 acknowledgement at each
  of the 4 page polls.

These are separate controls of text speed. They do not test physical
button latching or the pause menu. The stage fixture drains presentation
queues and supplies loader completion. Rendering and interrupt timing
remain unmeasured. No text, glyph, sound or recording is exported.

## Request, message and departure clocks

| Worker input | Request | First burst | Worker starts | Worker ends | Close selected | Busy clear | Positive exit | Last stage scan | Worker visits |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| start | 24 | 26 | 117 | 282 | 283 | 332 | 333 | 398 | 166 |
| advance | 24 | 26 | 117 | 437 | 438 | 487 | 488 | 553 | 321 |
| page | 24 | 26 | 117 | 1051 | 1052 | 1101 | 1102 | 1167 | 935 |

The gate changes +$01 from zero to two at t24, with $09CC=164. It returns
immediately even though that tick is even. On t25 the common block runs
on tick 165. On t26 tick 166 admits the first allocation. Incrementing or
decrementing the clock **before t24**, with the same landing and mask,
puts the first allocation at t25, t26 and t25
for −1, unchanged and +1 respectively. None of these branches allocates
a burst on the request visit.

The message in $1818 reaches its ordinary active state at t28. At t117
the unchanged (88,48) extents allow registration in $0060. The worker
finishes after 165, 320 or 934 suspension intervals, consistent with
[the message timing analysis](../native-dialogue-programs/README.md).
The following small pass selects closing. After 49 further visits the
extents reach (39,0) and $1F3F bit seven clears. The gate has already run
on that visit. On the next one it writes $1F36=1, sets $1FAE=4 and leaves
$1FB4=1. The message record retires later in that same pass. A burst
can reuse $1818 on the following eligible visit.

## Geometry and shared slots

The origin is the event's integer center, independent of player and camera.
At `2A:F007` / `157007` the gate supplies signed X and Y offsets −128 and
masks $00FF, $00FF and $0001. The last mask tests the clock. On an even
tick the final two calls to `08:CB42` / `044B42` contribute one low byte
each. Thus X spans 384–639 and Y spans 768–1023. Every sixteenth tick
there is a preceding random draw. Every 64th tick a separate camera
request also occurs. The game still advances its other random consumers.

| Worker input | Observed X | Observed Y | x<512, y<896 | x≥512, y<896 | x<512, y≥896 | x≥512, y≥896 |
|---|---|---|---:|---:|---:|---:|
| start | 384–639 | 769–1023 | 44 | 54 | 41 | 48 |
| advance | 384–639 | 768–1023 | 72 | 76 | 54 | 62 |
| page | 384–639 | 768–1023 | 147 | 139 | 117 | 168 |

These are observed counts on one inherited random stream, with no
assumption of independent uniform samples. In this next table the four
counts partition births before worker registration, during the worker
including its last scan, after it until positive exit, and from positive
exit through the last scan. Early releases are grouped by age one and
age two. Age zero denotes the creation visit.

| Worker input | Total bursts | Four intervals | Last birth | Camera requests | Early (1,2) | Age 22 releases | Still live |
|---|---:|---|---:|---:|---|---:|---:|
| start | 187 | 46 / 83 / 25 / 33 | 398 | 6 | (0, 5) | 171 | 11 |
| advance | 264 | 46 / 160 / 25 / 33 | 552 | 8 | (2, 6) | 245 | 11 |
| page | 571 | 46 / 467 / 25 / 33 | 1166 | 18 | (0, 11) | 549 | 11 |

A successful request initializes a type one ID $02 with +$16=8 and +$0B=5
in the first available $20-byte record of the 40-slot pool. The small
pass initializes it on that visit. The [existing effect listing](../native-code/x2/x2-pool-f653-02.md)
describes its animation. The burst can set +$0E=$81 for 22 visits before
releasing on the negative marker. If the visibility test writes zero,
the next visit releases it earlier. The vertical acceptance interval is
camera Y minus 16 through camera Y plus 239. The effect at (413,769)
in the `start` run is inside at t84 with camera Y=784, outside on t85
with camera Y=787 and free at t86. The interval is checked on every live
record in all three runs. A visibility latch alone cannot certify a
rendered pixel.

### Selected start-mode births

The seed column is $09D6 at the shared producer's entry. Draws are
the low bytes in call order. The first pair is already different from
the later isolated controls because the stage has advanced the stream.

| t | $09CC | Seed | Draws | Position | Slot | Camera |
|---:|---:|---|---|---|---|---|
| 26 | 166 | $E9C9 | 134, 190 | (518, 958) | $1838 | (384, 784) |
| 28 | 168 | $FF67 | 101, 96 | (485, 864) | $1858 | (384, 784) |
| 30 | 170 | $D628 | 170, 49 | (554, 817) | $1878 | (384, 784) |
| 32 | 172 | $C187 | 203, 153 | (587, 921) | $1898 | (384, 784) |
| 36 | 176 | $91BD | 114, 146, 243 | (530, 1011) | $18D8 | (384, 784) |
| 52 | 192 | $19F5 | 66, 41, 222 | (425, 990) | $1858 | (384, 784) |
| 116 | 0 | $FC00 | 244, 210, 110 | (594, 878) | $1938 | (384, 784) |
| 118 | 2 | $7FC2 | 65, 190 | (449, 958) | $1958 | (384, 784) |
| 282 | 166 | $CA0D | 107, 134 | (491, 902) | $1918 | (384, 784) |
| 284 | 168 | $F8D0 | 186, 122 | (570, 890) | $1938 | (384, 784) |
| 332 | 216 | $AAA6 | 165, 163 | (549, 931) | $1918 | (384, 784) |
| 334 | 218 | $FB9E | 144, 103 | (528, 871) | $1818 | (384, 784) |
| 398 | 26 | $E6DC | 144, 173 | (528, 941) | $18B8 | (384, 784) |

### Adjacent controls at the same gate

Fork the active gate before the rest of the t26 stage update. With only
the message occupying a small slot, vary $09CC across all 256 byte values.
Exactly 128 allocate,
16 have three draws and
4 request a camera effect. Tick 62
draws (201, 134) and produces (585, 902). Tick 63 draws nothing.
Tick 64 draws (201, 134, 190) and produces (518, 958). Moving only the
event center by (+17,−9) moves the tick-62 result to (602, 893).

For both ticks 62 and 64 reserve the last 39 records by putting $0100
in their first words. The complete pool rejects allocation after the
same draws, leaving $09D6 at $BD86 and
$38BE. Opening only $1838 restores the respective
positions with exactly the same final random states.

## Directories and executed instructions

The phase is a byte offset into a little-endian table in program bank
$2A. Address pairs give bus address and headerless ROM offset.

| Gate +$01 | Pointer | Target |
|---:|---|---|
| 0 | `2A:EFC6` / `156FC6` | `2A:EFCC` / `156FCC` |
| 2 | `2A:EFC8` / `156FC8` | `2A:EFE9` / `156FE9` |
| 4 | `2A:EFCA` / `156FCA` | `2A:EFFA` / `156FFA` |

Each instruction is checked against its executed A and index widths.

| Bus / file | A / X,Y bits | Instruction | Effect |
|---|---|---|---|
| `2A:EFC3` / `156FC3` | 8/8 | `JMP ($EFC6,X)` | D=$1518. Index the gate by its byte phase in X. |
| `2A:EFDE` / `156FDE` | 8/8 | `JSL $08DCDD` | Hold the player after admission. |
| `2A:EFE4` / `156FE4` | 8/8 | `JSL $02E7B4` | Request message $30 and return without the burst service. |
| `2A:EFEC` / `156FEC` | 8/8 | `BMI $2A:EFFA` | N set while the window is busy. Jump directly to the effect block. |
| `2A:EFF2` / `156FF2` | 8/8 | `INC $1F36` | Publish positive completion after the busy bit clears. |
| `2A:EFF7` / `156FF7` | 8/8 | `STA $1FAE` | Set variant four. Fall through to the same effect block. |
| `2A:EFFA` / `156FFA` | 8/8 | `LDA $09CC` | Phase four enters here on all subsequent gate visits. |
| `2A:F003` / `157003` | 8/8 | `JSL $08DFA9` | Every 64 counts request the independent camera effect. |
| `2A:F00C` / `15700C` | 16/8 | `STA $0000` | Write −128 to horizontal scratch. Vertical scratch gets the same offset. |
| `2A:F018` / `157018` | 16/8 | `STA $0004` | Store the full low-byte X mask. Y also uses $00FF. |
| `2A:F024` / `157024` | 16/8 | `STA $0008` | Use mask one for the burst clock. |
| `2A:F029` / `157029` | 8/8 | `JML $08E10B` | Transfer to the common effect producer. |
| `08:E113` / `046113` | 8/8 | `BNE $08:E123` | Z clear skips one extra random draw. |
| `08:E126` / `046126` | 8/8 | `BIT $0008` | BIT on $09CC against the supplied mask. Z set admits even ticks. |
| `08:E12D` / `04612D` | 16/8 | `JSL $08CB42` | Read the horizontal draw. |
| `08:E13E` / `04613E` | 16/8 | `ADC $0004` | Add the masked value to gate X minus 128. |
| `08:E144` / `046144` | 16/8 | `JSL $08CB42` | Read the independent vertical draw. |
| `08:E155` / `046155` | 16/8 | `ADC $0006` | Add the masked value to gate Y minus 128. |
| `08:E161` / `046161` | 16/8 | `JSL $08E0BE` | D remains the gate. Request family eight, selector five. |
| `00:DA9C` / `005A9C` | 16/16 | `LDA $0000,X` | Test the two-byte header in ascending order. |
| `08:E0C7` / `0460C7` | 8/16 | `BNE $08:E0EE` | Z clear leaves the attempt without a record. |
| `08:E0C9` / `0460C9` | 8/16 | `INC $0000,X` | X holds the free small slot. Activate its low byte. |
| `08:E0EB` / `0460EB` | 16/16 | `STA $0008,X` | Write integer Y in the allocated record. |
| `01:E693` / `00E693` | 8/8 | `INC $01` | D is the newborn. Initialize in this same stage visit. |
| `00:D86D` / `00586D` | 16/8 | `SBC $1E60` | Subtract the current camera Y from the record's Y. |
| `00:D877` / `005877` | 16/8 | `BCC $00:D87E` | C clear admits Y differences from −16 through 239. |
| `00:D87B` / `00587B` | 8/8 | `STZ $0E` | Clear the display latch on a miss. |
| `01:E6AC` / `00E6AC` | 8/8 | `BEQ $01:E6BA` | Z set skips further ticks when prior visibility was zero. |
| `01:E6B4` / `00E6B4` | 8/8 | `BMI $01:E6BA` | N set on the advanced marker retires the effect. |
| `02:E62C` / `01662C` | 8/8 | `JSL $00EA07` | D=$1818. Register the message task after opening. |
| `00:EA2E` / `006A2E` | 16/8 | `JSR $81A0` | X=$30, A=$E6B3. Install the slot-three task. |
| `00:8114` / `000114` | 8/8 | `DEC $31,X` | Predecrement the task delay before resuming it. |
| `00:E9B1` / `0069B1` | 8/8 | `LDA ($68),Y` | D=0, DB=$27. Read the next program byte. |
| `00:815B` / `00015B` | 8/8 | `STZ $30,X` | Retire the worker when its program ends. |
| `02:E63F` / `01663F` | 8/8 | `STA $02` | After observing $0060 clear, select closing. |
| `02:E66E` / `01666E` | 8/8 | `TRB $1F3F` | Drop bit seven of $1F3F before releasing the message record. |
| `00:993A` / `00193A` | 8/8 | `STA $D2` | Stage phase eight begins on positive completion. |
| `08:B23F` / `04323F` | 8/8 | `STA $1F36` | D=$09D8. The player writes $FF after rising beyond the margin. |

## Engine handoff

At `12d90e3ea`, [X2RematchExit](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp/Engine/Entities/Objects/X2RematchExit.cs)
returns during printing and after reaching Complete. Its body has no
matching burst producer. The [host tests](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp.Tests/X2RematchExitTests.cs)
already exercise request, completion and slot release. Future comparisons
should include the event center, the absolute low clock, draw order and
the continued phase-four visits. A controller stopped on window close
would miss the final allocation interval entirely.

The final sample ends before the stage status read at `00:99FB` / `0019FB`
after X has published $FF. Eleven records are still live in each trial.
Their later cleanup, campaign selection and victory handling require
separate checks. This is native CPU evidence and a pinned source
comparison. No other host explosion producer, hardware output or
equivalent X1/X3 event has been tested here.

```sh
python -B tools/parity/native_x2_sigma_hub.py --write
python -B tools/parity/test_x2_sigma_hub.py -v
```

Set `XSHARP_TEST_ROM_X2` to the private approved image. Keep the source
revision available locally. Omit `--write` to check the committed page.
