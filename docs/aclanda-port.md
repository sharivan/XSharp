# Aclanda translation progress

Aclanda is X2 event `5B`, native entry `$29:AE7B`, sprite assembly `98`. Its implementation belongs to the optional `XSharp.Enemies.X2` project. The first milestone translates the **body AI and its animation cursor**, with no graphics/audio initialization. It does **not yet register a playable enemy**. `X2EnemiesModule` remains empty until the head, projectiles, damage, assets, object scheduling and lifecycle can be connected and validated together.

## Body controller

`AclandaBody` translates `$29:AF31..B10F` with original state values:

| State | Behavior |
| --- | --- |
| `00` | Wait 30 updates, test facing, then select an attack |
| `02` | Opening animation, first body-shot request, 60-update wait, second request |
| `04` | Opening and extension animations, first alternate body shot, 60-update wait, second shot, 30-update recovery |
| `06` | Wait for the head's attack completion or head loss |

The routine reads the attack-choice table from **`$06:DA72`**, because DBR is `$06`; using the code bank `$29` would read unrelated data. The low four bits of one actual RNG draw select the table entry. Integer distance **below 150** uses the second half; distance 150 uses the first. Facing is checked first, with equal X accepted only while facing left. Losing the head selects state 4 without drawing RNG, after the facing/wait tests pass.

The body emits a request for projectile dispatch `29`, subtype 0 or 2, at X offsets 22 and 10 toward the facing direction, Y offset -12. Allocation success is external: a full projectile pool must not stall the attack's timers or animation. These requests are not projectile entities yet. Native projectile allocation copies integer coordinates and leaves existing fractional slot bytes intact; that pool behavior must be represented when connecting the actor to continuous replay.

`AclandaAnimation` independently reproduces `$08:C690` (load) and `$08:C673` (advance) for the four used body scripts under table `$2F:E5F6`. Each entry contains duration, flags and assembly frame; the last-entry marker is visible **as soon as that entry is loaded**, before its timer expires. Controllers test it before advancing. Relative loop targets are retained in the static data. In state 4, the second shot and recovery retain animation 6; they do not load animation 7 or reset to the original idle frame.

The model's state, substate, timer, head-loss flag and animation cursor are serializable. It stores no device, engine singleton, random callback or renderer resource. The random callback is supplied only for an update that needs a draw. This keeps the simulation suitable for headless tests and future HunterBaseStudio reuse.

## Validation and limits

`XSharp.Tests/Fixtures/X2/aclanda-body-gap.csv` retains **726 consecutive original observations**, frames **606–1331** of the user's `Gap Jumps.bk2`, body slot `0D58`. Its source JSON pins the movie, USA ROM revision and captured scene-memory hash. CSV hashing uses canonical LF (the test normalizes CRLF checkouts). The capture starts at native initialization, excluding the allocation frame's stale uninitialized data, and ends before the death routine.

The component comparison checks every captured state/substate, cooldown, head-loss flag, animation duration, marker, assembly frame and script pointer. It also checks the one observed RNG draw on 635 (`49299 -> 16852`) and body-shot requests on 704 and 764. The input to the isolated RNG starts at that draw's observed incoming seed once; this does not correct or certify the whole engine's RNG timeline. The child reports its loss after the parent's update on 1055.

Additional tests cover all 32 attack choices, both directions, the 149/150 distance boundary, facing equality, missing-head selection, head completion, both firing patterns, and serialization at nine attack boundaries followed by 600 updates each. With `XSHARP_TEST_ROM_X2` set to the documented USA ROM, another test directly verifies all choice bytes, animation triples, pointers and loop words against the SHA-1-checked ROM. Without that environment variable the ROM-specific test skips explicitly; the captured component regressions still run.

```powershell
$env:XSHARP_TEST_ROM_X2 = 'C:\ROMS & ISOS\SNES-ROMS\Megaman X2 (USA).sfc'
dotnet test XSharp.Tests/XSharp.Tests.csproj --filter 'FullyQualifiedName~Aclanda'
```

The single-shot and head-attack branches are translated from original code and covered with boundary tests; the supplied movie exercises the double-body-shot branch. This milestone is **not complete Aclanda behavior parity**. Remaining work includes the separately damageable head, its aimed-shot math and animation, projectile dispatch `29`, palette/sprite integration, original damage/death/debris/drop handling, offscreen behavior, object-pool order/fractional reuse, and paired continuous playback. Scriver's existing approximation also still requires its own translation and migration into the X2 content module.
