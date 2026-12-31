# B355 · X3 carrier debris on the original display

All **15** debris owners become visible. The first appears at display
**2359**, the last disappears after **2428**. Two final requests reach
projection on 2430 without a visible pixel. The [CPU study](b355-carrier-debris.md)
tracks the last release through update 2435. Both private cold starts
match on all 72 RGB frames. This comparison resolves every opaque
debris candidate against the observed picture.

## Count from the command forward

At $03:8F70, the 468 submissions use queue 4, group $27 and the
retained actor attributes. Their first accepted output follows the
impact at 2357 by two displays. Each packet completes on the same
update and reaches OAM on the next one. The highest count including
the reserved prefix is **91**, below the limit of 128.
None of these parts vanishes from a full packet.

Of the submissions, 25 leave no projected part. The
rest produce 1,905 physical OAM entries. Of the 443
owner/display pairs with parts, 429 show at least one winning
point. Of the remaining 14 pairs, 5 have no opaque point on
screen and 9 lose all their opaque samples to coverage.
The span below runs from the first to the last visible display.
Internal gaps include the alternating visibility phase.

Requests counts submissions, Parts gives projected entries and Empty
counts submissions with zero projected entries. Seen counts distinct
visible displays.
Opaque counts nontransparent in-bounds samples, including coincident
parts. Self and Peer identify earlier opaque entries from the same
fragment or another fragment. Other includes earlier actors outside
the fifteen. BG1 counts remaining samples lost to the foreground.
Visible counts winning samples after these tests.

| Slot | Requests | Parts | Empty | Span | Seen | Opaque | Self | Peer | Other | BG1 | Visible |
| --- | ---: | ---: | ---: | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| $18F8 | 36 | 204 | 1 | 2360–2428 | 35 | 14220 | 1391 | 0 | 2 | 0 | 12827 |
| $1918 | 34 | 129 | 1 | 2359–2423 | 33 | 11932 | 0 | 0 | 455 | 0 | 11477 |
| $1938 | 32 | 115 | 2 | 2360–2416 | 29 | 10468 | 0 | 2 | 368 | 0 | 10098 |
| $1958 | 28 | 105 | 1 | 2359–2411 | 27 | 9730 | 0 | 591 | 0 | 0 | 9139 |
| $1978 | 36 | 137 | 1 | 2360–2428 | 35 | 12620 | 0 | 505 | 40 | 294 | 11781 |
| $1998 | 34 | 126 | 2 | 2359–2419 | 31 | 11581 | 0 | 578 | 536 | 1124 | 9343 |
| $19B8 | 24 | 228 | 0 | 2360–2406 | 24 | 25791 | 0 | 339 | 0 | 448 | 25004 |
| $19D8 | 32 | 128 | 0 | 2359–2415 | 29 | 20755 | 0 | 193 | 7 | 0 | 20555 |
| $19F8 | 30 | 27 | 3 | 2360–2412 | 19 | 2845 | 0 | 1261 | 0 | 0 | 1584 |
| $1A18 | 32 | 28 | 4 | 2359–2413 | 28 | 3009 | 0 | 0 | 0 | 0 | 3009 |
| $1A38 | 28 | 26 | 2 | 2360–2410 | 26 | 2756 | 0 | 249 | 425 | 0 | 2082 |
| $1A58 | 32 | 29 | 3 | 2359–2415 | 29 | 3153 | 0 | 200 | 0 | 0 | 2953 |
| $1A78 | 32 | 29 | 3 | 2360–2416 | 29 | 3095 | 0 | 1440 | 169 | 0 | 1486 |
| $1A98 | 26 | 255 | 0 | 2359–2409 | 26 | 28928 | 0 | 0 | 3538 | 0 | 25390 |
| $1AB8 | 32 | 339 | 2 | 2360–2416 | 29 | 39395 | 0 | 8103 | 2238 | 0 | 29054 |
| **All** | 468 | 1905 | 25 | 2359–2428 | 429 | 200278 | 1391 | 13461 | 7778 | 1866 | 175782 |

## Two boundaries for the renderer

The PPU evaluates nonrotated 8/16 objects in forward order and
fetches their tile columns in reverse object order. Use left to right
within each object. The three overflow lines in the [earlier flight
check](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/docs/parity/cloud-reviews/b355-aircraft-trails.md)
contain 21 evaluated objects each. On 2360 they request 36, 35 and
35 tile columns. Slots 22 and 17 belong to $0CC8. Losing their tiles
**exposes seven points of $1978** that the ordinary index comparison
would mask. No debris slot itself loses a fetched column.

| Display | Line | Dropped slot | First excluded X | Winning debris slot | Newly visible X |
| ---: | ---: | ---: | ---: | ---: | --- |
| 2360 | 150 | 22 | 126 | 62 | 137–140 |
| 2360 | 151 | 17 | 142 | 63 | 143 |
| 2360 | 152 | 17 | 142 | 63 | 142–143 |

The next independent check is at **2396 (240,184)**. Slot 48 from
$19B8 wins among objects with CGRAM index 193. High BG1 selects
index 119 over that priority-two OBJ. The 1,866 samples where BG1
wins belong to $1978, $1998 and $19B8. No other background wins a
debris comparison here.

## Conditions and limits

The source camera is (2560,1024). Low WRAM $B5–$BC gives matching
BG1 and BG2 scrolls of (2560,1024) and (768,1024). Use the preceding
update and add one to the visible row for background sampling.
OBJ priority is 2 and the palette is 4 for every debris part.
The display has $2105=09 through 2416 and 01 on 2417. Starting at
2418 it returns to 09, $212C changes from 13 to 17 and the zero-scroll
BG3 plane is enabled. $2131=A0 selects the backdrop. The comparison
needs no color arithmetic on these winning points. The tests check
the result at each relevant pixel and leave the rest of the frame
outside the layer model.

The engine check at `12d90e3ea87b48a14846a9298e24379a6834dbf2`
still finds the `CarrierBreak` flag at `X3IntroControl.cs` line 263.
The existing `X3IntroTrail` uses OBJ palette 5 for the diagonals.
Check the new debris separately with the palette, queue and priority
above. This report covers X3 USA and leaves the final XSharp render
comparison open.

## Private verification

Use the [cold-start directories](b355-carrier-debris.md#engine-handoff-and-verification).
For 69 of the displays, the exact VRAM page already exists under
`trails`. On 2422, 2423 and 2430 both original runs use the same
remaining page. A short independent cold start to 2422 stores this
one page under a new private directory. It matches the paired SHA-256
`4A832AEB22832C46464A2A10CE69D4BFCABF1276B0D767E168C3A535A07BFC82`.
BizHawk 2.11 ran muted on BSNESv115+ with Xvfb.
The log recorded two X11 BadMatch reports and zero Waterbox hash
mismatches. The Lua observer completed normally.

From `tools/parity`, use
`python -B linux_x3_carrier_map.py PRIVATE_DIR EMUHAWK_EXE X3_ROM CX4`.
Set `XSHARP_TEST_X3_CARRIER_MAP` to that new directory,
`XSHARP_TEST_X3_AIRCRAFT` to the parent of the earlier runs and
`XSHARP_TEST_ROM_X3` to the headerless USA image. Then run
`python -B -m unittest test_x3_carrier_visibility` or regenerate
with `python -B native_x3_carrier_visibility.py --write`.
Keep all captured inputs and outputs outside Git.

* SHA-256 of RGB bytes in display order, 2359–2430, for either input
  is `7297bf9f8390310096a649bba5f5ff87dffbe3ee35a0ca5a7192bd4b972e6056`.
* SHA-256 of the comparison rows in display, Y, slot and X order
  is `4df6b7d6d75b5871eacae7e803891f6e53ff9caef5176aaf644cef6924e63795`. Each LF-terminated row contains the
  display, Y, X, slot, owner, candidate index, selected OBJ slot,
  winning layer, winning index and classification as comma-separated
  fields. No pixel data is stored in the report.
