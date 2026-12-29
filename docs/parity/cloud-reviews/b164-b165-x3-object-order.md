# B164 and B165 • X3 Catfish object order

At **display 277** two Earth Commander arcs occupy (242,71).
Both are opaque and have OBJ priority 2. OAM 47 wins over 50.
At (245,70) the body wins over that same arc. Earlier in the
recording, a high BG1 tile covers a different enemy at the very same
OBJ priority. These examples answer the X3 part of
[ENG-20261229-07](engine-feedback.md#eng-20261229-07). The recording
is Frost Shield, USA, stage 05. Number zero is the loaded state.

## Which rule applies

1. [The CPU](../native-code/x3/x3-shared-00dd55.md) appends pointers,
   then reads live records at $03:8F70. Actor +$12 indexes the jump
   at $02:D669 by bytes. The first three arrays at $0700, $0740 and
   $0780 take $0A or negative, $00 and $02. Eligible direct records
   follow in $0B08, $0B28, $0AE8, $09D8 order. Then $07C0, $0800 and
   $0840 take $04, $06 and $08. $0C can keep the camera marker without
   appending anything. A tie preserves the order of the pointer writes.
2. The [CX4 program](../native-cx4-programs/program.md) starts at
   page 00. The command at $03:8DEC preserves 16 HUD entries in these
   windows. Accepted parts use increasing OAM indices, starting at 16.
   $58 reads the next part, $86 rejects Y outside −15 through 223
   and $96 commits the attribute. Signed X wraps to nine bits. A part
   outside the horizontal view can still occupy a slot. $E3 hides the
   remaining tail at Y=240. The CPU fields are +$11 for flags, +$16
   for the group, +$17 masked by $7F for pose and +$18 for tile bias.
3. At [the upload](../native-code/x3/x3-service-7e2043.md), $2102 and
   $2103 are zero. The first opaque object in physical order supplies
   the OBJ pixel. Its attribute bits 4 and 5 place that pixel relative
   to the backgrounds. The measured examples have mode $09, main screen
   $13, subscreen zero and no color math. The tests include all HUD slots
   and reject lines at risk of exceeding 32 objects or 34 tiles.

The [shared check](../../../tools/parity/native_obj_order.py) also
accepts X1 and X2 submissions. Across all three, size, tile bias, flags
and the order of accepted parts matter. In the reviewed X1 path the CPU
also adds signed +$19 to Y, reflects X only and rejects part X outside
−16 through 254. X2 and X3 execute the CX4 command and can reflect both
axes. [Six cases per game](../../../tools/parity/test_native_obj_order.py)
compare against the original writers. Full X1 lists, rotation, interlace,
different OBJ sizes and scanline overflow need separate controls.

## A tie between actors and one within the same actor

The selectors in the table are the actor fields. The record and part
numbers are zero-based. Colors are packed RGB5 values after the palette
lookup. The first color in each row matches the measured display.
The independent [X2 observer](../../../tools/parity/linux_x2_emitter.py)
also finds the first opaque slot. BG1 is transparent at the two display
277 samples and low BG2 supplies $768C. Both lines use eight objects and
at most twelve eight-pixel tiles.

| Display, dot | Owners in physical order | Selector | Record, part | OAM | Colors |
| --- | --- | --- | --- | --- | --- |
| 277, (242,71) | $1358, $1398 | 6, 6 | 6,0 then 7,1 | 47, 50 | $123E, $039C |
| 277, (245,70) | $0D98, $1358 | 4, 6 | 4,3 then 6,0 | 42, 47 | $111C, $039C |
| 276, (245,70) | $0D98 three times, then both arcs | 4 then 6 | body 4,4 then 4,5 then 4,8 | 41, 42, 45, 50, 53 | $111C, $0C63, $4631, $123E, $123E |

At logic visit 276 the body uses pose 2, the rotor pose 4, both arcs
pose 14. The CPU reads $6B and $2B from the two arc records. Combining
the part flags with the actor flips gives $2B at **both** sampled slots.
Their visible priority remains 2. The record order starts with $10D8,
then direct $0B28, $0AE8 and $09D8, followed by body $0D98, rotor
$1318, the arcs and finally Crablaster $0D58. Sorting by address would
put Crablaster elsewhere.

### Controls on visit 276

Repeat the selector, packing and CX4 code with one change at a time.
Use the observed VRAM for opacity. These are predicted OBJ winners,
separate from the original displayed colors.

| Change | At (242,71) | At (245,70) |
| --- | --- | --- |
| Original | $1358 at 47 | $0D98 at 42 |
| Reverse the two arc admissions | $1398 at 48 | $0D98 at 42 |
| Raise $1398 to OBJ 3 | $1358 at 47 | $0D98 at 42 |
| Reflect coordinates and actor facing | $1358 at 47, x=13 | $0D98 at 42, x=10 |
| Give $1358 selector $0C | $1398 at 48 | $0D98 at 42 |
| Give $1358 selector 2 | $1358 at 25 | $1358 at 25 |

## Entry, exit and reuse

| Parts | Logic | Display and first winning row |
| --- | --- | --- |
| Body $0D98 | First sent at 265, relative X=269 | Nothing visible on 266. First ten pixels at 267 from row 76. |
| Rotor $1318 | First sent at 266 | First 16 pixels at 267 from row 61. No visible ink on 268 although still sent. |
| Arc pair $1358 and $1398 | First sent together at 275 | At 276 both have opaque ink from row 69. The first wins one pixel at row 71. The second first wins at 277 from row 69. |
| First arc pair exits | Last sent at 281 | At 282 they win 49 and 31 dots. Both absent at 283. |
| Same two addresses | Reused as ID $09 with selector 4 at 292 | Their first new display is 293. Another ID $04 returns to $1358 with selector 6 at 380. |
| Moving back out of view | Last body and rotor submissions at 394 | The body last wins five dots at 385 from row 73. The rotor wins 22 at 386 from row 57. The remaining arc wins 19 at 387 from row 73. All gone at 388. |

## Partial floor coverage

Crablaster $0D58 at display 260 has 650 frontmost opaque OBJ dots.
BG1 high covers 101 of them on rows 153 through 159 and leaves 549
visible across rows 133 through 159. The same counts hold on displays
282 and 291. Its last submission is 290. Display 292 has no such part.
At x=246 the floor covers three consecutive opaque samples, then a hole
in the tile exposes the object again. The observer looks up BG pixels
at scroll plus (x,y+1), and objects at (x,y).

| Screen y | OAM | OBJ color | Final color | Source |
| --- | --- | --- | --- | --- |
| 152 | 40 | $56B5 | $56B5 | OBJ2 |
| 153 | 38 | $0C63 | $2082 | BG1 high |
| 154 | 38 | $69C8 | $673A | BG1 high |
| 155 | 38 | $0C63 | $2082 | BG1 high |
| 156 | 38 | $7278 | $7278 | OBJ2 |

## Which command reaches the screen

The muted, normal-speed BSNESv115+ prefix retains 848 consecutive
pictures and the corresponding low WRAM checks. It has 847 NMIs, 833
OAM uploads, 824 completed lists and 6,904 live slot submissions. The
latter split into 2,754 on selector 0, 285 on 2, 463 on 4, 930 on 6
and 2,472 direct calls. Controlled inputs exercise the remaining selectors.
The test pairs each display with its latest upload and the last command
return before that upload. The 167 detailed checks use displays 260–303,
360–400, 710–740, 761–796 and 833–847. Each checks the occupied range,
the hidden tail and the slot fields. For 22 of these displays the tests
also execute each CPU writer and the original CX4 program, including
both interruptions below. The other displays use the separate ordered
geometry model. In this run all 848 low-WRAM checkpoints matched the
existing reference. At the 39 shared pictures the PNG files and all
five available domain hashes matched the earlier full-speed run. The
private log contained one Waterbox hash warning and two X11 BadMatch
warnings.

- The later encounter gives the same tie on display 725 at (242,70).
  $1358 wins over $1398 again, now in slots 62 and 65. The body wins in
  slot 57 at (245,69). The earlier occupants moved both examples by
  fifteen entries.
- [The two interruptions](p02-frost-list-interrupts.md) distinguish
  a trigger from an upload. Visit 733 already reached $03:8DEC before
  the NMI. The $03:8DF0 hook runs on 734 after the vector. The display
  still uses visit 732, and visit 733 first appears on 735.
- At 778 the vector interrupted queue iteration before the command.
  Display 778 retains the OAM from visit 776. Visit 777 triggers and returns during
  778, then reaches the display on 779. A simple one-frame shift loses
  both cases.

## Reproduction

Use a private path outside Git and the same original ROM and CX4
revision as [the movie audit](../../../tools/parity/linux_movie_audit.py).
Set `XSHARP_TEST_ROM_X3`, `XSHARP_TEST_X3_CAPTURES` as for the
[scene reader](../../../tools/parity/native_x3_catfish_scenes.py),
and `XSHARP_TEST_X3_OBJECTS` to a new absolute private directory.
The [observer](../../../tools/parity/linux_x3_object_order.py) requires
the Linux audit dependencies including Pillow. Run from the research root.

```sh
python -B tools/parity/linux_x3_object_order.py "$XSHARP_TEST_X3_OBJECTS" \
  "$EMULATOR" "$MOVIES/Frost Shield.bk2" "$XSHARP_TEST_ROM_X3" "$CX4"
python -B -m unittest discover -s tools/parity -p 'test_native_obj_order.py' -v
python -B -m unittest discover -s tools/parity -p 'test_x3_object_order.py' -v
```

The [X3 checks](../../../tools/parity/test_x3_object_order.py) use
[the original queue and component writers](../../../tools/parity/native_x3_object_order.py).
All snapshots and measured colors other than the selected comparisons stay
private. This is a bounded display comparison, with no whole-movie parity claim.
