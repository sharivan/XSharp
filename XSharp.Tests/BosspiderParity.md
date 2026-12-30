# Bosspider milestone

The optional `XSharp.Bosses.X1` module supplies Bosspider battle states and the Petitpider subordinate. X1 object event `0x63` constructs the boss, and the existing boss-door flow starts it. Register `X1BossesModule` before loading the level; the WinForms demo does this explicitly. The former empty core class could never complete introduction/health filling, so room entry left the boss absent and the intro music active. Room entry now uses `OST\X1\05 - Sigma Intro 1.mp3`, then health filling completion switches to `OST\X1\06 - Sigma Boss Battle.mp3`.

Bosspider, Vile (including Ride Armor Vile), Rangda Bangda and D-Rex select these shared tracks through `Boss.UsesSigmaBossMusic`. Both tracks are precached by the common boss base, so they are available without constructing or precaching Jedi Sigma. Ordinary Maverick bosses retain their existing tracks, and Jedi Sigma retains its specialized battle track.

The existing file-specific loop points are preserved: Sigma Intro 1 returns to **8.226 s** at **16.418 s**; Sigma Boss Battle returns to **0.023 s** at **55.348 s**. These values were already defined in `PlaySigmaBossIntroOST` and `PlaySigmaBossBatleOST`; this correction does not claim a new experimental calibration of their sample accuracy. `BossMusicTests` checks track dispatch, loop arguments, shared precaching and stopping for both music groups, plus Jedi Sigma's specialization, without an audio device.

Event `$63` starts on the rightmost lane at (5832,224) in the room beginning at X=5632. Stage group `$9F` supplies 22 complete images from graphics `$97` and palette `$01D8`. The relative table at `$AF:E52D` drives the body, children and connecting spans. Each step consumes a duration, marker flags and an image. The command cursor advances only in the corresponding state handler. The eye is part of the body image.

Run the tests with a .NET SDK that supports `net9.0`.

```powershell
dotnet test XSharp.Tests/XSharp.Tests.csproj
```

The additional source checks use `XSHARP_TEST_ROM_X1` to read a user-supplied headerless Mega Man X USA ROM. They verify SHA-1 `449A00631208FBCC8D58209E66D0D488674B7FB1` before interpreting offsets.

```powershell
$env:XSHARP_TEST_ROM_X1 = 'C:\path\to\Megaman X (USA).sfc'
dotnet test XSharp.Tests/XSharp.Tests.csproj
```

The source checks compare all twelve scripts, signed back branches, lane table `$86:D65C`, Petitpider launch tuples `$86:D664`, connection rows `$86:D692`, speeds `$86:D6A2` and collision boxes `$86:D652`, `$86:D657` and `$86:C3D7`. The live body retains `$D652` at floor contact. Its response switches to damage on the following visit. See [the USA routines](../docs/parity/native-code/x1/x1-bosspider.md) and [the pool and PPU register tests](../tools/parity/test_x1_bosspider.py).

## Update order

The generated tests exercise the movement callbacks through 3,072 descents. The room test enters the door, waits for the health bar and follows a seeded attack through six turns. Update numbers below use the first scan of event `$63` as zero in that fixture.

* The body enters on update 125. Sequence 0 advances every four visits and pauses during the preview. Each of the eight visible spans uses images 12–16, then installs maps `$A6/$A7/$A7/$A8` on update 196. The ninth offscreen row still consumes a draw.
* Movement precedes the marker check. The probe at Y minus 16 trails horizontal travel by eight pixels. A change of axis preserves subpixels and can carry the boss beyond the center of a lane.
* The floor visit selects image 21 at 348. Its marker becomes visible to the handler at 357, when image 17 advances once immediately. Image 18 begins at 366. On 373 the boss closes and retreats, the four maps return to `$A5/0/0/$A5`, and the spans retract in reverse.
* The launch clock stops movement for 32 visits. On the sixteenth, up to four free child positions receive tuples in descending order. On landing the child displays 5, 6, 7, 8, 7 and 6. Its next visit selects walking. The two variants use periods of four and two updates. Entering a climb also advances the new sequence once.
* A lethal hit holds the submitted body image through 40 restricted visits. The release starts the battle music fade. The next 255 visits use the original cue and position draws. A 192-visit center-out light effect uses the two overlapping block moves from `$82:E212/E239`. The body is hidden when the effect switches to full-screen white. Even ticks lower the brightness to zero before the victory callback.

## Imported room regression

```powershell
dotnet run --project tests/XSharp.BosspiderSmoke/XSharp.BosspiderSmoke.csproj
```

This Direct3D 9 probe loads the imported Sigma Fortress I asset without a ROM, skips the route by moving X immediately before the second door, and enters through the real trigger. It checks the registered event, boss appearance in the camera viewport, health filling, released player input, Sigma introduction/battle track selection and loop/stop byte positions, route bounds, descent/open/retreat cycle and deterministic 180-frame full-engine save-state replay with the external boss module. The player is protected during this controlled integration test. It does not establish natural traversal or original-game frame parity.

The automated checks cover the seeded scene, collision probes, command clocks, connected maps, pose restoration, burst cues and the submitted light bands. Full-scene synchronized playback, exact effect allocation under saturation and device-level output still require separate evidence.


## Sprite loading and Petitpider corner regression

The shared D3D9 loader retains the original dimensions and colors of the legacy 203 × 135 PNG. The [sprite palette regression](../docs/render-sprite-palettes.md) keeps its reference palette with the PNG test, separately from the packed object group used by the encounter.

Petitpider's walking controller also relied solely on a center-plus-eight-pixel map probe. The production collision sweep could stop it a pixel before that probe reached the wall, clear VX, and leave it walking in place forever. The controller now also accepts the resolved side contact in its travel direction before entering its existing upward wall-climb path. Eight device-free production entity/world tests first reproduced the stuck `WALKING` state, then verified climbing, upward velocity and eight uninterrupted upward updates in both directions, both speed variants and multiple fractional starting positions. This fixes the engine corner stall without claiming complete original-game Petitpider timing or allocation parity.


The smoke test loads the copied `Assets/Levels/X1/09.xlevel` or a specified imported package. It verifies X1 stage 9 without runtime ROM access and compares the body image as well as position, velocity and state across 180 restored updates. The earlier [asset-backed boss-entry correction](../docs/levels/boss-room-entry.md) documents the room trigger.
