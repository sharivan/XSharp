# Tunnel Rhino update timing

The supplied X3 image has SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
This review covers event $55 and the animation clock shared with projectile $26.
It supplements the [isolated control review](../X3-TunnelRhino.md).

## Animation

Assembly $25 starts at $3F:B8D8. Each selector points to a sequence of
duration, flags and atlas pose triples. $04:B967 selects the first triple.
The action reads the current flags before $04:B94A decrements the remaining
duration, including on the update that selected a new script. Consequently
the new selector has age 1 at the first update boundary. The actor and
drills can use the resulting pose directly without a second animation clock.

| Selector | First bit 7 age | Bit 6 ages | Next age after last step |
| --- | ---: | --- | --- |
| 0, 8, 9, 10 | 0 | | 255 → 0 |
| 1 | 14 | | Windup changes selector at age 14 |
| 2 | 9 | | 12 → 0 |
| 3 | 6 | | 8 → 0 |
| 4 | 14 | | 20 → 14 |
| 5 | 76 | 32–35 | 83 → 0 |
| 6 | 28 | | 34 → 0 |
| 7 | 56 | 6–9 | 62 → 0 |
| 11 | 76 | | 331 → 76 |
| 12–14 | 6 | | 9 → 0 |
| 15 | 3 | | 6 → 0 |

Selector 1 contains two consecutive marked triples with pose 5. Both
windup branches change scripts on the first marked update. The controller
holds pose 5 if the isolated animation helper advances past this point.
Selector 7 stays selected across the first end marker so the second
volley fires on the next pass. Selector 5 continues from braking into
the spread action.

## Host sampling order

1. $3F:E675 checks the transition and grounding gates. Facing compares X
   with the original placement. Relocation preserves both subpixel bytes.
   $3F:E714 tests the floor only after moving below camera Y + 152.
2. During combat $02:DF64 restores the saved receiver on flash expiry.
   $3F:EB27 and $3F:EBA1 draw from the host only on executed RNG calls.
   Below 12 HP the action choice makes no draws. The subsequent charge
   startup can perform its own draw.
3. $02:D7F3 integrates X alone. $3F:EC7D requests the movement effect
   every fourth global update. The rush at $3F:E97C checks player overlap
   at that attempted position, then probes the wall. A single update can
   request both a carry object and the impact shake. A braking charge
   skips the wall probe unless the volley forced a wall run.
4. $3F:E7A7 checks weapon contact after correction and after changes to
   the receiver. A positive result is applied once. The controller then
   advances the selected animation. Runtime callbacks override injected
   test values and are never stored on the body.

## Audio requests

$3F:E652 issues entry command $5D. When music is enabled, admission requests
$27 and the update releasing the player requests $1A. $3F:E758 requests
$15 on each health increment. Both wall impacts request $49. $3F:EA89
requests $70 even if spread allocation fails. $3F:E8D3 and $3F:E826 use
the panned call for brake $72 and reaction $21. The rush weakness branch
returns before $21. The output list retains action and reaction requests
in order. It carries cue IDs only.

## Verification scope

`X3TunnelRhinoControlTests` covers the animation boundaries, entry and
combat sampling, cue order and RNG consumption. Set `XSHARP_TEST_ROM_X3`
to compare every pose and duration through each first end marker against
the supplied source. These checks do not measure PPU presentation timing,
audio mixing or whole-scene gameplay parity.
