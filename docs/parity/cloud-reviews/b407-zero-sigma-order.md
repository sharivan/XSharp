# B407. Zero covers Sigma's hand during the first speech in X2

Zero wins all 130 common opaque points in the two-actor comparison.
Swapping only the two pending list words puts Sigma in front at all
130 points. This holds for both paths and every observed mouth pose.
During the reunion's second speech there are **no** common opaque
points. The hand is a piece of the projection, with no independent
actor or separate priority field in this path.

## From the actor lists to OBJ slots

The controlled room has camera (3584,272). Zero at `$0D18`, ID `$68`,
stands at (3760,441) and Sigma at `$1318`, ID/subtype `$2E/08`,
stands at (3784,431). Actor fields `+$05/08` are integer X/Y.
Zero uses group `$3A`, bias `$80`, attributes `$2B` on the duel path
and `$2D` with all parts. Sigma uses group `$94`, bias zero and
attributes `$29`. Both have map priority 2. The actor list selector
at `+$12` orders them. The palette bits in `+$11` do not break the tie.
For the second speech Zero stands at (3698,442) with attributes `$6B`.

The selected steps below use headerless X2 USA ROM offsets. Widths
are accumulator/index bits. The object handlers use the actor as D.
The packer uses D = 0 and X for the actor. It consumes the count bytes
and list words in low WRAM. The linked [projection](../native-code/x2/x2-pool-fa37-2e.md)
and [packer](../native-code/x2/x2-service-00d25a.md) document the full dispatch.

| SNES | ROM | M/X | Instruction | Effect |
|---|---|---|---|---|
| `29:BB3B` | `14BB3B` | 8/8 | `LDA #$02` | Select list 02 for Zero. |
| `29:BB3D` | `14BB3D` | 8/8 | `STA $12` | Store the submission selector at D+$12. |
| `2A:E8CF` | `1568CF` | 8/8 | `LDA $7F829B` | Read Sigma's resource bias, stored at D+$18. |
| `2A:E8D5` | `1568D5` | 8/8 | `LDA $7F839B` | Read Sigma's attributes. |
| `2A:E8D9` | `1568D9` | 8/8 | `STA $11` | Store the flags, including map priority. |
| `2A:E8DB` | `1568DB` | 8/8 | `LDA #$04` | Select list 04 for the projection. |
| `2A:E8DD` | `1568DD` | 8/8 | `STA $12` | Keep that selector separate from the attributes. |
| `00:D3A8` | `0053A8` | 8/16 | `LDX $0780,Y` | With cursor below $EA, fetch the actor from list 02. |
| `00:D3AB` | `0053AB` | 8/16 | `JSR $D42A` | Append Zero's packet. |
| `00:D4A3` | `0054A3` | 8/16 | `JSR $D42A` | Append the player if +$0E is nonzero. |
| `00:D3C0` | `0053C0` | 8/16 | `LDX $07C0,Y` | With cursor below $EB, fetch the actor from list 04. |
| `00:D3C3` | `0053C3` | 8/16 | `JSR $D42A` | Append Sigma's packet. |

## Controlled CPU and CX4 comparison

The fortress fixture starts the player on tick 4, acknowledges the
loader after the actor scan and uses the separate Start-held text
worker. Ticks are actor visits in that fixture. The first window
runs from 384 through the release at 695. Task `$31` starts on 475
and takes 171 text steps. The second window runs from 895 through
the release at 1320, with task `$32` starting on 986 for 285 steps.
The projection slot is free on 735 in the duel and 1360 in the reunion.

All 1050 window samples have `$0780=$0D18` and `$07C0=$1318`.
Each distinct combination of origin, attributes, group, frame
and bias for Zero, X and Sigma runs the CPU packer and resident
CX4 program twice. The second run changes the pointer words to
`$1318` and `$0D18` with the same counts and actor records.
Ranges are inclusive OAM slot numbers in decimal. Poses are the
low seven bits of `+$17` in hex. The sample column gives the
two original slots at screen (184,154), Zero first.

| Parts | Speech | Zero/Sigma pose | Visits | Zero, X, Sigma | Common points | Sample slots | Control Sigma, X, Zero |
|---|---|---|---:|---|---:|---|---|
| 0 | 1 | 00/00 | 182 | 16–34, 35–42, 43–74 | 130 | 16 vs 59 | 16–47, 48–55, 56–74 |
| 0 | 1 | 00/08 | 120 | 16–34, 35–42, 43–75 | 130 | 16 vs 62 | 16–48, 49–56, 57–75 |
| 0 | 1 | 01/00 | 5 | 16–35, 36–43, 44–75 | 130 | 17 vs 60 | 16–47, 48–55, 56–75 |
| 0 | 1 | 01/08 | 5 | 16–35, 36–43, 44–76 | 130 | 17 vs 63 | 16–48, 49–56, 57–76 |
| 7 | 1 | 00/00 | 182 | 16–34, 35–42, 43–74 | 130 | 16 vs 59 | 16–47, 48–55, 56–74 |
| 7 | 1 | 00/08 | 120 | 16–34, 35–42, 43–75 | 130 | 16 vs 62 | 16–48, 49–56, 57–75 |
| 7 | 1 | 01/00 | 5 | 16–35, 36–43, 44–75 | 130 | 17 vs 60 | 16–47, 48–55, 56–75 |
| 7 | 1 | 01/08 | 5 | 16–35, 36–43, 44–76 | 130 | 17 vs 63 | 16–48, 49–56, 57–76 |
| 7 | 2 | 00/00 | 269 | 16–34, 35–42, 43–74 | 0 | – | 16–47, 48–55, 56–74 |
| 7 | 2 | 00/08 | 149 | 16–34, 35–42, 43–75 | 0 | – | 16–48, 49–56, 57–75 |
| 7 | 2 | 02/00 | 8 | 16–35, 36–43, 44–75 | 0 | – | 16–47, 48–55, 56–75 |

The common area fits inside x = 178–189 and y = 154–190.
At (184,154) with both poses zero, slot 16, piece 0 of Zero,
has palette index 223 or 239. Sigma's slot 59, piece 16,
has index 198. In the reversed control Sigma's slot 32 covers
Zero's slot 56. X's pieces miss every common point. The three
actors together stay within 32 objects and 34 tile columns per
scanline even before horizontal clipping.

The stage 5, variant 4 loader at `$2A:B8D6` supplies resources
`$85/$9B/$39`. The probe runs the workers and applies their
transfers in publication order. In byte-addressed VRAM the final
`$F000–FFFF` range comes from `$39`, overwriting the tail of
`$9B`. Only bytes covered by the transfers can supply candidate
pixels. The sorted common points have these SHA-256 values for
one byte each of x, y, Zero index and Sigma index.

* Duel `86d2f187a79275294c03e6cbfca6af6ab0b4e1aaa1106e9f31b19d26de3e8ce8`
* All parts `1dbf4ffa69aec5fb96bda5e007f738b4809cefb3211fb39202b78d8b17105d61`

## Engine handoff

At `12d90e3ea87b48a14846a9298e24379a6834dbf2` the X2 versions of
`X2FinalZero` and `X2FinalProjection` inherit the default null
`OriginalObjectQueue` for this game. `Sprite.ObjectDrawGroup`
already maps selectors 2 and 4 to groups 2 and 4 around the
player in group 3. `X2FinalProjection.ControllerPriority` orders
its updates. Check the drawing groups separately at insertion,
including the palette change on the reunion path.

This result concerns the two OBJ owners. It assumes the ordinary
low-slot winner, with the initial 16 HUD entries reserved. It does
not measure their pixels, background occlusion, a full NMI or
the final XSharp display. Only the X2 USA scene is exercised.

From `tools/parity` set `XSHARP_TEST_ROM_X2` to the private
headerless ROM and run `python -B -m unittest test_x2_final_projection`.
Regenerate with `python -B native_x2_final_projection.py --write`.
