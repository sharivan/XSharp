# Cross-game review of original gameplay nuances

## Required follow-up

The user requested on2026-12-07 that newly observed X1 movement and gameplay nuances also be
checked against original X2 and X3 code. A behavior must not remain restricted to
a high-precision game preset merely because X1 supplied the first reference.
Shared corrections should become ordinary engine behavior when original evidence
and regression tests establish that they apply across the three games.

Until that review is complete, the new Iceless walking calibration is isolated in
`StrictMegaManXPhysicsProfile` (`x1-strict`). General `x1`, the already calibrated
`x2`, and `x3` preserve their current movement defaults. Physics profiles remain
separate from optional original CPU/loading/lag compatibility.

This requirement also covers discoveries made after the initial walking review,
including item acquisition, controller scheduling, RNG side effects and camera
behavior. A single movie or one game is not sufficient evidence for a global
change. Keep unverified behavior explicit and provisional in the relevant preset.

## Review inventory

| Nuance | Current evidence | Required follow-up |
| --- | --- | --- |
| Current-update held direction and a stationary idle-to-walking request | X1 USA1.0/Rev1 source and Iceless native frames73..74 | Compare X2/X3 dispatch and input history, including quick restart and turning |
| Four one-pixel pre-walking steps, stationary full-walk request, then normal speed | X1 `$81:83A1`, `$81:840C`, frames74..80; existing X2 transition tests | Verify X2/X3 countdown, initializer ordering and retained velocity independently |
| Walking release retains stored velocity while displacement stops | X1 controller source; existing X2 captured walking-release tests | Confirm X3; include shot, reverse direction and obstruction cases |
| Known idle floor support must not trigger another landing on the next step | Production X1 ladder-exit/walking regression fixture | Check ordinary support/contact semantics and moving supports in all profiles before sharing the latch policy |
| Ground-jump request prepares velocity without displacement; full walking dispatches jump initialization immediately | X1 `$81:95E2`, `$81:8440`, Iceless112..120; X2 already has separate preparation/immediate-walk policies | Confirm X3 and all release/slope/obstruction cases before promoting defaults |
| Wall-slide initial hold, retained request velocity and kick preparation/active/terminal updates | X1 `$81:883D`, `$81:8745`, `$81:87FC`, Iceless120..142; existing X2 fixtures | Confirm X3 and collision-probe differences before promoting timing defaults |
| Ceiling probes after both axes, integer-only pushout and next-update ceiling response | X1 `$84:91CE`, `$84:91F5`, `$84:9542`, Iceless197..219; existing X2 policy | Confirm X3 and edge inclusivity before promoting common collision defaults |
| Heart-tank collection order, acquisition countdown, capacity/HP increments, player resume update and RNG draw during state restoration | X1 source investigation at `$81:EAD3..EB81` and `$84:9FAD`; strict-profile HP/RNG clock verified against Iceless | Verify X2/X3 item handlers and restoration paths independently, including capacity limits and ordering relative to other actors; promote only the confirmed shared parts |
| Delayed flat/top-ladder floor contact, integer-only Y pushout and four-update landing | X1 `$84:9242`, `$84:95C4`, `$84:96B5`, `$81:8561`, `$81:85FF`, Iceless319..348; existing X2 floor/landing fixtures | Verify X3 and edge/contact cases before promoting common defaults; preserve actual profile differences |
| Stale-slot support byte can transport a distant player on a reused platform slot | X1 Iceless319 CPU write trace, Hover Platform initializer and rider helper | Investigate independently in X2/X3; treat native slot residue as optional compatibility, separate from ordinary movement fixes |
| Top-ladder alignment, request speed and move-before-timer ordering | X1 ladder source and Iceless frames0..72; separate X2 calibration | Preserve actual game differences; specifically check X3 before changing common ordering |

Prefer existing retained ROM/source/capture evidence. Obtain live emulator traces
only for unresolved behavior. New X1 captures use Snes9x; X2/X3 use BSNES. Preserve
consecutive simulation states, distinguish video frames from gameplay updates,
and never use reference-assisted cadence as proof of autonomous timing.

## Promotion criteria

1. Record original-code addresses and ROM revisions for each game and identify
   the input/controller/collision ordering responsible for the behavior.
2. Add behavior tests covering the applicable games and retain their existing
   calibrated movie fixtures, including boundary conditions and snapshot replay.
3. Promote a shared behavior into the common path only where the evidence agrees.
   Keep verified game differences as explicit per-game overrides.
4. Re-run the affected original-movie comparisons and report scope honestly;
   matching player motion does not establish whole-scene or console-lag parity.

See [Iceless walking investigation](parity/iceless/walking-fix/README.md) for the
current source receipt, exact fixture and production replay evidence.

## Shared native slope contact (2026-12-11)

The user explicitly requested the source-derived slope collision resolution as
the XSharp default. PlayerPhysicsProfile.UseOriginalSlopeContact therefore defaults
to true for common/custom and all three game profiles. A derived custom profile
may override it. The retained sampler/floor/side-handler code is verified against
X1 USA1.0 and USA Rev1. This engine policy is not a claim that the corresponding
X2/X3 assembly and every material/water/airborne nuance have already been reviewed.
Keep differences in their specific profiles if subsequent source review finds
them. The existing cross-game regression clips must keep passing. See
[the native slope source and limits](parity/penguin-stage-begin/slope-fix/README.md).
