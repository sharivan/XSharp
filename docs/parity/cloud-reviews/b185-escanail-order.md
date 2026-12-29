# R37 / B185 · X stands in front of Escanail on either wall

At rest X wins all **299** common opaque points in the unarmored
control. On the right wall at screen (192,80), X piece 0 occupies
OAM 16 with color index 159. Head piece 4 occupies OAM 28 with
index 200. On the opposite wall (63,80) has the same pair.
Both entries have OBJ priority 2. The fixed player group precedes
queue 6 through boarding, travel and departure.

## X3 USA inputs

Use stage $0B, graphics set 5, resource 6, actor $09 at $0D18.
The event indices below count all event kinds from zero. Fix
the camera to (3840, actor Y − 116). Reserve the first 16 OAM
entries and exclude unrelated actors.

| Wall | Events | X | Y in event order | Parameter |
| --- | --- | ---: | --- | --- |
| Left | 61, 62, 63 | 3888 | 544, 736, 1056 | $40 |
| Right | 75, 76 | 4048 | 864, 1328 | $00 |

The [actor listing](../native-code/x3/x3-actor-escanail.md) starts at
$05:B7AC (file $02B7AC) via $00:DCC0. With both widths eight,
$05:B7C4 stores queue 6 in +$12. $05:B7CE merges the facing bits
into +$11. The resource attribute $29 becomes $69 on the left.
The priority bits stay the same.

Launch at $04:A407 and step the weapon walker at $00:DB9F. Use
the first active rectangle against a centered receiver on events
62 and 75. The [first-contact control](b180-buster-contact.md)
supplies the launcher. Each row starts with 63 HP and an intact shell.

| Request | ID | Age | Box | Tagged HP after $04:CF0E | Shell lost |
| --- | --- | ---: | --- | --- | --- |
| $00 | $00 | 0 | $B7FB | $BC | No |
| $02 | $01 | 1 | $B7FF | $BA | No |
| $08 | $03 | 1 | $B867 | $B6 | Yes |

The ordinary turn reaches $05:B864 → $04:CB74 after the opportunity
for platform contact. At $05:B96A the eight-bit CMP #$38 and BMI
check the sign of the wrapped difference. Only $B6 falls through
in these trials. This sets +$35, changes the word at +$20 from
$BCF7 to $BD01 with a 16-bit accumulator and sets receiver +$28 to 1.
The intact turn made no call at $05:B849.

## Contact and order

Copy only the resulting 64-byte exposed actor to the player test.
Start X falling from rest 52 pixels above it and ten pixels toward
the corridor. The projectile and debris do not enter the overlap
counts. Visit zero is the first $00:D957 in this setup. Jump on
visit 23 and keep the button held.

* $05:B837 submits the actor. Check $EC = 1 and $0800 = $0D18.
  $05:B849 → $04:BFAE tests support before patrol. The 16-bit
  TSB at $04:C021 changes actor +$2C from $80 to $81.
* X has support bit $04 at $0A04 (+$2C) on visits 15–23.
  The corresponding bit at $0A03 (+$2B) stays clear. The saved
  bit at +$5E is set on 16–24. $05:B858 → $04:C07F transfers the
  integer displacement while support is present.
* Apply the pose jobs emitted at $0500 by $04:809E → $04:BCA2
  to an in-memory tile buffer. $04:80B2 supplies $22 or $62.
  With mask $0E on events 62 and 75, the
  [fixed pass](../native-code/x3/x3-shared-00da7f.md) puts
  $0B08, $0B28 and $0AE8 ahead of X at $09D8. $03:8F3F
  and $03:8FE9 precede the queue 6 pass at $03:8F1D in execution
  order. $03:8DA0 supplies the CX4 submissions.

| Visit | Action / pose, decimal | X Y minus actor Y | Plain X wins | With mask $0E, winners in fixed order |
| ---: | --- | ---: | ---: | --- |
| 14 | 8 / 27 | −22 | 232 | 85 / 39 / 11 / 97 |
| 15 | 8 / 27 | −18 | 235 | 50 / 70 / 5 / 110 |
| 16 | 10 / 28 | −18 | 237 | 48 / 73 / 10 / 107 |
| 20 | 0 / 0 | −18 | 299 | 35 / 110 / 27 / 130 |
| 23 | 6 / 0 | −18 | 299 | 35 / 110 / 27 / 130 |
| 24 | 6 / 23 | −24 | 214 | 63 / 54 / 54 / 47 |

No enemy piece wins a shared point in these samples. Without a jump
on markers 62 and 75, the first seven downward pixels on visits
119–125 preserve the 18-pixel separation. Poses 4 and 5 leave
280 and 266 common points on 120 and 125. X wins all of them.

Changing only the actor queue to 2 on visit 20 puts it first at
every shared point. The set of points and all priority bits stay
fixed. [R31](b179-carrier-order.md) has the same earlier OAM entry
rule, with two queued actors instead of the fixed player pass here.
Compare the host's submission order before changing a head piece or
an entire group's priority. The report supplies no specific frame
or Y coordinate. The two right markers remain independent controls.
This check does not measure spike contact, background masking,
scanline overflow or the managed renderer.

Run `python -B tools/parity/test_x3_escanail_order.py` with
`XSHARP_TEST_ROM_X3` set to the project revision. The
[test](../../../tools/parity/test_x3_escanail_order.py) keeps
all decoded tiles and object data in memory.
