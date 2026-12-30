# B160 · The opening READY and X on the first bike

X2 USA · R07 · ENG-20261229-10

Game Start leaves the approach clear. The first READY actor exists while
the camera is scrolling. Its anchor stays at the position sampled at birth.
Every part it submits is off the left edge. X and his bike both carry the
horizontal flip on the first visible ride. The bike triggers the Cannon
Driver leg break **before** X lands. A separate actor then draws READY.

These are observations of the USA revision selected by
[the parity tools](../../../tools/parity/annotated_routines.py). The live
case is a cold, neutral Game Start. The equipment and checkpoint controls
are independent CPU fixtures. Only counts, coordinates and command
properties are compared.

## Which clock moves the letters

F denotes the completed normal-speed controller advance from power-on.
V1 is the first visit to the stage opening routine at $00:98B7, F1012.
T0 is the first gameplay dispatch at $00:CEAB, F1176. A display command
in F appears in OAM sampled after F+1. Independently projecting the
calls to $00:D42A in their observed order with a reservation of 16
matches the 25 off-left parts and all 32,595 gameplay parts intersecting
the view. There are 34,511 accepted parts before horizontal clipping
through the last paired call at F1954. This relation was measured on the
cold route.

* $01:EABF initializes class $0A. $01:EAD3..EAEE samples camera plus
  (128,112), stores group $19, attribute $32 and a delay of 32. The
  opening slot $1CF8 has parameter zero and tile offset zero. It keeps
  the world position (128,624).
* V2..33 spend the delay. At $01:EB05 the program advances 130 times,
  V34..163. $01:EB09 passes each candidate to $00:D859. The word test
  accepts local X from −32 through 287 and local Y from −16 through
  239. Out-of-range X branches at $00:D868 and clears +$0E at $00:D87B.
* Only V34..42 reach $00:D42A. The camera there is X132..164, four
  pixels ahead of the earlier admission test. The glint's first slot
  is X−24 through −17. That right edge is the greatest X of any of the
  25 parts. The live OAM prefix at F1046..1054 agrees. No early letters
  are hidden behind a background or waiting for a palette.
* The two later checkpoint controls hold camera (4160,512) and
  (7168,0). Each accepts all 130 commands centered at (128,112)
  relative to that camera. Their players enter action $22 without the
  pair of bikes. A controlled death before either marker repeats the
  scrolling suppression. See [B107](../native-intro-arrival/README.md)
  for the marker and reset preconditions.

## What happens at the legs

| T | F | Observed event |
|---:|---:|---|
| 0 | 1176 | $08:9556 selects player action $5A. The initial pose is above the view. |
| 1 | 1177 | $08:A89D drives the approach. Player $09D8 and bike $1838 submit at (668,659), camera (660,512). |
| 2 | 1178 | The first pair reaches OAM. X claims 287 opaque points and the bike claims 501 after earlier objects. |
| 465, 473 | 1641, 1649 | Player pose changes from 104 to 106 and then to 105. All retain $62. |
| 527, 528 | 1703, 1704 | Both are at (3748,658) and the bike receives +12 px per visit. X switches to pose 23 and the bike advances to X3760. |
| 555 | 1731 | Cannon Driver $0D18 reads zero at $03:8D9C. The bike advances from X4072 to 4084 and $2A:F6B8 writes four to $1F53. |
| 556 | 1732 | $03:8D9C first reads four. Body +$3D changes from two to four. |
| 557 | 1733 | The body takes pose one and two velocity words of $0200. The released bike slot now holds a leg fragment. |
| 558, 559 | 1734, 1735 | Two alternating sets of four fragment slots first reach the packer. Their first admissions follow the break. |
| 570 | 1746 | X reaches X4016 and Y655 + 34/256. |
| 571 | 1747 | The floor branch at $08:A988 reaches the allocation at $08:A99E. A new $0A/1 in $1C38 samples (4064,624) and uses offset $60. |
| 604 | 1780 | The new glint is packed. The camera is at (3936,515) on this shake visit. |
| 605 | 1781 | OAM slot 23 shows the glint at (108,106), 20 opaque points. The CPU now packs the R with camera Y512. |
| 606 | 1782 | OAM slot 26 shows the first R at (108,111), 35 opaque points. |
| 628 | 1804 | The first full image has 411 distinct front points. The first blank blink is at F1814. |
| 691 | 1867 | Player action leaves $5A. The banner still has commands through F1909. F1910 carries the last OAM image. |

The second actor's 130 submissions are independent of the return of
control. In 37 opacity samples the largest conservative row budgets
are 21 objects and 28 tile columns. OBJ rotation is off, mode $09
enables BG1, BG2 and OBJ on the main screen, BG3 is off and the sampled
windows and color math are disabled. The front READY parts have priority
three, above either enabled background. Counts for X and the bike refer
to the OBJ plane. They do not establish the final composition of priority
two against a high background. No display capture is needed.

See [the class $0A and player routines](../native-code/x2/x2-pool-f653-0a.md)
and [the display packer](../native-code/x2/x2-service-00d25a.md).

## Facing and equipment

During the ride the player's attribute is $62, group $00, bias $00.
The bike has $6D, group $22, bias $8E. Both have bit $40 set. This is
an independent horizontal reflection on each actor. The bike is a
separate record, including on the frames where their integer positions
coincide. The first $09D8 record has seven parts followed by thirteen
parts from $1838 at F1177.

The live Game Start has inventory $1FD0 = 0. To test an equipped start,
the CPU control changes this byte after the opening and before player
initialization. The call at $08:95C8 reaches $08:C335. With A eight
bits and X/Y sixteen bits, $08:C339 reads the flags. Bit $01 replaces
the player group with $18 at $08:C344. $08:C34C shifts the remaining
bits, allocating arms ($02), body ($04) and legs ($08) in fixed
slots. The later refresh at $08:B97C is a separate path.

All 16 masks are checked on the first mount. A second, uninterrupted
CPU control keeps $0F through T474. The followers at $01:82FA copy
the player's pose and integer position. At the packer the order is
body $0B08/group $5E, legs $0B28/$5F, arms $0AE8/$5D and player
$09D8/$18. This differs from allocation order. The vehicle itself
does not receive those parts.

| T | Pose | Descriptor | Source to VRAM word $6000 | Source to $6100 | Unobstructed counts in that order |
|---:|---:|---|---|---|---|
| 1 | 104 | $05:9B0A | $2C:A600, 384 B | $2C:A780, 320 B | 102, 109, 44, 158 |
| 465 | 106 | $05:9B22 | $2C:AB80, 480 B | $2C:AD60, 256 B | 121, 110, 48, 137 |
| 473 | 105 | $05:9B16 | $2C:A8C0, 448 B | $2C:AA80, 256 B | 125, 110, 32, 139 |

The executed queue at $0500..050F agrees with the matching descriptor
under $05:9609. The two requests per pose already cover the additional
parts. Counts use an unclipped origin and only the four player records.
With the same transfers, a helmet changes seven positions of the base
opacity mask in each pose. This establishes that all four upgrades can
contribute during the ride in a synthetic loadout. It does not make
those upgrades reachable at Game Start. See [the equipment initializer](../native-code/x2/x2-service-08b97c.md).

## Independent engine control

The comparison uses [ca446c283199bf107b5a92f8aff9a1259dec39bd](https://github.com/sharivan/XSharp/tree/ca446c283199bf107b5a92f8aff9a1259dec39bd).
The four Intro resources are in XSharp.Enemies.X2. They are absent in
the test assembly. The control uses the existing stage 00 encounter
fixture, replaces its dimension-only sheets with the packaged indexed
crop backend before the bikes spawn and supplies the pinned READY sheet
via the test texture decoder. The observations end at render calls.

* The initial camera matches. V34 still issues four FillRectangle
  calls. V35 issues an R at (108,107). ReadyHUD.RenderOpening uses
  the current camera center each time. For this particular rolling
  arrival, preserve the 164 visits and the camera motion, then apply
  the sampled world anchor and the pre-scroll admission rule. The
  landing actor and stationary checkpoints must retain their prompts.
* The first ride has Player.DefaultDirection and Player.Direction both
  RIGHT. The mounted provider selects IntroXRide. Its native source
  cells retain the orientation of the unflipped assembly. In the
  submitted matrix X has M11 = +1 and the bike has M11 = −1. The
  two RIGHT values alone therefore cannot establish what users see.
  The 25 × 40 crop pivots eight pixels from the left at screen X8.
  The submitted orientation leaves all 391 opaque points on screen.
  Reflecting around the pivot leaves 287, matching the first live OBJ
  count. This compares body geometry before occlusion by other layers.
* The seven scripted body cells are selected through T690. The provider
  leaves UseEquipment false. A synthetic X2 loadout with the helmet,
  arms, body and legs together or each alone still sends one blue-base
  record at T1. The logical arms and body bits are swapped between the
  engine enum and the original inventory. The comparison selects each
  slot by name. $00, $18 and the three followers must be distinguished.
  The seven-cell resource only supplies group zero.
* An isolated negative control with the four banks omitted reaches a
  NullReferenceException on both direct DrawPose calls at T1 and T2.
  This is a fixture observation with missing resources. The facing
  comparison above uses the complete four-bank assembly.

The Intro sources, ReadyHUD, PlayerPoseEffects, indexed object reader,
animation and X2IntroBikeTests have the same versions in b278f85d.
Player and BaseEngine have intervening X3 changes. This is not an
execution of eb7122e4 or of a desktop sandbox session. The two managed
checkpoint controls use the fixture's animation-end notification and
only establish dispatch, player state and absence of a hidden bike.

## Repeat the checks

Run from the repository root with the existing Python parity environment.
The optional tests are skipped by discovery.

```sh
python tools/parity/test_x2_intro_first.py --replay
python tools/parity/test_x2_intro_first.py --managed
python tools/parity/x2_intro_first_objects.py --capture "$NEW_PRIVATE_DIRECTORY" \
    --emulator "$BIZHAWK/EmuHawk.exe" --rom "$XSHARP_TEST_ROM_X2" --cx4 "$XSHARP_TEST_CX4"
python tools/parity/x2_intro_first_objects.py --check "$NEW_PRIVATE_DIRECTORY"
```

* `--replay` needs the headerless USA revision in XSHARP_TEST_ROM_X2.
  The CPU fixture drains presentation queues between visits, supplies
  brightness completion and uses the existing stage loader. It claims
  neither asynchronous display timing nor a save file.
* `--managed` adds .NET 9, the pinned source revision in local Git and
  two previously built test directories including portable symbols.
  Set XSHARP_TEST_CLOCK_BUILD to the one with the four resources
  IntroXRide, IntroXBike, IntroGreenBike and IntroFlyby generated by
  StageEffectResources.targets in XSharp.Enemies.X2. Set
  XSHARP_TEST_CLOCK_EMPTY to the matching build without those banks.
  Keep the stage 00 package available at the test project's original
  source location. The harness checks source documents, bank digests,
  level and READY inputs and builds only a temporary control.
* `--capture` needs Linux BizHawk 2.11, BSNESv115+, Mono, Xvfb, the
  local X2 revision and local CX4 firmware validated by the existing
  launch tools. Choose a new directory outside Git. The normal-speed
  run is muted. It starts with no movie or state, presses Start on
  advances with remainder zero or one modulo 90 until stage entry,
  then stays neutral. The Lua observer performs no memory writes.
  It emits command fields and aggregate opacity counts. `--check`
  reuses the private run. The launch helper creates private copies of
  the emulator and inputs. Keep the entire directory out of version
  control. The two cold runs here had two startup X11 BadMatch messages
  each, zero Waterbox hash mismatches and a complete 1,955-advance clock.
