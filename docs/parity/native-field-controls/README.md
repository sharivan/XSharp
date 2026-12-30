# Replaying the managed field controls

The [optional tests](../../../tools/parity/test_native_field_managed.py)
exercise isolated XSharp routines for A15, A16, A17, B72, B85 and B89.
They compare against reference revision
`999a448e642383ac27becbd99b747a622864db12`.

## Reproduction

Use the .NET 9 SDK, Python with the parity tools' dependencies and an
existing Release build of `XSharp.Tests` at the reference revision.
The test directory must contain its dependency assemblies and portable
PDBs. The local research checkout must include the reference Git object
and the same stage 07 level package. If the reference source tree is in
`XSHARP_REFERENCE`, run this from the research checkout.

```sh
export XSHARP_TEST_CLOCK_BUILD="$XSHARP_REFERENCE/XSharp.Tests/bin/Release/net9.0"
python tools/parity/test_native_field_managed.py
```

Alternatively, set `XSHARP_TEST_CLOCK_BUILD` directly to the build
directory. Without that variable the four tests skip. No ROM path,
device, network service or recording is required.

[The shared runner](../../../tools/parity/managed_clock_control.py)
builds just the C# control in a temporary directory, with package feeds
cleared and audio disabled. The [symbol check](../../../tools/parity/managed_field_symbols.py)
compares the reference source bytes with the corresponding document
hashes in the portable symbols.
It checks the symbol identifiers against their assemblies and the
stage package against its reference copy. These checks cover the
listed dependencies. They do not attest every file in the build.

## Expected results

* **A15, airport glass.** With the collapse in progress and two map
  ticks remaining, pair seven corresponds to call 48 and pair eight
  to 54. In both cases both endpoints still accept a pellet. Their HP
  goes from two to one before the map call. In the [CPU checks](../../../tools/parity/test_x1_airport_glass.py)
  both retire from weapon contact on 48. The last map pair is on 55.
* **A16, falling platforms.** Integer center equality selects the
  underside in the managed routine. At player Y 284 it leaves Y 284.
  The [CPU correction](../../../tools/parity/test_x1_airport_rearm.py)
  gives 276. During takeoff the managed upward rate of −1299/256
  suppresses the one-pixel carry, while the previous rider latch still
  produces that carry in the original.
* **A17 and B72, boarding.** Run the actor alone, then include the held
  player and the camera with the prior limits either unset or explicitly
  5584 and 6400. The camera reaches its new right limit and clips the
  lower entrance on 33. Starting instead at visit 17 with the measured
  first effective limits matches the [native clip](../../../tools/parity/test_x1_boarding_camera.py)
  on 77, 78 and 79. The managed ride finishes at Y 208 in all cases,
  one pixel below the original.
* **B85 and B89, Ostrich.** The stage 07 selector-two mask is $42.
  The 32 [row controls](../native-ostrich-transfer/README.md) combine
  two layers, two object bindings, reused or separate banks and four
  prior selectors. They leave 40, 40, 70 or 80 differences respectively.
  Replacing all eight lower rows eliminates the differences.

The airport fixture uses the X1Strict profile and an in-memory scene.
For the two callbacks that require an unavailable presentation program,
the control checks the exact missing dependency, declaring type, method
and line. The accepted boundaries are `X1AirportGlass.OnTakeDamagePost`
line 134 and `X1FallingPlatform.OnThink` line 99. Every other exception
fails the check. No result after those reads is inferred. The boarding
and palette routines run to completion. These isolated controls do not
measure a complete gameplay update or displayed output.
