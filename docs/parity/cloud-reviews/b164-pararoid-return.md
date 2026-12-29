# R13 · Pararoid S-38 at the second encounter

**The attachment can appear on the same display as the first
command for the center.** At marker 118, three pixels of the parasite are
already visible before the center contributes any color. The first
rear-arm pixel arrives 120 commands later. In this run the center
and parasite enter the command together because the newly allocated
chassis runs **before** its parent.

This is an independent X2 USA control for B164 and B165. The private
Slope Jumps movie ends at 568. The [first room](b164-pararoid-display.md)
and the extension from +1148 use synthetic input. Here +`s` counts
from the end of that recording. A command at +`s` reaches the
screen at +`s+1`. For example, +4355 is producer 4923, display 4924.
The original report supplies no input frame for a direct match.

## Why the earlier slot changes admission

The [marker and pool listing](../native-code/x2/x2-actor-pararoid-s38.md)
places stage 01 marker 118 at bus $29:D998, file $14D998. Its
ID/subtype is $12/01 at (4000,1888). $00:D1C1 walks active direct
pages from $0D18 in strides of $40 up to but excluding $10D8.
The visit order also applies to new slots created within the pass.

| Producer | Observed effect |
| ---: | --- |
| +4113 | X reaches 3872. The parasite enters $0DD8. ID $0B still occupies $0D18, $0D58 and $0E18. |
| +4114 | X reaches 3873. The positive difference at $01:C39D releases the wait. The requested lock is (3840,1792). |
| +4149, +4151 | The three $0B slots are free, then $0D98 loses $02/07. |
| +4162, +4163 | Camera X reaches 3840. The next pass moves the parasite to (4032,2032) via $01:C440 and creates $14/02 at $0D18, behind the scan. The old Y of 1892 is still there. |
| +4164 | $04:836C reads parent +$33. The chassis copies Y=2032 and the nine children point back to $0D18 through +$33. The parasite points to $0D18 through +$3C. |
| +4183, +4189 | Temporary parts $14/06 and $15/0C have retired before either enters the command. A later $02/07 in $0F58 belongs to a different actor. |
| +4354, +4355 | World Y changes from 2032 to 2031. Screen Y crosses 240 → 239. Center, lower piece and parasite pass admission on the same logic tick, $9F. |
| +4953 | All seven main parts and the parasite change bit 6 of +$11 together. Order remains unchanged. |

The [CPU test](../../../tools/parity/test_x2_pararoid_return.py)
takes the same aligned marker-118 setup twice. In the second run,
swap only the initial 64-byte marker slot with a free $0DD8 before
the first scheduler visit. No later slot, position or state is forced.
The two clocks below are local to the aligned setup.

| Initial parent | New chassis | First chassis initialization | Center and feet | Parasite | Guard and plates | Arms |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| $0D18 | $0D58 | 2198 | 2388 | 2389 | 2389 | 2390 |
| $0DD8 | $0D18 | 2199 | 2389 | 2389 | 2390 | 2391 |

At the $00:D859 check on 2388, the parent still has Y=2032 in
both runs. In the first run, the later chassis can already use
Y=2031. In the second run the chassis needs one extra pass. The
[older 36-request result](b95-moth-underground.md) for the feet
survives both schedules. Do not shift every actor by the same amount.

## First admission and first visible pixel

Selectors 04 and 06 feed the lists at $07C0 and $0800. The first
seven rows in the table are the main parts in command order. All
have OBJ priority 2. The last row is the separately queued parasite.
The chassis has no drawing entry of its own. Each number labels the
**producer** of the corresponding display. A cell is a committed OAM
entry. Ink is a nontransparent point after scanline fetch. A visible
point must win against the other objects and backgrounds.

| Role | Slot | First command | First cell | First ink | First visible | Visible points and rows on that display |
| --- | --- | ---: | ---: | ---: | ---: | --- |
| Upper guard | D58 | 4356 | 4356 | 4356 | 4380 | 3 on 190 |
| Side 02 | D98 | 4356 | 4356 | 4356 | 4378 | 2 on 190 |
| Near arm | E18 | 4357 | 4373 | 4373 | 4448 | 2 on 190 |
| Center | E58 | 4355 | 4355 | 4355 | 4375 | 1 on 190 |
| Side 04 | E98 | 4356 | 4356 | 4356 | 4401 | 2 on 190 |
| Rear arm | ED8 | 4357 | 4389 | 4389 | 4475 | 1 on 190 |
| Feet | F18 | 4355 | 4391 | 4397 | 4470 | 1 on 189 |
| Parasite | DD8 | 4355 | 4355 | 4355 | 4355 | 3 within 187–190 |

The first parasite pose is $C9. Of 68 opaque points, 16 win among
objects and three survive the floor. The first visible rear arm has
201 opaque points, 113 OBJ wins and one surviving point. Moving it
to a different plane would also change which background can mask it.

## Opaque overlaps for the engine team

* At +4455, (169,190) gives side 04 in slot 50 over the rear arm
  in slot 56. Their RGB555 values are 8523 and 5252 in decimal.
  The side wins at 22,698 distinguishable points across 559 displays.
* At +4887, (80,145) gives near arm 45 over center 53, colors 5252
  and 6377. In the [isolated host order](b165-pararoid-draw.md)
  the center wins. All 25 such differences occur on this one display.
* At +5018, (162,159) gives rear arm 60 over feet 76. The rear arm
  wins 437 distinguishable points against the feet across nine
  displays. It is behind the center and side 04, ahead of the feet.

For 640 displays with the entire seven-part group contiguous in OAM,
hold geometry, opaque samples, fetch limits and backgrounds fixed
and permute only the seven owners using the measured host ordering.
The first 52 color changes at +4391 are guard versus center.
Across the eligible displays, 152,927 color samples change. Of those,
109,208 involve guard versus center, 37,892 center versus side 04,
5,802 guard versus side 04 and 25 near arm versus center. This
measures sensitivity to order. It does not measure a Windows render.

## Reproduction and scope

The [observer](../../../tools/parity/linux_x2_pararoid_return.py)
checks 976 queue producers (+4100 through +5075). For 975 adjacent
displays it checks 15,628 actor submissions and 58,426 committed
cells after 16 HUD slots. The last producer has no following display.
The detailed scan covers the 720 commands from +4355 through +5074.
It checks the composite and OBJ-only views at every tracked
intersection and every overflow row. Maximum load was 27 objects
and 39 tile columns. The 34-column limit affected 134 rows on 49
displays. Of 415 points with dropped ink, 205 changed the OBJ color.

Both runs agreed on all 5,644 low-WRAM blocks, five-domain hash rows
and state records, including the initial state. Each logged one
Waterbox hash warning and two X11 BadMatch messages. The result is
specific to the pinned build, core, firmware and movie. The
[numerical report](b164-pararoid-return.json) retains only aggregates
and selected witnesses. Actor ranges give first, last and count.
Pairs add total, first X/Y, OAM slots and RGB555 values. A first
visible row gives ink, OBJ wins, final wins, ink Y bounds and visible
Y bounds.

With `tools/parity` on PYTHONPATH and the approved local input paths
set, use a fresh private directory outside both checkouts.

```sh
python -BuP -m linux_x2_pararoid_return --base "$XSHARP_TEST_PARAROID_RETURN" \
  --capture --emulator "$EMUHAWK" --movie "$SLOPE_JUMPS" \
  --rom "$XSHARP_TEST_ROM_X2" --cx4 "$CX4" --write
python -BuP -m unittest -v test_x2_pararoid_return test_linux_x2_pararoid_order
```

Omit `--capture` and the four input paths to reuse a private pair.
Omit `--write` to compare against the checked-in report.
