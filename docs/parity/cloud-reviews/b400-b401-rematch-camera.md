# X2 B400 and B401 · Ostrich victory and the climb back in the hub

**B400.** The second hub arrival restores **both** top limits to 512 at t32.
The first camera position that depends on the request is t87, where the
original reaches Y765. Keeping the request at 768 holds Y768 through t224.
Writing only the request hides a second fault. It preserves the positions
here but changes the work of 50 camera passes.

**B401.** In the rematch, the final health gain is t480. The boss changes the
four requested limits and two horizontal focus targets at **t482 before
tracking**. The first camera motion is t483. Delaying the requests until
after tracking shifts eight camera samples. Leaving just the focus targets
at 128 first changes the cost at t487 and camera X at t491.

These are CPU controls on X2 USA `637079014421563283cded6aeaa0604597b2e33c`.
The camera planner and limit helper at `12d90e3ea87b48a14846a9298e24379a6834dbf2`
match all 1,060 measured calls with the correct input state. The
integrated loader, boss and camera handoff still need a local runtime check.
This expands the evidence for two field reports. It adds no new decoded
byte range or whole-game behavior percentage.

## Route and clock

A visit is a pass through `$00:9785` with `$D2=04`. Reset t to zero at
each room's first such pass after the transfer harness releases gameplay.
This is a CPU fixture, separate from the [Linux Crab recording control](linux-x2-rematch.md).
The [selector harness](../../../tools/parity/test_x2_crab_rematch.py) supplies
the stage grid and unlocked selection context, splits the loader at its
waits, drains presentation queues and approximates brightness. The
[Ostrich route](../../../tools/parity/test_x2_ostrich_rematch.py) supplies
movement to the upper pad. The same harness clears the transformation
window and the [projectile bridge](../../../tools/parity/test_x2_ostrich_blades.py)
answers five integer divisions. There were zero single-shot bridge commands.
The run does not simulate the PPU, an audio stream or a full scheduler.

1. Reach selector 1 at t394, then selector 8 at hub t257. The first
   contact at hub t207 snaps X from (671,767) on t206 to (680,762).
   The room loads the player at (1584,1792) and camera at (1536,1792).
2. Wait through t489. Use the equipment button at t490, short walks and
   ordinary Crystal Hunter shots. [The receiver](../native-code/x2/x2-shared-08e9e9.md)
   sees weapon 7 on each observed health decrease. X stays at 16 HP.
   The boss starts at 32. The sequence in visit→remaining HP is 552→29, 754→26, 815→23, 959→20, 1020→17, 1163→14, 1223→11, 1364→8, 1424→5, 1565→2, 1626→0.
3. `$2A:C016` registers [the palette worker](../native-code/x2/x2-shared-0093a8.md)
   at t1688. Run `$00:93A8` separately from the registered state with
   waits reduced to elapsed visits. The isolated worker takes
   1,352,060 instructions. Feed only its observed `$58` phases
   0/1/2/3/4/5/255 at ages 0/62/154/246/368/488/520 into the stage fixture
   beginning on the following visit, and clear the task slot at exit.
   Timing across tasks remains conditional on that scheduling convention.
4. At t2270 `$08:E2FA` writes `$1FB4=01`, `$08:E2FF` writes `$1F36=80`,
   `$08:F0AE` sets `$40` in `$1FD9` and `$00:9932` selects `$D2=0E`.
   `victory(image)` returns here with D=0, S=`$01FF`, DB=6, M/X=8/8.
   Run the transfer again with no selector, mask, position or HP edits.
   Nine scans and the brightness release leave the player at (512,768)
   and camera at (384,768). `$09CC` now reads 108, versus 139 on the first arrival.
5. Repeat the same climb. The recorded position, limits, focus and player
   action fields match the first hub visit through t206. At t207 slot
   `$15A8` holds selector 7, selector 8 is absent and X continues to
   (672,767). This distinguishes a completed rematch from repeating the
   initial selector test.

## Two release sites

Addresses below are SNES bus addresses. The unheadered LoROM offsets are
`$42628` for the player call, `$0667B` for the reload, `$32BFB` for
the hub top word, `$468FE` for the meter and `$04F26` for the tracking call.
See the [checkpoint routines](../native-code/x2/x2-checkpoint-loader.md),
[records](../native-code/x2/x2-additional-checkpoints-12.md),
[meter](../native-code/x2/x2-shared-08e8fe.md) and
[scroll code](../native-code/x2/x2-camera-scroll.md) for the full listings.

```asm
08:A624  LDA $0F       ; D=$09D8, byte marker
08:A626  BPL $A62F    ; wait while bit 7 is clear
08:A628  JSL $00E67B  ; hub t32, DB=$06
00:E685  LDA $A4D9,X  ; M/X=16/16, X=$0722, read $06:ABFB
00:E688  STA $1E6A    ; effective top
00:E68B  STA $1E78    ; requested top
00:E68E  PLP          ; restore caller widths, then RTL

08:E91A  LDA #$02     ; D=$0D18, M/X=8/8, meter divider reloaded
08:E924  REP #$30     ; after selecting mode/action/step 02/04/00
08:E949  STX $1E6E    ; rematch requests left 0, right 3840
08:E94C  STY $1E70
08:E94F  LDA $0000    ; Y=1816 from the stage-12 branch
08:E952  STA $1E78
08:E955  STA $1E7E
08:E95B  STA $1E84    ; after LDA #$0040, left focus 64
08:E961  STA $1E86    ; after LDA #$00C0, right focus 192
08:E964  SEP #$30     ; byte widths before the player request

00:CF26  JSR $DDDC    ; use current limits and focus
00:DDFD  JSR $E166    ; D=$1E58, M/X=16/8, update effective limits
00:CF29  JSR $D228    ; excluded from the cost below
```

The [hub record](../native-code/x2/x2-additional-checkpoints-12.md)
at `$06:ABE7` holds 768 at +`$0A` and 512 at +`$14`.
The transfer writes the former to both tops at `$00:E609/E60C`.
The later reload touches neither camera Y nor the X limits. Ten isolated
selector calls return tops 256, 512, 1024, 1024, 1024, 1024, 1024, 1024,
1792 and 1280. Each costs 802 intrinsic master clocks with the fixture's
registers. In room 8 the deferred top equals the initial 1792.

The Ostrich meter decrements +`$34` each visit. A gain to 32 still sets
bit 7 of +`$27`. A divider of two waits. A divider of one and masked HP
32 release on both `$20` and `$A0`. Twelve controls cross these states
with HP 31 and stages 7/12. Stage 7 requests X4096–7680 and Y792.
The rematch writes its six words before `$08:DD02` and the same visit's
`$00:CF26`. At t489 the left release in `$00:E17B–E1A4` sees screen X
1584−1522=62. Subtracting 64 leaves −2 with carry clear. `ADC #$0002`
produces zero, below four, so the effective left limit takes the exact
request of zero. The right edge still advances independently.

## Measured camera results

Positions and limits are decimal pixels after each pass. The room series
uses the same opening through t489 followed by neutral input through t511.
The victory route chooses the weapon at t490. The return series uses the
post-victory state throughout. The clocks cover `$00:CF26` up to, excluding,
`$00:CF29` using the instruction cost model, with no refresh or DMA.

| Visit | Player | Camera | Effective X | Effective Y | Focus X | Clocks |
|---|---|---|---|---|---|---:|
| Hub 0 | 512, 768 | 384, 768 | 256–512 | 768–784 | 128, 128 | 5,146 |
| Hub 31 | 512, 943 | 384, 784 | 256–512 | 768–784 | 128, 128 | 5,436 |
| Hub 32 | 512, 943 | 384, 784 | 256–512 | 512–784 | 128, 128 | 5,436 |
| Hub 33 | 512, 943 | 384, 784 | 256–512 | 512–784 | 128, 128 | 5,436 |
| Hub 86 | 544, 864 | 416, 768 | 256–512 | 512–784 | 128, 128 | 33,104 |
| Hub 87 | 545, 861 | 417, 765 | 256–512 | 512–784 | 128, 128 | 38,998 |
| Hub 207 | 672, 767 | 512, 662 | 256–512 | 512–784 | 128, 128 | 5,544 |
| Hub 224 | 697, 767 | 512, 662 | 256–512 | 512–784 | 128, 128 | 5,544 |
| Ostrich 480 | 1584, 1955 | 1536, 1808 | 1536–1536 | 1792–1808 | 128, 128 | 5,574 |
| Ostrich 481 | 1584, 1955 | 1536, 1808 | 1536–1536 | 1792–1808 | 128, 128 | 5,574 |
| Ostrich 482 | 1584, 1955 | 1536, 1808 | 1534–1538 | 1810–1810 | 64, 192 | 7,608 |
| Ostrich 483 | 1584, 1955 | 1534, 1810 | 1532–1536 | 1812–1812 | 64, 192 | 36,550 |
| Ostrich 487 | 1584, 1955 | 1526, 1816 | 1524–1528 | 1816–1816 | 64, 192 | 35,662 |
| Ostrich 489 | 1584, 1955 | 1522, 1816 | 0–1524 | 1816–1816 | 64, 192 | 6,466 |
| Ostrich 490 | 1584, 1955 | 1520, 1816 | 0–1522 | 1816–1816 | 64, 192 | 5,952 |
| Ostrich 491 | 1584, 1955 | 1520, 1816 | 0–1522 | 1816–1816 | 64, 192 | 6,026 |
| Ostrich 511 | 1584, 1955 | 1520, 1816 | 0–1522 | 1816–1816 | 64, 192 | 6,026 |

For the controls, suppress only the named stores in a private copy of
the probe. The delay case keeps both focus writes on time and delivers
the four request words after t482 tracking. The table shows the first
and last difference with the number of affected visits in parentheses.
The two original series have separate baselines. All player positions
match their own baseline across these windows.

| Scenario | Calls | Total clocks | Effective limits | Camera XY | Cost |
|---|---:|---:|---|---|---|
| Ostrich | 32 | 294,710 | — | — | — |
| Omit four requests | 32 | 178,368 | 482–511 (30) | 483–511 (29) | 482–511 (30) |
| Omit two focus stores | 32 | 484,758 | 489–511 (23) | 491–511 (21) | 487–511 (25) |
| Omit all six | 32 | 178,368 | 482–511 (30) | 483–511 (29) | 482–511 (30) |
| Return | 225 | 2,513,166 | — | — | — |
| Omit effective top | 225 | 2,544,416 | 32–80 (49) | — | 32–81 (50) |
| Omit requested top | 225 | 2,032,558 | 32–224 (193) | 87–224 (138) | 32–224 (189) |
| Omit both tops | 225 | 2,001,308 | 32–224 (193) | 87–224 (138) | 86–224 (139) |
| Delay four requests by one pass | 32 | 294,258 | 482–490 (9) | 483–490 (8) | 482–491 (10) |

## Handoff to XSharp

- `X2RematchRooms.cs` builds the compatibility box from word offset 20,
  including the deferred top. `JsonLevelLoader.cs` appends those records
  when only one ordinary checkpoint is present. Check the actual resource
  path, then log the active and requested tops at arrival and at the
  marker transition. Check the value seen by the first tracking call
  after that transition before changing the resource.
- `OverdriveOstrichControl` issues `StartBattle` at t482 under the observed
  t32 grounding and t206 runner handoff (1714,1791,right), using a flat
  landing at 1981 and a fixed random response. The body control agrees
  at eight earlier mode transitions and 32 health gains. This isolates
  the request timing. The handoff, terrain and player inputs were supplied.
- `OverdriveOstrich.cs` handles that request with `OnStartBattle()`.
  The reviewed `Boss.cs` and `BaseEngine.cs` path ends the introduction
  and unlocks X. No corresponding six-word publication appears in that
  path. `NativeCameraBoundsController` applies a pending stage request
  after `CompleteUpdate` and initializes focus on first entry. Check
  focus publication and both bounds before the boss-release tracking
  call. Delaying those four limits alone reproduces the eight-sample lag.
- Each helper replay imports limits and focus on the first call and at
  the release boundaries, including the later request in the delay case.
  It carries camera XY across each series, feeds the measured current
  and prior player coordinates and runs `AppendForeground` and
  `CompleteUpdate`. The 14 output words and intrinsic clock count agree
  with an independent replay of each CPU call. Stage wiring, arbitrary
  motion, lag and displayed frames remain open. No inference for X1 or X3.

## Regeneration

[Evidence](b400-b401-rematch-camera.json) records route landmarks and
digests, store rows `visit, PC, address, value, width, D, M, X`, camera
samples `visit, player XY, camera XY, effective LRTB, requested LRTB,
horizontal focus pair, player mode/step/delay, clocks` and the independent
controls. Transfer tags −1, −2 and −3 identify the first hub load, room
8 load and second hub load. Other store indices restart by room.
All numeric JSON values are decimal.

```sh
cd tools/parity
python -B native_x2_rematch_camera.py --verify
python -B -m unittest test_x2_rematch_camera
python -B native_x2_rematch_camera.py --verify --rom
python -B native_x2_rematch_camera.py --verify --build "$TRUSTED_BUILD"
```

Use the approved `XSHARP_TEST_ROM_X2` for the CPU controls or full run.
The last command also needs a trusted Release build with portable symbols
and the named source revision in local history. It verifies 10
source documents against the build. The recorded run reused unchanged
compiled dependencies. The generic boss and engine methods were checked
in source. This is a component comparison. Use `--write --build` with the
same inputs for regeneration. Keep the image and temporary memory private.
