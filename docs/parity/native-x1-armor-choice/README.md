# X1 Intro Vile, jump direction and stun priority

USA v1.0 `449a00631208fbcc8d58209e66d0d488674b7fb1`. The [measurements](comparison.json) record the selected managed observations, paired differences and SHA-256 hashes of the tracked inputs. Each row uses integer subpixels with 256 per pixel, right-positive X, down-positive Y and up-positive vertical speed. Visits are CPU updates without any frame-rate assumption.

## Jump after the punch

The release position, fractions, upward speed and RNG seed 5920 come from the opening [observation](../x1-intro/encounter-opening.csv). Both runs use HP 16, no body contact and no incoming weapons. The fixed player X tests opposite facings at a gap of 39. Each update advances the shared RNG before running the action. The ROM uses stage 00 foreground data. An independent test queries the terrain on the entire sampled platform for the managed terrain callback.

The ROM starts dash on visit 1, selects punch on 4, starts its attack sequence on 20 and returns to decision on 45. The near choice on 46 sets actor +$10 bit 7 and action $0A. At $83:D1F9, 16-bit BIT +$0F reads that flag from the adjacent byte. The negative case negates the retained horizontal velocity before integration, then clears the flag. Compare IntroArmorCombat.Advance case 10 and the selector in [x1-shared-83d0da](../native-code/x1/x1-shared-83d0da.md).

| Player X | Matched visits | First differing visit | ROM vx | Managed vx | End X gap in pixels |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 7451 | 46 | 47 | 1024 | -1024 | 16 |
| 7529 | 46 | 47 | -1024 | 1024 | 16 |

## Stun completion on a firing visit

The recorded first shot is aimed on visit 693. Two controls move its starting X left while keeping the angle, speed, targets and initial seed. The ROM uses the standing rectangle and the visible shot flag. Stop at $84:9D07 after geometric overlap. The managed probe uses IntroStunMotion.Touches. Before 739 the vertical gap alone excludes contact. These three impact times agree in this sample. See the wider [contact sweep](../native-player-contacts/README.md) for differences on other edges.

The second probe starts from the recorded state at 739. It assumes an eligible, accepted stun on the overlap visit and a leftward recoil. The CPU player pass at $81:813C and terrain pass at $81:9D5D produce the ready bit, then $81:8ED9 sets player +$7E bit 7 before the actor update on the 31st visit after impact. IntroCaptureMotion.Advance supplies the managed condition. The two altered launches are sensitivity tests. They have no recorded controller route. No branch crosses the excluded device access.

| First shot offset | ROM hit | Managed hit | First different visit | ROM state | Managed state | Differences |
| ---: | ---: | ---: | ---: | --- | --- | ---: |
| 0 | 781 | 781 | none | — | — | 0 |
| -40 | 761 | 761 | 792 | 04/00 | 1A/00 | 2 |
| -38 | 762 | 762 | none | — | — | 0 |

At 792 the native retreat calls $83:D725, sets $04/00 at $83:D41C and returns through $83:86F1. The $83:D755 ready check occurs on the next decision. Both sides issue the second shot. On the −40 control, readiness coincides with that firing exit. Review the final phase filter in IntroArmorCombat.Advance and the separate IntroArmorEncounter.AdvanceCombat caller. The following visit includes the second shot's aim draw before the action. A skipped decision also changes the RNG stream.

## Isolated decision controls

The separate dispatch matrix has 192 rows, including 21 differing rows. It supplies readiness directly at action $04 for distances 31, 32, 159 and 160, HP 3 or 4 and twelve seeds spanning the selection branches. This exercises the late capture test even when the provisional result is jump $0A or retreat $18. The matrix measures the callable contract. It does not establish how often each combination occurs during gameplay.

## Reproduction

Run `python -B tools/parity/native_x1_armor_choice.py` with the configured X1 image. The default reruns the native probes and compares them with the recorded managed states. Add `--compare-managed` to run a fresh .NET 9 fixture in a private build of the tracked C# sources and enemy metadata. Use `--compare-managed --write` after reviewing changes to the inputs, interpretation and tests.

The recorded checkout uses the three-argument overlap method. When running against the four-argument method, the fixture follows the managed intro regression. The first shot launches at 692, is aimed at 693 and first moves at 694. The previous visibility flag becomes true on 695. The three candidate impacts are much later.
