# B361 · Mac's load signal reaches the controller but leaves the package on bank zero

**The first request is on visit 4 with uninterrupted loading.**
The compiled `IPlayerControlSource.AdvancePlayerControl` raises
`LoadBackground` through its fixed actor for one visit.
The engine's background selector stays zero, including during
that call. The level package rejects selector one for all 56
object and palette combinations. These are separate checks
for the [Mac room character discrepancy](b361-mac-room.md).

## Follow the fixed slot across the grant boundary

Use the [original takeover](../native-code/x3/x3-shared-03ac7c.md)
after the ceiling has opened. Entry is visit zero. The SNES
executes the character handoff and sets 60 at `$0CC8+$3C`.
Begin the compiled comparison at the next call, step `$1A`,
with the same timer and the entry accepted. Count one call
per visit. All columns except the first two are visit numbers.
The last two columns are equal on the CPU and the host.

| Reader yields | Object grants | Native tile request | Last tile service | Managed signal | Floor test enabled | Release |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 0 | 3 | 4 | 11 | 4 | 64 | 65 |
| 1 | 4 | 5 | 12 | 5 | 65 | 66 |
| 5 | 8 | 9 | 16 | 9 | 69 | 70 |
| 17 | 20 | 21 | 28 | 21 | 81 | 82 |

* The first row uses the actual [Mac handler](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Enemies.X3/Intro/Mac.cs#L220-L254)
  with no change to its work counter. It sets three when
  `LoadObjects` is true on visit 1 and decrements immediately.
  The outgoing values are 2, 1 and 0. On visit 4
  [the control](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Enemies.X3/Intro/X3MacCaptureControl.cs#L130-L145)
  leaves `WaitForLoad` and requests the background.
* Other rows exercise schedules that require more than three
  grants. The CPU receives one high status at the first resource
  poll, the first five polls from the prior 17-yield schedule,
  or all 17 of those designated polls. The host is supplied
  the corresponding remaining work **once**, before visit 2.
  Keeping the built-in count of three would leave the request
  at visit 4, up to 17 calls early in these controls.
* After each owner and player pass, before the next job
  service, CPU status `$0040` is nonzero through the last
  object grant. The next call posts slot `$20` and sets
  `$1F19=1`. The timer is still 60 then. On the next visit
  it becomes 59 while `$0050` remains active. The eighth
  and final tile service sees 53. Polling tile completion
  before starting this timer would introduce a new delay.
* Player floor bit two at `$0A03` first appears at
  42 in each CPU run. The owner waits until
  after the timer reaches zero to test it. On release the
  object route returns from `$0F` to `$02` and the tile
  request clears. There is no reverse tile upload at that
  point. Keep the last transfer distinct from its request byte.

The four schedules give 283 fixed-slot calls per profile.
The step, timer, object and tile signals and completion agree
at every tested call under the stated inputs. Both the X3
and strict X1 profiles keep package state (4,0,4). This is
the test state for object, background and palette respectively.
Its first selector is a packaged scene value. The temporary
SNES job selector is a separate field.

## What the package rejects

Read stage 00 with the actual `LevelPackage.Read` and bind
its `JsonLevelLoader` to the test engine. The 112 available
states contain 56 triples with background zero. For each,
keeping object and palette unchanged and substituting two
gives another available triple. Substituting one causes
[`ForResources`](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp/Engine/IO/LevelPackage.cs#L149-L158)
to report an unknown state. The independent
[`ValidateDynamicSelectors`](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp/Engine/IO/LevelPackage.cs#L47-L66)
check also accepts two and rejects one.

The fixed actor's signal alone does not change the selected
resource state. The caller handles `LoadObjects` but has no
matching selector write for `LoadBackground`. Exposing the
signal to a resource consumer would still require a valid
bank in the package. Check the replacement foreground tiles
at the [existing room coordinates](b361-mac-room.md#camera-crossing-and-the-linked-actors)
after the seven publications, and keep them separate from
[Maoh's later bank two](b362-maoh-plane.md).

### Selected instructions

A and X give widths in bits. File offsets assume headerless
LoROM. The owner is at D=`$0CC8`. All step numbers in the
comments are byte offsets into its dispatch.

```asm
; Bus       File    A  X   Instruction
$03:AC67  $01AC67  8  8   LDA #$3C          ; Seed 60 on the entry call.
$03:AC69  $01AC69  8  8   STA $3C           ; D=$0CC8. Store in +$3C at $0D04.
$03:ACB6  $01ACB6  8  8   LDA $1F18         ; Read the current object route, two on this path.
$03:ACB9  $01ACB9  8  8   STA $43           ; Save it in the fixed slot.
$03:ACBD  $01ACBD  8  8   STA $1F18         ; Install temporary route $0F.
$03:ACC0  $01ACC0  8  8   JSL $00B1DC       ; Post the object service in slot $10.
$03:ACC9  $01ACC9  8  8   LDA $0040         ; Read object status before advancing the wait.
$03:ACCC  $01ACCC  8  8   BNE $03:ACDB      ; Z clear returns without consuming any timer ticks.
$03:ACD4  $01ACD4  8  8   STA $1F19         ; Store the background selector, A=1.
$03:ACD7  $01ACD7  8  8   JSL $00B5A5       ; Request $00:B5CC in slot $20.
$03:ABD1  $01ABD1  8  8   DEC $3C           ; At step $1E decrement +$3C, even if slot $20 is active.
$03:ABD3  $01ABD3  8  8   BNE $03:ABD9      ; With Z clear the floor check is still ineligible.
$03:ACDF  $01ACDF  8  8   BIT #$04          ; At step $20 test bit two of $0A03.
$03:ACE1  $01ACE1  8  8   BEQ $03:ACF7      ; Z set means remain in this step.
$03:ACEB  $01ACEB  8  8   STA $1F18         ; Restore the saved object route.
$03:ACEE  $01ACEE  8  8   STZ $1F19         ; Clear only the tile request byte.
$03:ACF5  $01ACF5  8  8   STZ $00           ; Retire the fixed slot.
```

## Boundaries and regeneration

The compiled control uses .NET 9 Release `ce0f310a6`. It
checks 16 portable PDB documents, including Mac and the fixed
actor. Fifteen are identical at `78be450ea`. Player code
changed. The host supplies a grounded player throughout, calls
the control source directly and reads the engine state
afterward. It skips the entry itself, source selection,
player physics, HUD, room traversal, graphics upload and
rendering. No additional caller is inferred. The original CPU
uses the post-ceiling fixture and the checked reader yields
from [the takeover tests](../../../tools/parity/test_x3_intro_identity.py).
This comparison is specific to X3 stage 00.

Set `XSHARP_TEST_ROM_X3` to the pinned private USA image and
`XSHARP_TEST_X3_STAGE_BUILD` to the trusted test output.
From `tools/parity` run

```sh
python -B managed_x3_mac_transfer.py --directory "$XSHARP_TEST_X3_STAGE_BUILD"
python -B -m unittest test_x3_mac_transfer_managed
```

Add `--write` to regenerate the report.
