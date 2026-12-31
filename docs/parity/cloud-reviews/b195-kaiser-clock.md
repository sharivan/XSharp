# B195 · Compiled Kaiser controller on the original combat clock

The controller follows the body for **149 consecutive updates**.
Two presentation differences persist on every checked update.
The compiled combat camera returns the two local offset bytes.
On the 256-pixel BG2 page its horizontal value is 128 pixels
away from the SNES scroll. Also, the compiled priority property
for part `$44/02` returns 3 where the SNES command selects 2.

The comparison uses the [displayed opening](b195-kaiser-display.md)
and the [missile experiment](b195-kaiser-redirect.md). The end of
the original branch is the first lethal contact with X. All values
in the host columns come from a private Release build. The test
calls the controller and property getters directly. The Windows
renderer, scene update loop and collision handling remain outside
this comparison.

## Combat movement and display

Supply the admitted room at (1972,2688), positive feedback `$80`
from part 4 and periodic index 1. Set the opening fields to the
Kaiser combat context. Grant the periodic request. No other
projectile or random draw is requested. Compare the low bytes of
`$1EA2/$1EA4` to the host camera and use the full words separately.

For **149 of 149** updates, the action, step, integer X and Y,
both local offset bytes, script cursor, masked image, marker,
remaining duration and periodic index agree. The inactive timer
is 2 in `$0D58+$39` and 0 on the host throughout this window.
The first landing is later. A raw timer comparison would flag
a difference before the move consumes its landing countdown.

| t | Producer | Body X,Y | Host camera | DMA | BG2 H,V | H,V mod 256 |
| ---: | ---: | --- | --- | ---: | --- | --- |
| 1 | 6399 | 1972,2688 | 76,0 | 6400 | 716,-512 | 204,0 |
| 2 | 6400 | 1972,2688 | 76,0 | 6401 | 716,-512 | 204,0 |
| 3 | 6401 | 1972,2687 | 76,1 | 6402 | 716,-511 | 204,1 |
| 67 | 6465 | 1972,2623 | 76,65 | 6466 | 716,-447 | 204,65 |
| 68 | 6466 | 1971,2623 | 77,65 | 6467 | 717,-447 | 205,65 |
| 94 | 6492 | 1945,2623 | 103,65 | 6493 | 743,-447 | 231,65 |
| 134 | 6532 | 1905,2623 | 143,65 | 6533 | 783,-447 | 15,65 |
| 137 | 6535 | 1902,2623 | 146,65 | 6536 | 786,-447 | 18,65 |
| 149 | 6547 | 1890,2623 | 158,65 | 6548 | 798,-447 | 30,65 |

Every producer starts and ends on the same display. The following
DMA carries its shadow words `$B9/$BB` to `$210F/$2110`. With
foreground (1792,2560), add 896 to the horizontal word and 2560
to the vertical one. The preserved high bytes are `$FF` and `$F4`.
Take modulo 65536 for the register writes. The single-page sample
then wraps horizontally and vertically at 256. The extra scanline
in the pixel lookup is separate from this register comparison.
See [the 65816 camera calculation](b195-kaiser-layers.md) for
`$05:9A6E`, `$00:E28E` and `$7E:20D2`.

The native packer `$03:8F70` sees queue 6 and OBJ palette 4 for
the owner and three links in order 4, 0, 2. Their priorities are
3, 3, 3, 2 on all 149 lists. The four compiled getters return
3, 3, 3, 3. At `8a7af9301` check `DopplerSigmaHull.UpdatePosition`,
which positions the two repeats using `BackgroundCameraPosition`,
and `DopplerSigmaPart.OriginalObjectPriority`. The offset arithmetic
explains the horizontal difference at this camera. Other rooms
and cameras need their own scroll modes.

## Keep the two clocks separate

Using `$09CC=162` at the boundary gives one request on t94,
`$2C/06` with index 1. Changing only the starting clock to 59,
as in the [isolated opening](b195-doppler-final.md), moves the
request to t69. Only the periodic index among the sampled fields
changes, on t69–93. Both host branches are checked through t190.
The other 41 updates after t149 are a host comparison only.

The compiled aim and velocity helpers also accept the three
observed or controlled target positions at the turn (1812,2583).
The native bank stores signed 8.8 components. Managed
`FixedSingle.RawValue` uses 16.16 and the opposite vertical sign.

| Target X,Y | Angle | Native entry | Native VX,VY | Host raw VX,VY |
| --- | ---: | --- | --- | --- |
| 1824,2652 | 15 | `$06:E1CA` | 124,-496 | 31744,126976 |
| 1814,2735 | 16 | `$06:E1CE` | 0,-512 | 0,131072 |
| 1813,2702 | 16 | `$06:E1CE` | 0,-512 | 0,131072 |

Aiming down the same vertical line fits both later approaches.
These component checks leave terrain contact and projectile
retirement in the complete engine to a separate replay.

## Defeat schedule from the compiled owner

Read the actual `X3Defeat` property for each form. The visited
indices below are relative to the respective lethal hit. Each
schedule gives 43 burst requests at equal relative ages, including
the first 13 checked against `test_x3_b52_sigma.py`. World slot
availability and held pictures can change the observed result.

| Form | Worker | Palette | Hide | Worker done | Exit |
| --- | ---: | ---: | ---: | ---: | ---: |
| Cap | 34 | 95 | 584 | 676 | 677 |
| Kaiser | 93 | 154 | 643 | 735 | 673 |

Kaiser uses the 30-visit exit delay from hide, before the general
worker completion. Compare that delay with `$05:9E10` and the
separate 30-count interval at `$05:9E3F`. This table is a prediction
for the defeat sequence. X1 and X2 have no counterpart to this room.

## Reproduction

Use `XSHARP_TEST_ROM_X3` with the USA image, SHA-1
`B226F7EC59283B05C1E276E2F433893F45027CAC`, the private opening
pair, .NET 9 and the trusted test build from `ce0f310a6cdcdf87e155493f6df2f85840e8997f`.

```sh
python -B tools/parity/managed_x3_kaiser_clock.py --base PRIVATE --directory BUILD
```

Add `--write` to regenerate. Use `XSHARP_TEST_KAISER_LIVE` and
`XSHARP_TEST_X3_KAISER_BUILD` for the private tests. Portable
PDBs must match the three assemblies and all 14 source
documents. The source comparison against `8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b`
checks 13 identical documents. The earlier build calls
`NativeAim32.Select` directly. In the target `BlastHornetControl`
forwards to `X3BossProjectiles`. The selector expression, octants
and velocity computation are checked across that move. Only the
earlier build was executed.
