# B420–B423 and B425. X3 final hatch, approach and music

## B420 and B421. Left edge with a charged buster

The controls place X at (1894, 2789) before contact. Camera X is 1792.
On the upper screen he is at (102, 176), with the foot at Y 192.
`test_x3_sigma_hatch_review` in `tools/parity` runs the USA CPU using
the B194 scene setup. The second visit starts the lift.

| Visit | Action | Image | World Y | Observation |
| ---: | --- | ---: | ---: | --- |
| 2–149 | `$18` | 23 | 2736 from 67 | The incoming cell survives closure |
| 150 | `$1E` | 27 | 2735 | The new floor resolves one pixel of penetration |
| 151 | `$1E` | 0 | 2735 | Grounded |
| 152 | `$66` | 0 | 2735 | Walk request |
| 153–178 | `$66` | 3–12 | 2735 | Hold lengths 2, 2, 3, 3, 3, 2, 2, 3, 3, 3 |
| 179 | `$66` | 0 | 2735 | X 1857, facing right |

`DopplerHatchApproachTests` runs package 13 with both slot policies.
It equips the four armor parts, charges for 126 visits, jumps for nine
and places the moving player at the same left edge. This later jump
starts in image 25. Before the fix the player changed to Stand on the
second visit, changed image again during closure and remained at Y 2736
on visits 150–151 with input released. The scripted walk updated the
animation index without the corresponding armor movement clock. This
reproduced the handoff defects. The exact alternating pair of frames
in the reported Windows session is still unverified.

The lift now keeps the incoming pose. Its first support visit resolves
the patch and the next hands input directly to the waiting actor.
The package checks continued charge at contact, the arm pose on the
original-slot route, the walk indices under opposing direction and jump
input, the right-facing idle during dialogue, and release at combat.
The body and shield draw order in B424 is a separate check.

## B422, B423 and B425. Command ownership

The independent CPU control uses the original central hatch placement.
It records the registers at `$00:856D`, `$00:84BC` and `$01:802B`.
The two openings use the existing B195 scheduler grants. Each row below
uses local visits within the specified procedure.

| Procedure | Visit | Caller | Command |
| --- | ---: | --- | --- |
| Hatch | 1 | `$01:DD73`, `$01:DD79`, `$01:DD7F` | `F6/01`, `F1/01`, cue `36` |
| Hatch | 66 | `$01:DE12` | cue `37` |
| Hatch | 148 | `$05:93E0` | `F6/01` again |
| First opening | 566 | `$05:9513` | `2D` |
| First defeat | 0, 34 | `$05:956B`, `$3F:E1ED` | `F6/01`, `F6/03` |
| Kaiser opening | 827 | `$05:9B48` | `2E` |
| Kaiser defeat | 0, 1, 93 | `$05:9B97`, `$05:9DC2`, `$3F:E1ED` | `F6/01`, `F1/02`, `F6/03` |
| Kaiser defeat | 673 | `$05:9E32` | `1B`, 30 visits before message `1F` |

Previously the package retained the stage track and omitted the first
battle request. The hatch and the admitted boss now share the current
fade. Transferring the owner keeps the accumulator intact. A replacement
track disarms that fade. Both lethal responses start the earlier fade
and accept the corresponding theme names. The common worker then leaves
the existing rate in force. The first attempt to resume at the message
failed the visit-673 assertion, so the restoration runs at the end of
the preceding delay. Custom levels keep their own stage music selection.

The package control mounts in-memory schema-3 entries with single-byte
identifiers and the silent decoder. It verifies the actual selection,
gain and running state on channel 3 with OST enabled and tests the
independent effect channel. This checks command routing without relying
on the affected installation's private files. Waveform and live timing
remain outside this test. See [B429](b429-sigma-retry-messages.md) for
the retry-message controls.

## Reproduction

With `XSHARP_TEST_ROM_X3` set, run in `tools/parity`

```sh
python -B -m unittest -v test_x3_sigma_hatch_review test_x3_doppler_hatch \
    test_x3_doppler_final test_x3_sigma_opening test_x3_sigma_defeat \
    test_x3_boss_defeat test_x3_beetle_door test_x3_doppler_retry test_x3_sigma_retry_messages
```

Use the Release package test setup from the repository root

```sh
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter \
    'FullyQualifiedName~DopplerHatch|FullyQualifiedName~DopplerSigmaStageTests'
```
