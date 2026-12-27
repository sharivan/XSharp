# X1 Spark Mandrill dash geometry

The temporary pointer for the running punch is $86:CFD1. Its terrain fields start five bytes later at $86:CFD6. The first wall sample on the leftward dash exposes the distinction before it affects movement. Each comparison covers 49 visits.

| Direction | Shape | First probe ROM / XSharp | First position difference | Impact visit and X in ROM | Impact visit and X in XSharp | Unequal rows |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| left | Collider | (7580, 926) / (7587, 902) | 470 | 470 at 7488 | 471 at 7481 | 45 |
| left | Observed fields | (7580, 926) / (7580, 926) | – | 470 at 7488 | 470 at 7488 | 0 |
| right | Collider | (7556, 926) / (7549, 902) | 461 | 461 at 7615 | 463 at 7622 | 45 |
| right | Observed fields | (7556, 926) / (7556, 926) | – | 461 at 7615 | 461 at 7615 | 0 |
| tie | Collider | none / none | – | 460 at 7632 | 460 at 7632 | 0 |
| tie | Observed fields | none / none | – | 460 at 7632 | 460 at 7632 | 0 |

## What the CPU reads

At $88:A0D6 the body moves four pixels. $88:A0DF stores $CFD1 at slot +$20. The terrain call at $88:A0E3 uses offsets +5 through +9. The resulting center is (−24, −4), with half-extents (24, 7) and corner inset 3. The facing bit mirrors the horizontal center. When the first side sample misses, Y offsets −8 and 0 follow −4. See the [actor](../native-code/x1/x1-shared-88a068.md) and [terrain receipts](../native-x1-terrain-boxes/README.md).

For the first leftward stride on visit 434, the body reaches (7628, 930.5). The side column is 7580. The original points lie at Y 926, 922 and 930. At 470 the attempted X is 7484 and the first sample at (7436, 926) hits material $3B. The terrain routine restores X to 7488 before the fist test. At $88:A104 the descriptor changes to $CFD6. Its first four bytes now describe the contact rectangle. The wall response starts a 30-visit shake.

## Managed comparison

Mandrill.IMandrillFrame.Sweep passes MandrillContact.Collider to MandrillContact.Resolve. In the reviewed code the DashRun case uses (−29, −28, 12, 15, 0). X1MandrillAtlasTests.ContactAndWeaponRowsMatchTheSource compares this tuple directly with $86:CFD1. That check can pass even when the wall probe uses different bytes. The diagnostic changes only the tuple passed to Resolve and retains the controller, material function and script.

The .NET 9 fixture starts SparkMandrillControl at the first dash and calls its Advance method. It uses NativeSpriteAnimation with MandrillAtlas.Read and calls the production Collider and Resolve methods for the moving visits. It supplies the projected candidate X, previous center and sweep result through the public input structure. The controller owns the committed motion, timer, wall response, shake request and fist request. This isolates those calls from the entity scheduler, damage handling, rendering and camera displacement.

## Room and controls

The ROM fixture runs the original stage 06 entrance from a placed actor through visit 429. It keeps the player contact gate closed. The ordinary leftward case starts at X 7632 with target 7576. The artificial rightward case moves the actor to 7504 before visit 430 and sets the target to 7560. The tie keeps both at 7632, so the first forward test blocks the stride. The starting Y is 930.5 with upward velocity −1728 subpixels per visit. The fixture checks all 85 cells in the comparison window using the original $84:90A0 lookup.

The two CSV files share the header in native.csv. Absolute X and Y are subpixels with 256 per pixel. Probe positions are integer pixels. A zero probe count excludes the initial dash gate and means no stride sweep ran. The recorded interval ends before recovery and the next action. Set XSHARP_TEST_ROM_X1 to replay the native cases. A fresh comparison needs .NET 9.

~~~sh
python -B tools/parity/native_mandrill_dash.py
python -B tools/parity/native_mandrill_dash.py --compare-managed
python -B -m unittest discover -s tools/parity -p 'test*mandrill*py'
~~~
