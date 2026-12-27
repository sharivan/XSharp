# Replaying the managed controls against two engine revisions

The same 268 outputs were collected twice per revision with .NET 9.0.321 on Linux. Each pair repeated exactly. Of the 22 studies, 10 changed on the second revision, affecting 104 outputs. One output can contain many visits or several experiments. The revision labels are fixed to this comparison.

| Label | XSharp engine commit | Tracked inputs | Paired CPU counts |
| --- | --- | ---: | --- |
| [historical](historical.json) | [`62966228`](https://github.com/sharivan/XSharp/commit/6296622899fcf110fd7c283d3690fdb74bfbf6eb) | 3396 | [historical-cpu.json](historical-cpu.json) |
| [current](current.json) | [`cd6a24c2`](https://github.com/sharivan/XSharp/commit/cd6a24c2a851480eee2a05b22ff80e66a90ff3db) | 3525 | [current-cpu.json](current-cpu.json) |

## Additional launch and contact controls

All 40 outputs of 5 further studies agreed across the two builds. The [historical](contact-historical.json) and [current](contact-current.json) reports cover stored shots, the wall kick, the shaft, launch angles and the rotor. Both builds can reproduce the same [differences from the SNES](../cloud-reviews/engine-replies.md). The table below counts only the first group of studies.

## Zero, the water gates and the second airborne shot

The [historical](secondary-historical.json) and [current](secondary-current.json) builds differed in 1 of 33 outputs. The same inputs reproduced the [Zero registration](../native-zero-admission/README.md), [wall-slide dust](../native-wall-water/README.md) and [floating Frost Shield](../native-frost-float/README.md) observations. For the [second airborne shot](../native-arm-secondary/README.md) the tunnel reservation retains Y=1428. After the spawn callbacks the launch Y agrees with the original. The tunnel and open launches each remain one visit early. The harness observes the stored origin after the callbacks without advancing the projectile independently.

| Case | CPU visit / Y | Initial reservation Y | Historical visit / Y | Current visit / Y |
| --- | ---: | ---: | ---: | ---: |
| tunnel | 13 / 1430 | 1428 | 12 / 1428 | 12 / 1430 |
| open | 21 / 1382 | 1382 | 20 / 1382 | 20 / 1382 |

The [change list](secondary-changes.json) contains 35 field observations. Each row gives case, local visit, field, historical value and current value. Reapplying the changes to the historical traces recovers the full measured digest. A stored coordinate can be sampled on several visits after one launch.

## Held charge, slot reuse and rewards

The [historical](switch-historical.json) and [current](switch-current.json) receipts cover 46 outputs. This set includes two additional tracked definitions for Bee Blader and its deck in `XSharp.Bosses.X1`. The other reports keep their original source sets. All 6 changed outputs belong to [weapon selection](../native-charge-switch/README.md). Agreement across all recorded fields and visits in that study rose from 3/18 to 9/18. The [change list](switch-changes.json) records 80 individual values from visit zero onward.

Start with the buster (0), hold the first special (2), or switch back from the second special (4). Keep Shot down. Compare the two stored charge levels after visit one. For a switch from the buster, the later build matches when crossing the threshold on this visit. It still clears both stored levels when the input already reached the threshold before the edge.

| Source | Initial count | Original | Historical | Current | Current differing fields |
| ---: | ---: | --- | --- | --- | --- |
| 0 | 139 | 1 / 1 | 0 / 0 | 1 / 1 | — |
| 0 | 140 | 1 / 1 | 0 / 0 | 0 / 0 | first, second |
| 0 | 199 | 2 / 2 | 0 / 0 | 2 / 2 | — |
| 0 | 200 | 2 / 2 | 0 / 0 | 0 / 0 | first, second |
| 2 | 140 | 1 / 1 | 0 / 0 | 1 / 1 | — |
| 2 | 200 | 2 / 2 | 0 / 0 | 2 / 2 | — |
| 4 | 140 | 1 / 1 | 0 / 0 | 1 / 1 | — |
| 4 | 200 | 2 / 2 | 0 / 0 | 2 / 2 | — |

The release classification still agrees in every tested case. Seven other cases differ in the blink state, including switches from the buster at 20 and 49. The unchanged [Bee Blader](../native-bee-capacity/README.md) results still show two distinct capacity limits. The [Serges study](../native-serges-slots/README.md) tests the pool and velocity helpers in isolation. For [X3 rewards](../native-drop-rows/README.md), distinguish rows selected by the measured callers from the synthetic row.

## Actor reservations, delayed outcomes and dialogue

The [historical](scene-historical.json) and [later](scene-current.json) builds each ran 68 .NET tests for 78 outputs. Each group includes two extra Bosses.X1 inputs for the Bee Blader test. The final column counts changes between the two managed builds. Follow the individual studies for the comparison with the SNES. A single output can contain several scenarios.

| Game | Study | Outputs | Changed |
| --- | --- | ---: | ---: |
| X1 | [Bee Blader admission and first rotor request](../native-bee-admission/README.md) | 32 | 0 |
| X1 | [Traffic at a second crossing](../native-traffic-reentry/README.md) | 18 | 0 |
| X2 | [Violen impact fragments](../native-violen-particles/README.md) | 4 | 0 |
| X2 | [Hologram transfer and dialogue](../native-hologram-window/README.md) | 12 | 0 |
| X3 | [Last attacking weapon before a drop](../native-victoroid-drop/README.md) | 1 | 0 |
| X3 | [Gravity Well reactions and release](../native-gravity-reactions/README.md) | 11 | 0 |

For the X2 capsule, the [private replay measurements](../native-hologram-window/movie.md) locate the first busy check on frame 493. The immediate and delayed .NET trials isolate one resource input. They do not reproduce the whole managed scene.

## X3 weapon contacts and Heart Tank timing

The .NET tests produced 22 outputs on each of the [historical](equipment-historical.json) and [later](equipment-current.json) builds. The last column compares the builds. Each linked study compares the individual visits with the CPU tests.

| Study | Outputs | Changed |
| --- | ---: | ---: |
| [Parasitic Bomb search and return](../native-bomb-seek/README.md) | 9 | 0 |
| [Tornado Fang attachment and release](../native-fang-ricochet/README.md) | 8 | 0 |
| [Heart Tank capacity and release](../native-x3-heart-timing/README.md) | 5 | 0 |

## X1 projectile removal and X2 armor release

The .NET tests produced 10 outputs on each of the [historical](motion-historical.json) and [later](motion-current.json) builds. The last column compares the builds. Each linked study compares the individual visits with the CPU tests.

| Study | Outputs | Changed |
| --- | ---: | ---: |
| [X1 Turn Cannon projectile lifetime](../native-turn-cannon-flight/README.md) | 6 | 0 |
| [X2 Pararoid S-38 armor release](../native-chassis-detach/README.md) | 4 | 0 |

## Projectile slots, player damage and contact geometry

The .NET tests produced 41 outputs on each of the [historical](drift-historical.json) and [later](drift-current.json) builds. The last column compares the builds. Each linked study compares the individual visits with the CPU tests.

| Study | Outputs | Changed |
| --- | ---: | ---: |
| [X3 Buffalo grab, escape and contact damage](../native-x3-buffalo-grab/README.md) | 4 | 0 |
| [X2 recovery after a hit at the wall](../native-hurt-window/README.md) | 10 | 0 |
| [X1 Bomb Been projectile reuse](../native-bomb-salvo/README.md) | 10 | 0 |
| [X3 Hyper Charge on the wall](../native-x3-wall-hyper/README.md) | 8 | 0 |
| [X3 rotating arcs and vertical offsets](../native-x3-contact-mirror/README.md) | 9 | 0 |

## Roadway delivery, blade reuse, slowdown and Sigma contacts

The .NET tests produced 40 outputs on each of the [historical](glide-historical.json) and [later](glide-current.json) builds. The last column compares the builds. Each linked study compares the individual visits with the CPU tests.

| Study | Outputs | Changed |
| --- | ---: | ---: |
| [X1 Bomb Been admission order](../native-bomb-slot-order/README.md) | 9 | 0 |
| [X3 Sigma vulnerable intervals](../native-x3-sigma-policy/README.md) | 2 | 0 |
| [X2 Overdrive Ostrich blade reuse](../native-blade-reuse/README.md) | 18 | 0 |
| [X2 Crystal Hunter slowdown and last scanline](../native-crystal-clock/README.md) | 4 | 0 |
| [X1 Road Attacker delivery position](../native-road-carrier-bound/README.md) | 7 | 0 |

## Contact at rectangle boundaries, enemy admission and drill release

The .NET tests produced 22 outputs on each of the [historical](shore-historical.json) and [later](shore-current.json) builds. The last column compares the builds. Each linked study compares the individual visits with the CPU tests.

| Study | Outputs | Changed |
| --- | ---: | ---: |
| [X3 Drill Waying release order](../native-x3-drill-release/README.md) | 4 | 0 |
| [X1 Sea Attacker contact at the descriptor change](../native-sea-attacker-contact/README.md) | 7 | 0 |
| [X1 Batton admission and transformation](../native-batton-opening/README.md) | 8 | 0 |
| [Contact at rectangle edges and corners in X1, X2 and X3](../native-contact-edges/README.md) | 3 | 0 |

## Arena timing and the first Sea Attacker damage request

The .NET tests produced 17 outputs on each of the [historical](tide-historical.json) and [later](tide-current.json) builds. The last column compares the builds. Each linked study compares the individual visits with the CPU tests.

| Study | Outputs | Changed |
| --- | ---: | ---: |
| [X2 Wheel Gator arena and wave clock](../native-gator-wave/README.md) | 8 | 0 |
| [X1 Sea Attacker first damage request](../native-sea-contact-timing/README.md) | 9 | 0 |

## Rematch admission, projectile movement and sunset timing

The .NET tests produced 18 outputs on each of the [historical](dawn-historical.json) and [later](dawn-current.json) builds. The last column compares the builds. Each linked study compares the individual visits with the CPU tests.

| Study | Outputs | Changed |
| --- | ---: | ---: |
| [X3 rematch boss admission](../native-x3-gauntlet/README.md) | 8 | 0 |
| [X2 Wheel Gator projectile surface and lure](../native-gator-surf/README.md) | 6 | 0 |
| [X2 delayed sunset frame selection](../native-sunset-clock/README.md) | 4 | 0 |

## Pararoid choices and barrier order

The .NET tests produced 16 outputs on each of the [historical](brook-historical.json) and [later](brook-current.json) builds. The last column compares the builds. Each linked study compares the individual visits with the CPU tests.

| Study | Outputs | Changed |
| --- | ---: | ---: |
| [X2 Pararoid random choices](../native-pararoid-choice/README.md) | 6 | 0 |
| [X3 barrier and weapon scan order](../native-x3-barrier-order/README.md) | 10 | 0 |

## Mandrill wall impact and Slidame field admission

The .NET tests produced 12 outputs on each of the [historical](vale-historical.json) and [later](vale-current.json) builds. The last column compares the builds. Each linked study compares the individual visits with the CPU tests.

| Study | Outputs | Changed |
| --- | ---: | ---: |
| [X1 Mandrill terrain fields and wall impact](../native-mandrill-dash/README.md) | 6 | 0 |
| [X2 Slidame field count after trail exhaustion](../native-slidame-pressure/README.md) | 6 | 0 |

## Mandrill ceiling checks and Slidame terrain restoration

The .NET tests produced 23 outputs on each of the [historical](glen-historical.json) and [later](glen-current.json) builds. The last column compares the builds. Each linked study compares the individual visits with the CPU tests.

| Study | Outputs | Changed |
| --- | ---: | ---: |
| [X1 Mandrill ceiling stride, release and landing](../native-mandrill-climb/README.md) | 12 | 0 |
| [X2 Slidame closure and restoration order](../native-slidame-exit/README.md) | 11 | 0 |

## Freeze, defeat and capsule contact

The .NET tests produced 36 outputs on each of the [historical](fern-historical.json) and [later](fern-current.json) builds. The last column compares the builds. Each linked study compares the individual visits with the CPU tests.

| Study | Outputs | Changed |
| --- | ---: | ---: |
| [X1 Mandrill leap, frozen descent and the ice hit](../native-mandrill-ice/README.md) | 11 | 0 |
| [X2 Slidame item and fragment draws](../native-slidame-defeat/README.md) | 13 | 0 |
| [X3 capsule admission and delayed contact](../native-x3-capsule-contact/README.md) | 12 | 0 |

## Wall contact, projectile cleanup and equipment timing

The .NET tests produced 36 outputs on each of the [historical](grove-historical.json) and [later](grove-current.json) builds. The last column compares the builds. Each linked study compares the individual visits with the CPU tests.

| Study | Outputs | Changed |
| --- | ---: | ---: |
| [X2 field contact and wall kick](../native-slidame-kick/README.md) | 24 | 0 |
| [X3 Hornet effect and retirement](../native-x3-hornet-cleanup/README.md) | 9 | 0 |
| [X3 equipment opening and one-step Start pulses](../native-x3-pause-clock/README.md) | 3 | 0 |

## Weather admission and Croaker Hopper jump timing

The .NET tests produced 29 outputs on each of the [historical](birch-historical.json) and [later](birch-current.json) builds. The last column compares the builds. Each linked study compares the individual visits with the CPU tests.

| Study | Outputs | Changed |
| --- | ---: | ---: |
| [X2 weather queue and Croaker Hopper spawn](../native-croaker-weather/README.md) | 21 | 0 |
| [X2 Croaker Hopper jump timing](../native-croaker-hop/README.md) | 8 | 0 |

## Landing stun, toss returns and port cleanup

The .NET tests produced 33 outputs on each of the [historical](cedar-historical.json) and [later](cedar-current.json) builds. The last column compares the builds. Each linked study compares the individual visits with the CPU tests.

| Study | Outputs | Changed |
| --- | ---: | ---: |
| [X1 landing stun and delayed admission](../native-mammoth-stun/README.md) | 4 | 0 |
| [X2 companion throw and inclusive return edge](../native-croaker-toss/README.md) | 9 | 0 |
| [X3 port opening, closure and defeat](../native-kurageil-cleanup/README.md) | 20 | 0 |

## Croaker Hopper volley and retreat

The .NET tests produced 15 outputs on each of the [historical](maple-historical.json) and [later](maple-current.json) builds. The last column compares the builds. Each linked study compares the individual visits with the CPU tests.

| Study | Outputs | Changed |
| --- | ---: | ---: |
| [X2 Croaker Hopper projectile reuse](../native-croaker-volley/README.md) | 12 | 0 |
| [X2 Croaker Hopper retreat and child contact](../native-croaker-retreat/README.md) | 3 | 0 |

## Croaker Hopper and automatic weapon contacts

The [historical visits](../native-croaker-hit/README.md) retain the eight outputs of `62966228`. The [callback measurements](../native-croaker-callbacks/README.md) compare the parent `9f2202ec` with `37ae8f91`. Both `cd6a24c2` and `3f93d11e` repeat the later outputs. Use the receipt matching the source checkout.

## Checkpoint delay, light changes and hanger release

The .NET tests produced 83 outputs on each of the [historical](elm-historical.json) and [later](elm-current.json) builds. The last column compares the builds. Each linked study compares the individual visits with the CPU tests.

| Study | Outputs | Changed |
| --- | ---: | ---: |
| [X1 support at the checkpoint delay boundary](../native-spawn-delay/README.md) | 64 | 0 |
| [X2 Sole Solar and the previous light level](../native-solar-light/README.md) | 8 | 0 |
| [X3 Hangerter and ordinary Buster contact](../native-hangerter-contact/README.md) | 11 | 0 |

## Rider contacts and effect allocation

The .NET tests produced 16 outputs on each of the [historical](fir-historical.json) and [later](fir-current.json) builds. The last column compares the builds. Each linked study compares the individual visits with the CPU tests.

| Study | Outputs | Changed |
| --- | ---: | ---: |
| [X2 Sole Solar and rider transport](../native-solar-rider/README.md) | 5 | 0 |
| [X2 Sole Solar and competing effect slots](../native-solar-slots/README.md) | 11 | 0 |

## Strike Chain and motor contacts

Compare [the parent and child measurements](../native-contact-revisions/README.md) with [the original chain contacts](../native-solar-chain/README.md) and [both current motors](../native-x3-current-motors/README.md). All 14 chain and six motor outcomes changed between the historical and later builds. The 18 [Sole Solar flight controls](../native-solar-flight/README.md) retained every recorded field.

## Thunder Slimer and the vertical background transition

The [two X1 controls](../native-slimer-anchor/README.md) require `BackgroundTransition.BandMode` and `MinimumY`. The historical revision `62966228` lacks both members and `X1BackgroundTransitionTests.cs`. The fixture cannot compile there, so that build contributes no sample. Use the matching report with `--check` when selecting a subset for an older build.

The [cd6a24c2](anchor-current.json) and [3f93d11e](anchor-integration.json) reports have distinct source fingerprints. They reproduce both measurements with the same fixture. These two controls are separate from the historical pairs.

## Changes since the historical observations

The historical build reproduced every recorded output. The armor fixture adapts the visibility argument of `Touches` to the two signatures. Its results stayed equal. For Pararoid defeat both builds prepare a device-free drop sheet. The recorded observations and the [original engine handoff](../cloud-reviews/engine-findings.md) are preserved.

| Original controls | Outputs | Changed |
| --- | ---: | ---: |
| [x1 armor choice](../native-x1-armor-choice/README.md) | 1 | 0 |
| [door geometry](../native-door-geometry/README.md) | 1 | 0 |
| [x1 platform comparison](../native-x1-platforms/README.md) | 1 | 0 |
| [x1 effect comparison](../native-x1-effects/README.md) | 5 | 0 |
| [boss scatter](../native-boss-scatter/README.md) | 12 | 5 |
| [crab waterline](../native-crab-waterline/README.md) | 6 | 0 |
| [event gates](../native-event-gates/README.md) | 8 | 5 |
| [frog swim](../native-frog-swim/README.md) | 22 | 21 |
| [ice handoff](../native-ice-handoff/README.md) | 4 | 4 |
| [kangaroo inputs](../native-kangaroo-inputs/README.md) | 27 | 22 |
| [officer retreat](../native-officer-retreat/README.md) | 2 | 2 |
| [pararoid surfaces](../native-pararoid-surfaces/README.md) | 8 | 8 |
| [rideroid contact](../native-rideroid-contact/README.md) | 2 | 0 |
| [searchlight bounds](../native-searchlight-bounds/README.md) | 2 | 2 |
| [spike profiles](../native-spike-profiles/README.md) | 52 | 26 |
| [triad clock](../native-triad-clock/README.md) | 4 | 0 |
| [wire handoff](../native-wire-handoff/README.md) | 3 | 0 |
| [snail slide](../native-snail-slide/README.md) | 4 | 0 |
| [surface jump](../native-surface-jump/README.md) | 69 | 9 |
| [crawfish capture](../native-crawfish-capture/README.md) | 9 | 0 |
| [wall admission](../native-wall-admission/README.md) | 2 | 0 |
| [floor gun](../native-floor-gun/README.md) | 24 | 0 |

An output is changed if any measured value or type differs. `firstChanges` gives one path per changed output, in depth-first order with sorted object keys and zero-based array indices. Use each study's schema to identify the visit. An unchanged result can reproduce an earlier discrepancy.

## Agreement with the 65C816 controls

Each fraction counts matches for the fields listed. The paired files also hash all fields from the study's original `analyze` function. Rows overlap and use different denominators. These are isolated CPU controls, with no claim about full scenes.

| Study | Fields or event | Historical | Current |
| --- | --- | ---: | ---: |
| boss scatter | smoke and draws by visit | 7/12 | 12/12 |
| event gates | rescue state | 2/3 | 2/3 |
| event gates | white flash and defeat draws | 0/5 | 5/5 |
| frog swim | first dry and fall visits | 0/2 | 2/2 |
| frog swim | five paired fields on input edges | 16/20 | 20/20 |
| ice handoff | position, velocity, slope and flat | 0/4 | 4/4 |
| ice handoff | material on every visit | 1/4 | 2/4 |
| kangaroo inputs | landing action and horizontal motion | 6/24 | 24/24 |
| kangaroo inputs | dash action and motion | 39/42 | 42/42 |
| officer retreat | slot release vs controller exit | 0/32 | 4/32 |
| officer retreat | Y through shared visits | 1/32 | 2/32 |
| pararoid surfaces | phase, origin and vertical velocity or wait | 3/8 | 8/8 |
| searchlight bounds | sampled boundary fields | 12/20 | 20/20 |
| spike profiles | HP after contact | 30/60 | 60/60 |
| surface jump | both rise or both stay down | 41/67 | 50/67 |
| surface jump | first upward visit including no rise | 9/67 | 18/67 |

### Remaining differences on the later commit

- The occupied rescue pool still diverges at visit 246. On ice the initial material differs on visit zero in the two cases without a previous terrain sample.
- Bit and Byte share the native clock. The controller's Exit is an observable state, while the native release is a slot flag. Compare the clocks and Y trajectories separately.
- In X3 stage 04 at X=2664, holding Jump produces a rise at Y=944–975 on the CPU and 944–992 on the later build. Mask 16 no longer admits the nine tested starts beyond 992. Mask 48 still admits 976–992. Where both rise, check the first upward visit as well.

## Reproduction

Use the research tools and reports from this change with the three configured USA images and the .NET 9 SDK. In a separate, clean worktree of the engine revision, overlay only `tools/parity` and `docs/parity` from the research checkout. Preserve source bytes and the engine Git index. The recorded hashes include the exact tracked C# files, projects, `global.json` and enemy definition JSON outside `tools` and `docs`. Line ending conversion changes this identifier. The temporary build excludes graphics, sound assets and extraction targets.

Run from that worktree, selecting the matching label.

```sh
d=docs/parity/native-managed-replay
python -B tools/parity/native_managed_replay.py --check $d/historical.json --check-cpu $d/historical-cpu.json
python -B tools/parity/native_managed_replay.py --check $d/contact-historical.json
python -B tools/parity/native_managed_replay.py --check $d/secondary-historical.json
python -B tools/parity/native_managed_replay.py --check $d/switch-historical.json
python -B tools/parity/native_managed_replay.py --check $d/scene-historical.json
python -B tools/parity/native_managed_replay.py --check $d/equipment-historical.json
python -B tools/parity/native_managed_replay.py --check $d/motion-historical.json
# In the second worktree
python -B tools/parity/native_managed_replay.py --check $d/current.json --check-cpu $d/current-cpu.json
python -B tools/parity/native_managed_replay.py --check $d/contact-current.json
python -B tools/parity/native_managed_replay.py --check $d/secondary-current.json
python -B tools/parity/native_managed_replay.py --check $d/switch-current.json
python -B tools/parity/native_managed_replay.py --check $d/scene-current.json
python -B tools/parity/native_managed_replay.py --check $d/equipment-current.json
python -B tools/parity/native_managed_replay.py --check $d/motion-current.json
```

The stored reference selects the original set of families even if new ones have been added. To evaluate a new version, use `--report` and optionally `--cpu-report` with new file names instead of the checks. Review any change before adopting it. Without `--check` a difference from the historical observations returns a nonzero exit code after saving the files. For a small experiment use `--family surface_jump` without the CPU report. Run `python -B tools/parity/native_managed_profiles.py` to validate the tables or add `--write` to regenerate the guide from the receipts.
