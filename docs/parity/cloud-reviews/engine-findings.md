# Controller and exporter findings for XSharp

Reference checkout `50d53ff6b73b8b4611e7d1a6542c8309c4d9ae0c`. The [machine-readable cases](engine-findings.json) include the ROM revisions, native targets, controlled .NET results and follow-up checks. Counts refer to visits admitted to the named routine. A scene can pause, replace or skip that routine. The [coverage report](../../reverse-engineering-coverage.md) tracks whole-scene evidence separately.

| Game | Topic | Scope | Differing fields in the controlled run |
| --- | --- | --- | --- |
| X1 | [Sting Chameleon chooses the airborne tongue one hold earlier](#pursuit) | Controller | wait |
| X1 | [Sting Chameleon accepts a hit on the reveal update](#reveal) | Controller and contact gate | defeatVisit, contacts |
| X2 | [Sea Canthller requests weapon energy on exit](#drops) | Controller | misses, requests |
| X2 | [Giga Crush latches the screen-relative center](#giga) | Controller and host inputs | moved |
| X2 | [The X2 charge selector advances after the palette request](#charge) | Controller output | blink |
| X3 | [Chimera reloads the old warning interval](#chimera) | Counter prefix | calls, reloads |
| X1/X3 | [Relative pose pointers wrap within their bank](#poses) | Extractor | Separate tool |
| X2/X3 | [The animation extractor limits directories to 128 selectors](#limits) | Extractor | Separate tool |
| X1/X2 | [Large map words survive layout expansion](#maps) | Exporter | Separate tool |
| X2/X3 | [Two background transfers request more bytes than the worker produces](#stage-length) | Editor decompression | Separate tool |
| X3 | [A failed charged drill still consumes the charge and interrupts an upward dash](#fang-capacity) | Player weapon reservation | Separate tool |
| X3 | [Wreck transfer waits for both color ranges](#vile-wreck) | Vile Mk-II | Separate tool |
| X3 | [Escape effects and foreground writes reach the same cells in a different order](#vile-passage) | Vile Mk-II | Separate tool |
| X3 | [The tens digit can initialize a scan after its owner](#vile-digits) | Vile Mk-II | Separate tool |
| X1 | [Held Dash outlives the original wall-kick reservation](#wall-dash) | Strict player physics | Separate tool |
| X1 | [Launch Octopus preserves both player fractions throughout the hold](#octopus) | Captured pose | Separate tool |
| X1 | [The intro stun shot includes its boundary on both axes](#intro-stun) | Contact predicate | Separate tool |
| X2 | [Defeat palette timing differs from the shared fade controller](#boss-fade) | Wait counts and level updates | Separate tool |
| X3 | [Blast Hornet waits after a failed tracker and the last bee](#hornet) | Projectile capacity | zeroWait, firstEnd |
| X3 | [Snow Rider stops when the upper probe succeeds](#snow-rider) | Forward support | Separate tool |
| X1 | [Sub-tank ownership waits until the next slot visit](#tank) | Persistent item | Separate tool |
| X3 | [The Hyper Chip hologram also mirrors its source facing](#hologram) | Facing at initialization | mirrored |
| X3 | [Press Disposer checks cargo only on one side of the player boundary](#press) | Waiting to warning | gates, timers |
| X1 | [Detached highway slabs defer the two contact flags for one visit](#road) | Contact at release | released |
| X3 | [Hell Crusher requests a larger burst on defeat visit 158](#room) | Defeat effects and timing | bursts |
| X1/X2/X3 | [Twelve of sixteen armor masks change on the way to the pause view](#armor) | Inventory to view | Separate tool |
| X1 | [The ordinary cutter reaches the catch predicate one visit early](#cutter-contact) | Return contact | Separate tool |
| X1 | [Charged cutter history uses the previous trail marker](#cutter-trail) | Child position | Separate tool |
| X1 | [The ice sled stops reapplying acceleration at the ground speed cap](#ice-sled) | Signed displacement | Separate tool |
| X3 | [A full effects pool can abort the vertical drill before the lift](#drill-links) | Projectile and child admission | Separate tool |
| X2 | [Semi-charge contact expands one visit before flight](#semi-box) | Projectile contact | markers, hits |
| X2 | [The first full-charge flight visit still checks the camera](#charged-bounds) | Projectile retirement | launch |
| X2 | [Strike Chain reflection changes the response and the next movement](#chain-reflect) | Actor 64 on extension | chainLaunch, chainCollision |
| X1 | [A wall impact before opening omits horizontal shake](#armadillo-impact) | Roll decision | Separate tool |
| X3 | [Damage on the release marker can cancel a Kangaroo drill](#kangaroo) | Mounted attack | Separate tool |
| X2 | [The surviving head can take priority over the support](#reploid-zones) | Enemy contact | Separate tool |
| X3 | [Facing can change the priority of a jump or punch](#kangaroo-turn) | Mounted input | Separate tool |
| X3 | [Nonlethal spike damage on the floor and right wall](#spike-damage) | Terrain damage | Separate tool |
| X1 | [An unallocated rescue shot can still signal a hit](#rescue-pool) | Weapon admission | Separate tool |
| X2 | [The white transition continues to request effects before transfer](#rocket-white) | Rocket clock | Separate tool |
| X2 | [An item request advances the seed before Pararoid S-38 retires](#pararoid-last-draw) | Defeat clock | Separate tool |
| X3 | [A new jump must wait for the landing action to finish](#kangaroo-landing) | Mounted input | Separate tool |
| X3 | [The first vertical dash-jump visit integrates horizontal motion twice](#kangaroo-dash-jump) | Mounted motion | Separate tool |
| X1 | [X1 nonlethal spikes request eight units before armor](#spike-x1) | Terrain damage | Separate tool |
| X2 | [The X2 ceiling and damage amount require separate checks](#spike-x2) | Terrain damage | Separate tool |
| X1 | [X1 can still emit smoke during the fade and scatter on the final change](#boss-scatter) | Defeat effects | Separate tool |
| X2 | [Pararoid retains an off-center contact point on descent](#pararoid-surfaces) | Opening terrain | Separate tool |
| X3 | [Frog renewal waits for downward speed and retains the stroke acceleration](#frog-swim) | Ride Armor movement | Separate tool |
| X2 | [Wire Sponge and Bubble Crab supply compact Giga windows](#compact-giga) | Window selector | Separate tool |
| X2 | [The final X2 form observes defeat status four](#sigma-virus-handoff) | Defeat task | Separate tool |
| X3 | [The release requests seven independently allocated fragments](#chimera-fragments) | Ride Armor effects | Separate tool |
| X3 | [A failed launch consumes the drill marker without setting readiness](#drill-projectile-full) | Projectile admission | Separate tool |
| X2 | [Sea Canthller keeps sweeping when the beam center is offscreen](#searchlight-bounds) | Searchlight acquisition | Separate tool |
| X3 | [Late terrain sampling delays the first X3 slope displacement](#ice-start) | Standing movement | Separate tool |
| X3 | [The leftward ice transition preserves a final full displacement](#ice-left) | Ice to level ice | Separate tool |
| X2 | [Bubble Crab compares the shared waterline before publishing its first step](#crab-line) | Startup with a retained waterline | Separate tool |
| X2 | [Wire Sponge counts the landing visit separately and retrieves each guard link](#wire-links) | Landing marker and reversal | Separate tool |
| X2 | [Rideroid G keeps contact at equality and draws again on a wall plus shot](#rideroid-edges) | Boarding, fist bounds and jump precedence | Separate tool |
| X3 | [Bit and Byte use a global retreat clock and retain their slots after crossing the top](#officer-exit) | Nonlethal officer exit | Separate tool |

## Run from the XSharp root

Set `XSHARP_TEST_ROM_X1`, `XSHARP_TEST_ROM_X2` and `XSHARP_TEST_ROM_X3` to the revisions listed in the [routine catalog](../native-code/README.md). Use the first command to verify all source references and run the named Python tests. Use the second with .NET 9 to compile the selected C# source files in a temporary directory. The third prints controller measurements independently of the saved results.

```sh
python -B tools/parity/native_engine_findings.py --execute-native
python -B tools/parity/native_engine_findings.py --compare-managed
python -B tools/parity/native_engine_comparison.py
```

The managed comparison prints the current differences from the native targets and flags changed measurements for review. The Python suite checks the historical handoff independently, so a local fix does not need to preserve the old result. To publish a revised comparison, review the two sides, update `tools/parity/native_engine_findings.json` and regenerate with `python -B tools/parity/native_engine_findings.py --write`.

The .NET fixture compiles the controllers for pursuit, exit drops, Blast Hornet and Giga Crush, highway slabs, room defeat, Press Disposer, capsule facing, the window controller, the X2 buster and Strike Chain controllers and the X2 charge policy with their source dependencies. It extracts two enum declarations from the content registry, the admission enum and refusal helper from the X3 capsule policy and the two Chimera counter prefixes. Inputs use public state restoration or fixture-only field access. No engine assembly, live level, renderer or music system is started.

<a id="pursuit"></a>

## X1 · Sting Chameleon chooses the airborne tongue one hold earlier

[Native evidence](../native-code/x1/x1-shared-888e4f.md)

**Setup**

Start pursuit at (128, 96) with the player 29 pixels to the right and 32 below. Use the box centered at (0, −1) with radii (6, 14). After the first match put the player at (38, 186). Count the following updates.

**Native result**

88:8AB1 stores 0C in actor +03. The 32nd visit retests at 88:8E4F and leaves the first direction intact on a miss. Visit 33 selects AF:B576, group 23 script 0C.

**XSharp**

StingChameleonControl.Step enters RevealForTongue, spends another 32 updates in TongueWait and starts script 12 on visit 65. PursuitKeepsFirstMatchingTongueDirectionAcrossAnEmptyRetarget currently advances 64 + 1.

**Scope**

The CPU fixture supplies the player descriptor and substitutes two movement dependencies. The controller starts inside pursuit. This measures the delay after a successful airborne match.

**Next check**

Keep the four direction cases and the empty retarget. Check +03, +34, +39, +14, facing, contact and invisibility on visits 31 through 34. Verify the volley route separately.

### Files and tests

- `XSharp.Bosses.X1/Controllers/StingChameleonControl.cs`
- `XSharp.Tests/X1StingChameleonControlTests.cs`
- `test_x1_banks07_08.X1Banks07And08.test_8e4f_first_match_jumps_to_hold_then_retargets_at_32_not_64`
- `test_x1_banks07_08.X1Banks07And08.test_8e4f_mirrored_aim_order_all_inclusive_edges_and_ground_test`

<a id="reveal"></a>

## X1 · Sting Chameleon accepts a hit on the reveal update

[Native evidence](../native-code/x1/x1-shared-88877b.md)

**Setup**

Start the final pursuit hold with two visits left, hidden, at (128,112) and 32 HP. Supply an overlapping column 1B weapon throughout. In a separate visible hold of 20, hit once for one point and remove that weapon. Count eight consecutive visits.

**Native result**

The first hidden visit skips the weapon check. On visit two, 88:8ADA and 88:873B clear suppression before the weapon scan at 84:9B43. Column 1B selects defeat on that visit. In the one-point case, the recovery timer runs from 59 through 52 and the CPU calls 84:9B03 only at 56 and 52.

**XSharp**

StingChameleonControl.Step checks both wasHidden and Hidden. The same lethal input selects defeat on visit three. During visible recovery the timer agrees, but BodyContact is true at all eight values. Column1BWaitsUntilTheUpdateAfterReveal tests the later boundary.

**Scope**

The CPU case runs the weapon scan with a controlled hitbox. The managed case supplies its damage result. The contact comparison is between the native call gate and the controller flag. Other engine filters may still suppress damage or contact.

**Next check**

Test the penultimate hidden visit and the reveal with and without a live weapon. Compare weapon health, recoil, defeat and contact admission independently. Keep the visible recovery test separate from the extra hold.

### Files and tests

- `XSharp.Bosses.X1/Controllers/StingChameleonControl.cs`
- `XSharp.Tests/X1StingChameleonControlTests.cs`
- `test_x1_bank80_successors.X1Bank80Successors.test_877b_reveal_tick_clears_previous_suppression_before_real_hit`
- `test_x1_bank80_successors.X1Bank80Successors.test_877b_all_columns_both_rows_recovery_cadence_and_lethal_precedence`
- `test_native_engine_findings.Findings.test_eight_visits_after_one_hit_preserve_the_timer_but_filter_contact`

<a id="drops"></a>

## X2 · Sea Canthller requests weapon energy on exit

[Native evidence](../native-code/x2/x2-shared-07dc0b.md)

**Setup**

Use the four triplets (0,0,219), (63,31,220), (2,16,243), (32,0,244) from the existing early-exit test. Allow four empty slots. Also sweep all 256 possible final bytes.

**Native result**

07:DC0B consumes four triplets. Row 5 at 06:B0BE gives 178 misses, 48 subtype-one and 30 subtype-zero requests. ID 1 requests 2 or 8 weapon units respectively. Relative positions are (−32,−16), (31,15), (−30,0), (0,−16).

**XSharp**

SeaCanthllerRoute.Advance returns three HealthDrop records. Selection starts at 220 with the small item starting at 244. SeaCanthller.cs sends the two sizes to health-recovery factories. The measurement counts misses, large and small HealthDrop results in that order. Its last offset column is one for large.

**Scope**

The pinned capture at frame 5447 gives four misses for both rules. The native amount test starts after the player-health gate. Collection limits and fallback can change the credited amount.

**Next check**

Compare all four positions and the twelve RNG draws with free and exhausted pools. Separate item identity, requested size and actual post-collection gain. Include selectors 177, 178, 225 and 226.

### Files and tests

- `XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerRoute.cs`
- `XSharp.Enemies.X2/Enemies/Functional/SeaCanthller.cs`
- `XSharp.Tests/SeaCanthllerRouteTests.cs`
- `test_x2_banks04_07.X2Banks0407.test_sea_canthller_row_five_draw_order_and_cursor_cutoff`
- `test_x2_banks04_07.X2Banks0407.test_sea_canthller_all_256_drop_inputs_pass_through_real_selector`
- `test_x2_banks04_07.X2Banks0407.test_sea_canthller_real_draws_and_both_weapon_refill_sizes`
- `test_x2_banks04_07.X2Banks0407.test_sea_canthller_natural_capture_has_no_hit_for_either_cutoff`

<a id="giga"></a>

## X2 · Giga Crush latches the screen-relative center

[Native evidence](../native-code/x2/x2-shared-089f23.md)

**Setup**

Enter phase 0E with integer X = 160. Try left edges 32 and 0. In the moving case use 32 on entry then 113 for all updates in phase 10. The managed fixture restores the same player X at the boundary.

**Native result**

08:9F23 and the other entries in the same listing handle the windows. Phase 0E caches the relative X at +91. The phase 10 expansion ends on update 14 for left 32 or 16 for left 0, even if the camera subsequently moves. Stage 02, nonzero 1EAA uses compact windows.

**XSharp**

X2GigaCrushControl.Step samples camera X again in phase 10. The moving case needs 19 visits. Both stable inputs agree in isolation. PlayerGigaCrush.cs passes the centered offset to the window but the full left edge to the clock. At width 320 that difference is 32. The host passes true for extendedWindows. The window accepts either setting, with initial masks 33h and 03h.

**Scope**

The 320-pixel example is a host policy test. The cartridge sees a single 256-pixel frame of reference. The C# probes run the two controllers directly. The wrapper arguments come from source inspection.

**Next check**

Test a moving camera, a stationary wide view and a phase-10 save and restore. Compare the latched center, both clamps and first unfreeze. Exercise stage-specific window selection before making a global change.

### Files and tests

- `XSharp/Engine/Entities/PlayerGigaCrush.cs`
- `XSharpShared/Engine/Players/X2/X2GigaCrushControl.cs`
- `XSharpShared/Engine/Players/X2/X2GigaWindowControl.cs`
- `test_x2_bank08_services.X2Bank08Services.test_giga_phase_16_latches_camera_and_restores_only_after_both_clamps`
- `test_x2_bank08_services.X2Bank08Services.test_giga_setup_stage_exceptions_and_line_without_upper_clamp`

<a id="charge"></a>

## X2 · The X2 charge selector advances after the palette request

[Native evidence](../native-code/x2/x2-shared-08be18.md)

**Setup**

Use palette level 1, timer 1 and index 4, with ordinary selector 0C. The managed state uses counter 200, phase zero, second stored shot 2 and equipped arms. Advance five times without a new shot.

**Native result**

08:BE18 applies program 0138, keeps it, applies 010C, keeps it and reapplies 0138. The code stores 6 after the first request and 4 after the third. Each applied descriptor writes 32 bytes at 0420.

**XSharp**

SnesBusterChargeControl.HighlightPalette reads the updated index. Each measured triple gives index, timer, then the post-step highlight flag. The first result is (6,2,0). UpdateNativeChargeEffects consults this property.

**Scope**

The last column in the native comparison describes the last applied program. It is not a native field. A mismatch in the post-step getter alone does not establish the displayed palette or its presentation time.

**Next check**

Compare the copied program and the displayed palette on each refresh, including before the first expiry. Preserve the stored index as the next request. Inspect player update order and save-state reconstruction.

### Files and tests

- `XSharp/Engine/Players/SnesBusterChargeControl.cs`
- `XSharp/Engine/Entities/PlayerBusterCharge.cs`
- `XSharp/Engine/Entities/Player.cs`
- `test_x2_bank08_player.X2Bank08Player.test_charge_palette_consumes_current_selector_then_toggles`
- `test_x2_bank08_player.X2Bank08Player.test_charge_level_setup_leaves_selector_pending_for_four_ticks`

<a id="chimera"></a>

## X3 · Chimera reloads the old warning interval

[Native evidence](../native-code/x3/x3-shared-03a4b7.md)

**Setup**

Give a one-HP vehicle a one-point hit at 04:CE8F. Run the stationary dispatcher at 03:93ED in action 28, step 1. Count from the first admitted update after contact, including its first decrement.

**Native result**

03:A4C5 writes the old interval before 03:A4C7 decrements it. The warning expires after intervals 30, 30, 29, …, 2. The first two reloads occur at 30 and 60. Visit 494 attempts seven effects. Visit 524 changes the main phase and visit 525 clears activity.

**XSharp**

BeginOverheat initializes both fields to 30. UpdateWarning assigns warningTicks = --warningInterval. This yields reloads at 30 and 59 and the thirtieth expiry at 465, a difference of 29 visits.

**Scope**

The CPU test executes through retirement without hooked calls. The managed probe executes only the two counter prefixes. Its cut points precede station enumeration and rider dismount. It does not simulate engine scheduling or pilot behavior.

**Next check**

Anchor the clocks to the first admitted visit. Compare warnings, pilot release and effect attempts at the two early boundaries and around visit 494. Keep the separate 30-update destruction clock and test inhibited updates.

### Files and tests

- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.Combat.cs`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `test_x3_banks01_03.X3Banks0103Tests.test_vehicle_fatal_contact_warning_intervals_then_retirement_without_hooks`
- `test_x3_banks01_03.X3Banks0103Tests.test_vehicle_warning_inhibit_and_underflow_are_byte_operations`

<a id="poses"></a>

## X1/X3 · Relative pose pointers wrap within their bank

[Native evidence](../native-pose-programs/README.md)

**Setup**

Use pose 06 at 85:A929 and the eight X3 wrapped entries at 05:D334 and 05:DB47.

**Native result**

The CPU adds a 16-bit displacement, keeping the table bank. X1 reads 85:A7B4.

**XSharp**

X1DynamicSpriteTiles attempts 86:A7B4. The X3 reader rejects the carry in all eight cases.

**Scope**

The comparison executes the original address calculations with isolated dependencies. Actual export requests for these specific poses still need confirmation.

**Next check**

Run native_pose_programs.py --compare-managed. Cover ordinary and wrapping paths together. Check which tables the editor actually requests.

### Files and tests

- `EnemyExtractor/X1DynamicSpriteTiles.cs`
- `EnemyExtractor/X3DynamicSpriteTiles.cs`
- `test_native_pose_programs.Structure.test_backward_sum_uses_the_same_bank_and_no_sign_extension`
- `test_native_pose_programs.Inventory.test_physical_lookup_shared_targets_and_source_context`

<a id="limits"></a>

## X2/X3 · The animation extractor limits directories to 128 selectors

[Native evidence](../native-animation-graph/README.md)

**Setup**

Request the full 133-word table at 2F:A222 and the 136-word tables at 3F:CB64 and 3F:CC74.

**Native result**

The native selector masks A to a byte and doubles the value at word width. The high slots are addressable. Eleven group IDs share these three tables.

**XSharp**

NativeAnimationExtractor rejects the full counts for five X2 groups and six X3 groups. NativeSpriteAnimation agrees with all tested transitions up to each verified boundary.

**Scope**

Some groups are aliases. Whole-scene reachability and usage by enemy export remain open. The three unsafe transitions are an independent issue.

**Next check**

Run native_animation_graph.py --compare-managed. Keep a structural boundary for each directory and distinguish the caller count from the byte-domain maximum.

### Files and tests

- `EnemyExtractor/NativeAnimationExtractor.cs`
- `XSharpShared/Engine/Enemies/Native/NativeSpriteAnimation.cs`
- `test_native_animation_graph.TimedRows.test_low_byte_selector_on_shared_tables_and_expiry_after_consumption`
- `test_native_animation_graph.TimedRows.test_three_open_targets_calculated_but_never_dereferenced`

<a id="maps"></a>

## X1/X2 · Large map words survive layout expansion

[Native evidence](../native-layouts/README.md)

**Setup**

Inspect the forest in X1 and stage 09 in X2 after expansion but before later edits.

**Native result**

104 X1 words and two X2 words exceed the 1,024-entry cache. At 96:8018 X1 supplies 9FB6. X2 has 04FE and 0BFE.

**XSharp**

The ordinary package records −1 for those references. The X1 original variant still preserves the full words.

**Scope**

The two X2 terrain calculations leave the mapped window. Their later use is unknown. A larger cache alone would not establish a valid map.

**Next check**

Run native_layouts.py --execute-all. Compare values before and after edits and record the first actual consumer. Preserve raw IDs for round trips.

### Files and tests

- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp.RomCompatibility/MMXCoreLoader.cs`
- `test_native_layout_cpu.LayerProbes.test_x1_forest_preserves_large_map_words_before_the_variant`
- `test_native_layout_cpu.LayerProbes.test_x2_stage_nine_keeps_the_two_unmasked_words`

<a id="stage-length"></a>

## X2/X3 · Two background transfers request more bytes than the worker produces

[Native evidence](../native-stage-jobs/README.md)

**Setup**

Open stage 03 in X2 and stage 00 in X3. The first uses list 06:F8D1, the second 06:F4B1. Track the output of each worker separately from its queued transfer length.

**Native result**

X2 decompresses 25,376 bytes and requests 25,600. The next unread input is 1C:C180. X3 produces 32,160 and requests 32,256. Its next unread byte is 1E:83AB. The transfer tails require 224 and 96 bytes of earlier WRAM respectively.

**XSharp**

LoadGFXs passes the transfer length to GFXRLE. In X2 the editor consumes 49 additional input bytes and writes through the end of a token for 25,613 bytes total. X3 consumes 31 extra bytes for 32,317 output bytes. The prefix shared with each worker agrees. Stage 04 in both games only prefetches a control byte.

**Scope**

The .NET test compiles the original methods with a stream, two buffer initializations and the requested stage. The end markers are exclusive. The values left in WRAM and subsequent screen updates remain unknown.

**Next check**

Run native_stage_jobs.py --compare-managed. Test independent bounds on decompression and transfer lengths. Capture staging history before attributing a value to any untouched tail. Check later overwrites before assessing visibility.

### Files and tests

- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `MegaEDXCore/MegaEDX/CompressionCore.cs`
- `test_native_stage_jobs.Staging.test_direct_and_deferred_second_sources_in_each_game`
- `test_native_stage_jobs.Staging.test_real_editor_length_differences_and_exclusive_end_addresses`

<a id="fang-capacity"></a>

## X3 · A failed charged drill still consumes the charge and interrupts an upward dash

[Native evidence](../native-code/x3/x3-shared-04b7c5.md)

**Setup**

Use the charged_fang fixture with D=$09D8 at $04:B7C5. Start at upward dash action $68 or $6A, eligible with a whole energy point. Vary occupied words in the nine slots at $10D8 + $40*i from zero through nine. Separately break the energy gate.

**Native result**

An ineligible attempt returns untouched. With all slots busy the eligible path creates no actor $17, leaves both instance counters zero and still selects action $08. Command $03 sees the charge byte at +$58 before it clears. Energy at $1FC9 is unchanged. With slot nine free the actor appears there and the same cleanup follows.

**XSharp**

FireTornadoFang returns false on failed capacity checks. UpdateChargedSpecialWeaponInput conditions CancelBusterCharge and the immediate upward dash cancellation on a successful TryFireSelectedWeapon. The zero activation cost agrees with the cartridge.

**Scope**

The comparison follows the managed branches in source. The probe intercepts the command at $01:802B. Pool occupancy and charge are synthetic. Whether a normal play session reaches simultaneous saturation and a qualifying upward dash is open.

**Next check**

Pin the nine native slot words when the charged attack becomes eligible. Compare charge, pending dash motion, shot pose, active drill count and energy before and after the next full player update with the final slot free and then occupied.

### Files and tests

- `XSharp/Engine/NativeTornadoFang.cs`
- `XSharp/Engine/Entities/PlayerSpecialWeaponCharge.cs`
- `XSharp/Engine/PlayerWeapons.cs`
- `test_x3_banks03_04.X3Banks0304Tests.test_charged_fang_ineligible_retains_charge_and_does_not_search`
- `test_x3_banks03_04.X3Banks0304Tests.test_charged_fang_allocates_even_last_slot_and_consumes_charge_on_exhaustion`
- `test_x3_banks03_04.X3Banks0304Tests.test_charged_fang_bit_zero_bypasses_cancel_and_whole_energy_ignores_both_flags`

<a id="vile-wreck"></a>

## X3 · Wreck transfer waits for both color ranges

[Native evidence](../native-code/x3/x3-shared-05b050.md)

**Setup**

At $05:AF16 initialize both color ranges to a uniform word. At $05:AF56 advance $09CB and $09CC together from one. Observe the first transfer to $05:AF73.

**Native result**

With $7FFF the transfer occurs on visit 65. Values $4210 and $0000 give visits 185 and 313. Comparison begins on visit 64, then repeats every eight visits. Completion is visible one visit after both ranges compare equal.

**XSharp**

VileMkIIControl enters Wreck with a timer of 256. Expiry moves to Change and raises the pilot flag. The visual brightness in VileMkII also uses the constant 256.

**Scope**

Uniform initial colors and aligned clocks isolate the state predicate. The actual initial words, phase alignment and other writers are open. The test ends before the transfer body.

**Next check**

Capture both input palettes, the two low clocks, the status byte at $1F57 and the exact first visit to $05:AF73. Test a final color step and the following comparison independently.

### Files and tests

- `XSharp.Bosses.X3/Controllers/VileMkIIControl.cs`
- `XSharp.Bosses.X3/VileMkII.cs`
- `test_x3_bank05.X3Bank05Tests.test_vile_wreck_transfer_depends_on_incoming_palette_and_clock_alignment`
- `test_x3_bank05.X3Bank05Tests.test_vile_wreck_clocks_draw_before_allocation_even_when_full`

<a id="vile-passage"></a>

## X3 · Escape effects and foreground writes reach the same cells in a different order

[Native evidence](../native-code/x3/x3-shared-05aad1.md)

**Setup**

At $05:AA06 vary free effect slots from zero to one or three. Move the camera to admit six, three or zero refreshes. Log the command, requests, six map stores and progress bit.

**Native result**

Command $23 comes first, followed by three independent burst requests. The right column receives $13C, $12C, $11C from bottom to top. The left column then receives three zeroes in the same direction. Progress survives missing effects and clipped refreshes.

**XSharp**

OpenEscape interleaves a left write, a right write and an explosion for each row from top to bottom. The command follows all rows. The final map values agree.

**Scope**

Order is verified in the probe and in C# source. Command dispatch is intercepted. The visibility of intermediate states has not been measured.

**Next check**

Check free effects and queue positions at the start of OpenEscape. Record write order independently from final map equality. Include one available slot and an off-camera column.

### Files and tests

- `XSharp.Bosses.X3/VileMkII.cs`
- `test_x3_bank05.X3Bank05Tests.test_vile_passage_applies_six_changes_independent_of_effects_and_refresh_clip`

<a id="vile-digits"></a>

## X3 · The tens digit can initialize a scan after its owner

[Native evidence](../native-code/x3/x3-shared-05c2a5.md)

**Setup**

Run the first two object scans at $00:DCC0 with the owner at $0D18 then $0D58. Give the tens child the other slot. Continue in ascending slot order while draining the update queue.

**Native result**

A later child initializes on the first scan and skips the tens upload at 540 remaining. An earlier child starts on the next scan, skips at 539 and checks tint before the owner decrements. All 20 tint matches shift by one count relative to the end of the scan. The 26 command values and owner deadline agree.

**XSharp**

VileCountdown.OnThink describes the later child schedule. A single digit update order cannot represent both assignments.

**Scope**

The reversed order is a controlled allocation. A natural encounter with an earlier vacancy remains unconfirmed. After two complete scans only the two actions run.

**Next check**

Determine the two actual slot addresses when the deadline begins. Record the first upload order and compare the queue at 541, 540 and 539 remaining before changing the default.

### Files and tests

- `XSharp/Engine/Entities/HUD/VileCountdown.cs`
- `XSharp/Engine/NativeVileCountdown.cs`
- `test_x3_bank05.X3Bank05Tests.test_timer_complete_deadline_commands_tint_and_digit_transfer_order`
- `test_x3_bank05.X3Bank05Tests.test_timer_initialization_copies_target_words_twice_if_later_free`
- `test_x3_bank05.X3Bank05Tests.test_timer_full_enemy_pool_leaves_units_and_timeout_independent`

<a id="wall-dash"></a>

## X1 · Held Dash outlives the original wall-kick reservation

[Native evidence](../native-wall-dash/README.md)

**Setup**

Stand a right wall at X=240. Begin falling at (230,250) with X1 boots. Press Dash once, wait three or four updates, then hold Jump for six. Maintain or release Dash from just after the initial edge.

**Native result**

At $81:873C the prepared impulse on wall update six uses the remaining reservation. Three idle visits leave one and give horizontal velocity -885. Four leave zero and give -376 in both button modes. Vertical velocity is -1363 in every case. All rates use subpixels per update.

**XSharp**

In the strict profile the held input still satisfies PressingDash || commandWallDashRemaining != 0. The executable player fixture gives -885 when Dash stays down across the four-visit delay. The other three cases agree. Of 42 paired records the sole difference is vx at tick 11 in that case.

**Scope**

Both fixtures track position, velocity and remaining time through impulse preparation beside a fixed right wall. The C# run uses a device-free test player. Subsequent displacement, other profiles, left-wall symmetry and new presses during the jump need separate checks.

**Next check**

Run native_wall_dash_comparison.py --compare-managed and inspect the reported ticks. Retain the released-button and equipment checks. Verify a fresh edge during preparation separately from a continuous hold.

### Files and tests

- `XSharp/Engine/Entities/Player.cs`
- `XSharp.Tests/CommandDashTests.cs`
- `XSharp.Tests/LadderGapPhysicsTests.cs`
- `test_x1_bank81_successors.X1PlayerSuccessors.test_873c_delay_3_dash_held`
- `test_x1_bank81_successors.X1PlayerSuccessors.test_873c_delay_3_dash_released`
- `test_x1_bank81_successors.X1PlayerSuccessors.test_873c_delay_4_dash_held`
- `test_x1_bank81_successors.X1PlayerSuccessors.test_873c_delay_4_dash_released`
- `test_native_wall_dash_comparison.WallChecks.test_native_ticks_and_recorded_comparison`

<a id="octopus"></a>

## X1 · Launch Octopus preserves both player fractions throughout the hold

[Native evidence](../native-code/x1/x1-shared-81c7cd.md)

**Setup**

Enter capture with boss and player at (128,112), player fractions (17,233), 32 HP and no escape presses. Measure 481 visits in 1/256 pixel units.

**Native result**

At 81:C7DA the integer destination is (128,144). The position remains (32785,37097) through 15 drains and the release update.

**XSharp**

Octopus.OnThink passes two integer coordinates to SetCapturedPose. Repeating this call in the device-free player test gives (32768,36864) from the first visit. See the [paired X1 traces](../native-player-contacts/README.md).

**Scope**

The managed test isolates the position write with a substitute owner and the legacy player fixture. It keeps control coordinates constant. The CPU fixture omits the vortex child.

**Next check**

Check both fractions on admission, release and the lethal branch. Preserve other owners' rules when adjusting captured poses.

### Files and tests

- `XSharp.Bosses.X1/Octopus.cs`
- `XSharp.Bosses.X1/Controllers/LaunchOctopusControl.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp.Tests/PlayerCaptureTests.cs`
- `test_x1_bank81_actors.Bank81Actors.test_octopus_capture_holds_player_fractions_and_releases_after_fifteen_drains`
- `test_x1_bank81_actors.Bank81Actors.test_octopus_press_mask_word_wrap_and_expiry_precedence`
- `test_x1_bank81_actors.Bank81Actors.test_octopus_finishing_hit_bypasses_heal_and_lift_even_with_armor`

<a id="intro-stun"></a>

## X1 · The intro stun shot includes its boundary on both axes

[Native evidence](../native-code/x1/x1-shared-81b3f9.md)

**Setup**

Set previous visibility. Use a player box with radii (6,14). Sweep its integer center relative to the moved shot at (130,128) over all offsets in [−15,15] × [−23,23].

**Native result**

The 84:9C0E test reaches 84:9D07 at 1,305 offsets, including absolute X=14 and absolute Y=22 when the other axis is in range.

**XSharp**

IntroStunMotion.Touches accepts 1,161 points. All 144 disagreements lie on the perimeter of the native rectangle. See the [paired X1 traces](../native-player-contacts/README.md).

**Scope**

This comparison stops before the device-dependent contact result and does not imply a successful stun. The managed input fixes the center and half sizes explicitly.

**Next check**

Exercise corners and flat edges with adjacent outside points. Test other player postures and the previous-visibility gate separately.

### Files and tests

- `XSharp.Enemies.X1/Enemies/Functional/IntroArmorCombat.cs`
- `XSharp.Enemies.X1/Enemies/Functional/IntroArmorEncounter.cs`
- `test_x1_bank81_actors.Bank81Actors.test_stun_inclusive_edges_before_device_boundary_and_previous_visibility`
- `test_x1_bank81_actors.Bank81Actors.test_stun_accepted_return_then_attachment_and_zero_hp_slot_release`
- `test_x1_bank81_actors.Bank81Actors.test_stun_lifetime_uses_prior_integer_position`

<a id="boss-fade"></a>

## X2 · Defeat palette timing differs from the shared fade controller

[Native evidence](../native-code/x2/x2-shared-0093a8.md)

**Setup**

Start 00:93A8 with control $1F72 clear and two black samples. Count native waits from zero. Start Boss.OnThink at ExplodingFrameCounter=0 with a mock X2 context.

**Native result**

White flash requests start at counts 70,80,90 and 162,172,182. Each lasts two counts. Both selected ranges return together over 489 through 520. $0058 reaches FF at 520. With $1F72 held nonzero the task stops at status 4 on count 246.

**XSharp**

The shared controller raises its global level at 150,154 and 158. The layout return spans 390 through 421. FlameStag separately derives statuses 5 and FF at 489 and 521 after the base update. See the [counter and position traces](../native-actor-comparison/README.md).

**Scope**

The native test simulates scheduler waits and samples the first word of each range. A separate test checks the full flash. The C# test isolates the shared branch with a silent end callback. Neither run establishes frame or displayed-pixel equivalence.

**Next check**

Check both selected ranges and the preserved middle range. Align the task's first visit, counter increment and Flame Stag's read before comparing playback.

### Files and tests

- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `XSharp/Engine/FadingControl.cs`
- `XSharp.Bosses.X2/FlameStag.cs`
- `test_x2_bank00_defeat.X2Bank00Defeat.test_93a8_normal_colors_and_task_markers`
- `test_x2_bank00_defeat.X2Bank00Defeat.test_93a8_nonzero_skips_only_selected_ranges_and_retires_at_four`
- `test_x2_bank00_defeat.X2Bank00Defeat.test_93a8_control_is_sampled_again_after_the_fourth_walk`
- `test_x2_bank00_defeat.X2Bank00Defeat.test_95fa_three_two_count_flashes_with_full_native_walks`

<a id="hornet"></a>

## X3 · Blast Hornet waits after a failed tracker and the last bee

[Native evidence](../native-code/x3/x3-shared-08a55f.md)

**Setup**

Start TrackerDelay with timer 1, HP 17 and no shot capacity at tick 0. Free the eight dummy slots on tick 1. Leave all four bees outstanding. Supply the tracker-finished notification only on visit 200.

**Native result**

The projectile and owner sweeps dispatch bees on ticks 66,93,120 and 147. The body returns to substate 8 at 173 and holds with zero logical capacity on 174 through 199. Setting bit 6 in +3F advances to 0C on the next visit.

**XSharp**

BlastHornetControl.AdvanceTracker dispatches on the same four ticks. Its BeesRemaining == 0 branch starts EndSignal at 174 without a notification.

**Scope**

The initial full pool and the next tick's empty pool are controlled inputs. No claim about the probability of the setup in a level follows. The comparison tracks state and shots, excluding flight geometry.

**Next check**

Check the zero-capacity guard with no report, an expired tracker and a returned bee. Also check real slot lifetimes at the entry to TrackerDelay.

### Files and tests

- `XSharp.Bosses.X3/Controllers/BlastHornetControl.cs`
- `XSharp.Bosses.X3/BlastHornet.cs`
- `test_x3_banks08_3f.X3Banks08To3FTests.test_hornet_failed_tracker_four_bees_and_zero_capacity_wait`

<a id="snow-rider"></a>

## X3 · Snow Rider stops when the upper probe succeeds

[Native evidence](../native-code/x3/x3-shared-08bdf5.md)

**Setup**

Place the mounted rider and target at (100,100) with material 1 at (112,96) and no lower support. Use the first four movement visits.

**Native result**

The first visit reaches X=102.5, bypasses the lower probe and selects state 2 with timer 128. The next three positions stay fixed. The native stage test separately checks the stop after 45 movements.

**XSharp**

SnowRider.UpdateController continues riding on an upper hit. Position advances by 2.5 per visit through X=110. The managed regression X3SnowRiderChecksBothForwardCellsAfterMoving expects X=105 on the second visit for this vector. See the [counter and position traces](../native-actor-comparison/README.md).

**Scope**

The paired measurement uses the synthetic upper-only terrain case. The stage test uses native foreground data and a fixed camera. It does not run a managed stage.

**Next check**

Test both facing directions with neither, either and both cells occupied. Revisit the upper-only assertion and preserve the signed waiting delay.

### Files and tests

- `XSharp.Enemies.X3/Enemies/Functional/SnowRider.cs`
- `XSharp.Tests/X3SnowRiderReviewTests.cs`
- `test_x3_banks08_3f.X3Banks08To3FTests.test_snow_rider_mounted_upper_hit_blocks_lower_probe_and_129_wait_visits`
- `test_x3_banks08_3f.X3Banks08To3FTests.test_snow_rider_marker_91_stops_on_move_45_with_both_loaded_foregrounds`

<a id="tank"></a>

## X1 · Sub-tank ownership waits until the next slot visit

[Native evidence](../native-code/x1/x1-shared-81e4cd.md)

**Setup**

Let the parameter 20 hex sub-tank settle on a flat platform. On visit 14 put the standing player at (128,119) with 16 HP. Change just one condition before visit 15.

**Native result**

Contact changes phase to 6 with no ownership bit, new slot or locks. On the following visit moving away still allows acquisition. Zero effective HP, a full set of four or retirement outside the active region prevents the new mask bit. A heart tank starts its reward at contact.

**XSharp**

Calling Item.OnStartTouch writes the session key, sets Collected, adds the sub-tank and invokes the callback during the first call. A second call does not add another. See [all 29 placements and the contact cases](../native-x1-pickups/README.md).

**Scope**

The C# fixture injects a key and a touch into a sub-tank subclass, recording the callback before audiovisual work. It bypasses overlap detection, entity removal and scene scheduling.

**Next check**

Preserve the distinction between touching and owning. Exercise removal, loss of health, a complete inventory, a newly free slot and delayed unlock. Check other item kinds separately.

### Files and tests

- `XSharp/Engine/Entities/Items/Item.cs`
- `XSharp/Engine/Entities/Items/SubTankItem.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `test_x1_bank81_effects.PickupTests.test_original_foreground_all_health_sub_tank_and_heart_positions`
- `test_x1_bank81_effects.PickupTests.test_sub_tank_can_be_lost_between_edge_contact_and_claim`
- `test_x1_bank81_effects.PickupTests.test_inclusive_contact_and_heart_reward_begin_on_the_same_visit`

<a id="hologram"></a>

## X3 · The Hyper Chip hologram also mirrors its source facing

[Native evidence](../native-code/x3/x3-shared-13c591.md)

**Setup**

Load the original object lists for stages 1 through 8 and 10 and run the opening marker through the child sweep to 00:856D. Compare the nine available-admission controllers.

**Native result**

The shared input byte is 2F hex. At 05:C837 the child yields (+11, $0A41) = (61,00) hex on stages 6 and 10. The other seven yield (21,40) hex.

**XSharp**

MirrorSourceFacing is true only on stage 6. The generated table follows tools/parity/extract_x3_capsule_hologram.py, which sets stage == 6. The effect reapplies the chosen direction after spawn.

**Scope**

The CPU measurement stops at the request. This checks the orientation rule with a known source byte. Player facing requests and final rendered orientation require separate verification.

**Next check**

Test stage 10 alongside 6 when regenerating the table. Retain an unmirrored stage and inspect the initial direction after placement settings have been reapplied.

### Files and tests

- `XSharp/Engine/Players/X3ArmorCapsuleHologramControl.cs`
- `XSharp/Engine/Players/X3CapsuleHologramData.g.cs`
- `XSharp/Engine/Entities/Effects/X3ArmorCapsuleHologramEffect.cs`
- `XSharp.Tests/X3CapsuleHologramTests.cs`
- `test_x3_banks13_3f.X3Banks13To3FTests.test_hologram_stage_facing_includes_hyper_chip_and_the_opposite_player_request`
- `test_x3_banks13_3f.X3Banks13To3FTests.test_hologram_earlier_slot_defers_dispatch_one_enemy_sweep`
- `test_x3_banks13_3f.X3Banks13To3FTests.test_hologram_preserving_cleanup_last_vacancy_or_failure_with_refusal`

<a id="press"></a>

## X3 · Press Disposer checks cargo only on one side of the player boundary

[Native evidence](../native-code/x3/x3-shared-13d299.md)

**Setup**

Run two native setup visits then 94 fill visits. The C# controller starts filling and uses 94 advances. Both enter Waiting with timer 2 and 32 health. Compare one visit for each (player X, player Y, cargo X) in the listed order.

**Native result**

For (208,127,192) stay in Waiting at 1. For (207,127,192) and (208,128,100) enter Warning at 48. For (207,128,191) remain in Waiting at 1.

**XSharp**

PressDisposerControl.Advance enters Warning at 48 on the first vector as well. The cargo test is an independent alternative to the player condition in this controller.

**Scope**

The native fixture admits only the core at the decision and intercepts 00:84BC. These are local chamber coordinates. The comparison leaves the nozzle intact.

**Next check**

Retain X=207/208, Y=127/128 and cargo X=191/192 boundary vectors. Check nozzle destruction and the timer underflow path independently.

### Files and tests

- `XSharp.Bosses.X3/Controllers/PressDisposerControl.cs`
- `XSharp.Bosses.X3/PressDisposer.cs`
- `XSharp.Tests/PressDisposerTests.cs`
- `test_x3_banks13_3f.X3Banks13To3FTests.test_press_waiting_cargo_only_on_the_x_below_208_path`
- `test_x3_banks13_3f.X3Banks13To3FTests.test_press_waiting_request_three_cancels_tether_before_latched_warning`

<a id="road"></a>

## X1 · Detached highway slabs defer the two contact flags for one visit

[Native evidence](../native-code/x1/x1-shared-82e998.md)

**Setup**

Use the five stage 00 single slabs in placement order. The stationary player stands at slab Y minus 41 with floor bit 4. Supply a landed 12 × 28 box centered at slab Y minus 42 in the controller. Its first Advance corresponds to native visit 2, when both arm a delay of 30. Compare [mode, carry, player contact, Y × 256, upward velocity].

**Native result**

At visit 32 each slab enters mode 4 with +$2C and $0BD4 clear. The final effect allocation leaves a byte index for $84:9C0E. None of the initial occupancies 0 through 31 satisfies this overlap in the fixture. Visit 33 moves the slab down by 48 subpixels and sets both fields to 1 and 4 respectively.

**XSharp**

HighwayCollapseMotion.Release raises CarryPlayer and PlayerContact on visit 32. Both sides agree on slab position and velocity on both visits. Their flags agree on visit 33.

**Scope**

The class comment names USA 1.1. The native measurement is USA 1.0. Fracture and patch callbacks are empty in this controller check and terrain lookup returns zero. It cannot determine whether a standing player moves differently. A synthetic low-page alias in a separate test does not establish an exception in gameplay.

**Next check**

Compare player displacement, a replay with live low WRAM, the last free effects slot and joined sections before changing release logic.

### Files and tests

- `XSharp.Enemies.X1/Enemies/Functional/HighwayCollapseMotion.cs`
- `XSharp.Enemies.X1/Enemies/Functional/HighwayCollapse.cs`
- `XSharp.Tests/HighwayCollapseMotionTests.cs`
- `test_x1_bank82_successors.Bank82Tests.test_all_five_single_slabs_release_with_byte_indexes`
- `test_x1_bank82_successors.Bank82Tests.test_last_effect_slot_wraps_low_byte_and_pool_failure_selects_eight`
- `test_x1_bank82_successors.Bank82Tests.test_synthetic_low_page_match_reaches_byte_mask_and_stops_before_brk`

<a id="room"></a>

## X3 · Hell Crusher requests a larger burst on defeat visit 158

[Native evidence](../native-code/x3/x3-shared-3fe34a.md)

**Setup**

Initialize a Hell Crusher owner at $3C:A217. Run $3C:A5BD per visit. The normal worker is posted on visit 93. Replay the measured $0058 phase transitions from [$00:96F6](../native-code/x3/x3-shared-0096f6.md) in actor-before-worker order. Start X3RoomDefeat.Advance with defeatTick and nextBurst both 1.

**Native result**

There are 43 periodic requests. Their four bands start at visits 94, 158, 256 and 340 with intervals 16, 14, 12 and 10. Hide on 582 and finish on 674. The projected pair is [visit, (mask + 1) / 2].

**XSharp**

The controller makes 42 requests, first differing at visit 158 with radius 8 instead of 16. The first managed radius 16 occurs on visit 190. Hide and completion agree. The controller uses a combined ramp and flash duration to select the radius band.

**Scope**

This measures periodic requests at the mask write. Radius summarizes a bit mask, which need not give a continuous range. Allocation, optional moving effects, RNG and rendered particles are outside this comparison.

**Next check**

Measure the first $0058 change independently from the flash duration. Keep the hide and completion boundaries and check the early-exit task separately.

### Files and tests

- `XSharp.Enemies.X3/Enemies/Functional/X3RoomDefeat.cs`
- `test_x3_banks3c_3f.X3Banks3CAnd3FTests.test_room_defeat_schedule_matches_posted_worker_phases`
- `test_x3_banks3c_3f.X3Banks3CAnd3FTests.test_room_palette_early_exit_posts_three_and_four_on_the_same_admission`
- `test_x3_banks3c_3f.X3Banks3CAnd3FTests.test_room_phase_two_mask_excludes_the_central_sixteen_offsets`

<a id="armor"></a>

## X1/X2/X3 · Twelve of sixteen armor masks change on the way to the pause view

[Native evidence](../native-pause-armor/README.md)

**Setup**

Pass each captured low nibble through BizHawkStart.DecodeArmor with zero chips, then through both the equipment and legacy inventory setters and BaseEngine.GetNativePauseView for each game.

**Native result**

The inventory bit weights for helmet, arms, body and legs are 1, 2, 4 and 8. The capture recipe assigns each mask directly to WRAM and names the package entry with the same number.

**XSharp**

All named parts decode as expected. Both session paths return the reversed bit order to the menu. Only masks 0, 6, 9 and F keep their original index in each profile. See the [48 measurements](../native-pause-armor/README.md).

**Scope**

This is an index comparison. It does not verify which pixels change or how a later animation masks the parts. Cross-game equipment, chip states and the upper nibble require separate probes.

**Next check**

Compare each singleton and the full set after conversion to the view. Regenerate with python -B tools/parity/native_pause_armor.py --compare-managed and test the raster lookup separately.

### Files and tests

- `XSharp/Engine/Demos/BizHawkStart.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharp/Engine/PlayerArmor.cs`
- `XSharpShared/Graphics/Snes/SnesMenuPackage.cs`
- `test_x2_bank00_award.X2Bank00Award.test_a896_all_armor_masks_in_native_order`
- `test_x1_scene_services.X1SceneServices.test_a1ca_armor_rows_all_sixteen_combinations_and_cursor_wrap`
- `test_x3_scene_services.X3SceneServicesTests.test_armor_all_ownership_masks_first_and_later_visits`

<a id="cutter-contact"></a>

## X1 · The ordinary cutter reaches the catch predicate one visit early

[Native evidence](../native-code/x1/x1-shared-83a2c6.md)

**Setup**

Initialize at (128,112) with zero fraction and no cargo, damage or prior hit. On movement 17 move the player 76 pixels along the firing direction. Sample right and left independently.

**Native result**

The shot changes phase to 2 on movement 17. The first overlap call to $82:84C0 is movement 18. The first nonzero refund marker in $1F94 is 129 on that visit.

**XSharp**

In the OnThink order, Step makes Returning true and the inclusive player overlap succeeds on movement 17. Both controllers agree on centers and velocities through 17. See the [predicate measurements](../native-weapon-timing/README.md).

**Scope**

The .NET fixture evaluates eligibility with the real Step and Intersects methods. It does not invoke Kill or change session energy. The deactivated native slot is excluded from position comparisons.

**Next check**

Check catch eligibility on entry to the returning state and on its next movement. Keep the cargo, hit and zero-health cases separate.

### Files and tests

- `XSharp/Engine/Players/X1BoomerangCutterControl.cs`
- `XSharp/Engine/Entities/Weapons/X1BoomerangCutterWeapon.cs`
- `XSharpShared/Engine/Players/X2/X2BusterControl.cs`
- `test_x1_bank83_weapons.WeaponVisits.test_ordinary_overlap_on_17_only_reaches_catch_on_18`
- `test_x1_bank83_weapons.WeaponVisits.test_ordinary_steering_hp_cargo_and_refund_gates`

<a id="cutter-trail"></a>

## X1 · Charged cutter history uses the previous trail marker

[Native evidence](../native-code/x1/x1-shared-8782cc.md)

**Setup**

Start a charged cutter in each direction at (128,112), offset zero, with an available child slot. Execute the weapon pass before the trail pass. Check child positions beginning on movement 1.

**Native result**

The child selects its history position before it advances the marker. The right-facing child is at X=136 with marker 10 on movement 2, then X=128 with marker 11 on movement 3.

**XSharp**

The marker and blade observations agree over all 40 samples per direction. Reading TrailPosition after Step uses the new marker parity, returning X=128 then 144 for those two right-facing samples. The [measured positions](../native-weapon-timing/README.md) differ in 38 of the 39 child visits per direction.

**Scope**

The test uses controller property reads in the effect's Sync order. No draw call, other blade or real entity scheduling is included in the managed test.

**Next check**

Preserve the child position selected from the previous image while publishing the advanced marker. Check weapon-before-trail and deferred sibling admission independently.

### Files and tests

- `XSharp/Engine/Players/X1BoomerangCutterControl.cs`
- `XSharp/Engine/Entities/Weapons/X1BoomerangCutterWeapon.cs`
- `XSharp/Engine/Entities/Effects/X1BoomerangCutterTrail.cs`
- `test_x1_bank83_weapons.WeaponVisits.test_charged_history_precedes_trail_marker_advance`
- `test_x1_bank83_weapons.WeaponVisits.test_scheduler_gate_changes_the_trail_pass_after_weapon_dispatch`
- `test_x1_bank83_weapons.WeaponVisits.test_child_checks_occupancy_even_after_owner_type_changes`

<a id="ice-sled"></a>

## X1 · The ice sled stops reapplying acceleration at the ground speed cap

[Native evidence](../native-code/x1/x1-shared-83a3c4.md)

**Setup**

Start the charged shot at (128,80) over a flat solid row at Y=96 with no rider. Use initialization tick 0 and movement 1 at tick 88. Read ΔX before interpreting the stored velocity.

**Native result**

On ground movement 65 the rightward step is +1024 subpixels and the leftward step is -1040. On movement 66 they are +1024 and -1024. Both stored velocity magnitudes are 1024 on both steps. Relanding rearms acceleration.

**XSharp**

StepSled adds 16 signed subpixels per visit in phase 6, moves and then clamps velocity. The measured step magnitude is 1040 on both movements in either direction. See the [endpoints and traces](../native-weapon-timing/README.md).

**Scope**

The C# terrain function clamps center Y to 86 and returns floor flag 4. No walls, rider, slopes, or collision resolution outside the controlled floor are involved.

**Next check**

Keep signed cap equality and persistent acceleration state in separate assertions. Exercise loss of ground and the first grounded movement after relanding.

### Files and tests

- `XSharp/Engine/Players/X1ShotgunIceControl.cs`
- `XSharp/Engine/Entities/Weapons/X1ShotgunIceWeapon.cs`
- `XSharp.Tests/ShotgunIceTests.cs`
- `test_x1_bank83_weapons.WeaponVisits.test_sled_all_34_gun_pairs_both_directions`
- `test_x1_bank83_weapons.WeaponVisits.test_sled_ground_cap_equality_is_directional`
- `test_x1_bank83_weapons.WeaponVisits.test_sled_rearms_on_relanding_at_speed`

<a id="drill-links"></a>

## X3 · A full effects pool can abort the vertical drill before the lift

[Native evidence](../native-code/x3/x3-shared-39b4d5.md)

**Setup**

Load both stage 07 layers and use the Hell Crusher marker at $3C:EB77, with set 9 metadata. Set the first idle delay to one, hold player X=4160 and compare Y=1350 or 1415. Sweep projectiles, enemies and effects in that order. Compare 40 available effect slots with all 40 reserved by occupancy words.

**Native result**

At Y=1350 the vertical drill is requested on tick 34. With free slots it reaches the ceiling at 63, tracks move at 117 and the owner returns to idle at 616. With none free the first link request on 36 changes the owner substep to $0A and returns it to idle at 72. At Y=1415 the horizontal attack returns on 202 or 104 respectively.

**XSharp**

Source inspection of HellCrusherDrill.OnThink shows a terrain or height check for the upward stop and a distance check for the horizontal hold. Neither branch requests the small link slots or takes the failure path observed here.

**Scope**

This compares the native sweeps to the C# source. The managed room has not been replayed with a full pool. The native setup omits unrelated objects, supplies worker completion and reserves slots without running dummy effects. A refused projectile is a separate case.

**Next check**

Distinguish a refused projectile from a refused link. Check the tick after the first failed link, the omitted upward shake, a partially occupied pool and both return signals before changing attack timers.

### Files and tests

- `XSharp.Enemies.X3/Enemies/Functional/HellCrusherDrill.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusher.cs`
- `XSharp.Tests/X3HellCrusherTests.cs`
- `test_x3_hell_crusher.X3HellCrusherTests.test_attack_cycles_with_live_links_and_blocked_effect_pool`
- `test_x3_hell_crusher.X3HellCrusherTests.test_horizontal_stop_depends_on_effect_pressure_and_the_retained_fraction`
- `test_x3_hell_crusher.X3HellCrusherTests.test_attack_priority_and_failed_projectile_request`

<a id="semi-box"></a>

## X2 · Semi-charge contact expands one visit before flight

[Native evidence](../native-code/x2/x2-shared-01865d.md)

**Setup**

Initialize weapon 01 facing right, pose 2, center (125.5,94.25). Hold player at (100,100) and camera at (0,0). On visit 9 compare actor 64 with half extents (9,9) at the six listed centers. Marker rows give visit, subpixel X/Y, state, substate, flags, remaining time, oriented offset and half extents.

**Native result**

The marker changes state to 2 on visit 9 with $06:B5EA still installed. The receiver reads offset (+6,0) and half extents (19,9) in the same sweep. It accepts X=159 or Y=112 and rejects X=160 or Y=113 on the respective axes. The flight descriptor $06:B5EE appears on visit 10.

**XSharp**

X2BusterControl.Hitbox selects the flight entry as soon as state becomes 2. Center offset (+5,0) and half extents (22,12) make X=160, X=161 and Y=113 pass the existing inclusive Intersects check one visit earlier.

**Scope**

The C# test passes a box directly to the predicate. The CPU test runs the actor and weapon in scheduler order and stops before processing the overlap result. Neither checks resulting damage.

**Next check**

Check both orientations, the marker visit, the first motion visit and a receiver updated after the weapon in the same pass.

### Files and tests

- `XSharpShared/Engine/Players/X2/X2BusterControl.cs`
- `XSharpShared/Engine/Players/X2/BusterAnimationData.cs`
- `test_x2_bank01_buster.X2Bank01Buster.test_865d_semi_marker_keeps_preparation_box_until_flight`
- `test_x2_bank01_buster.X2Bank01Buster.test_865d_receiver_64_reads_the_newly_published_box_in_the_same_pass`

<a id="charged-bounds"></a>

## X2 · The first full-charge flight visit still checks the camera

[Native evidence](../native-code/x2/x2-shared-018b09.md)

**Setup**

Use weapon 03 facing right, pose 2 at (125.5,94.25), player at (100,100). Move the camera from (0,0) to (157,0) or (158,0) on visit 6. Each row is camera edge, visit, alive, subpixel center, routine, state, substate and contact eligibility. Dead state bytes are normalized to zero.

**Native result**

At camera X=157 the projectile stays active and reaches X=133.5 on visit 7. At X=158 the integer center is 33 pixels behind the camera. On visit 6 routine 8, state 4, substate 1 and gate bit 4 mark retirement. The next visit clears the slot.

**XSharp**

The first full-charge flight path in Step initializes its animation and returns before InBounds. With camera X=158 it remains able to hit and moves back into range on visit 7.

**Scope**

The managed Alive flag and the native slot occupancy are compared at dispatch boundaries. No entity removal queue or camera controller is running.

**Next check**

Repeat at the two left edges and check the other three edges independently. Keep the initial no-movement visit.

### Files and tests

- `XSharpShared/Engine/Players/X2/X2BusterControl.cs`
- `test_x2_bank01_buster.X2Bank01Buster.test_8b09_full_launch_still_checks_camera`

<a id="chain-reflect"></a>

## X2 · Strike Chain reflection changes the response and the next movement

[Native evidence](../native-code/x2/x2-shared-01a874.md)

**Setup**

Use a stationary gun at (125,94), facing right, no terrain, player (100,100) holding fire. Start with 1024 energy units. After the launch marker introduce actor 64 at horizontal offsets 14, 15, 17 or 18. Row fields are charged, offset, visit, routine, phase, saved phase byte, timer, X, Y and energy. Collision rows give charged, offset, reflection and the immediate routine.

**Native result**

The ordinary tip reaches offset 14, the charged tip reaches 17. The $08:DB7D response sets routine 4. The next dispatch retires the ordinary chain via routine 10. A charged chain resumes phase 2, moves six pixels to X=131 and decrements 18 to 17. The charged selector 6 prefix dispatches an item row on the lethal path.

**XSharp**

The entity uses a five-pixel box on both tips. Supplying the native reflection decision to Hit(true) sets routine 6. The ordinary controller remains on routine 2 after Step. The charged controller restores saved phase 0 and remains at X=125 with timer 18. Both sides debit 128 for ordinary or 16 for charged reflections.

**Scope**

The managed test feeds the measured contact to the controller to isolate its response. It bypasses the entity collision box. The saved-phase comparison is meaningful for the charged form. The ordinary native scratch byte is included for context.

**Next check**

Test reflection and lethal contact as distinct selectors. Check charged extension state immediately after launch, charged contact radius and the distinction between an item request and an audio event.

### Files and tests

- `XSharpShared/Engine/Players/X2/X2StrikeChainControl.cs`
- `XSharp/Engine/Entities/Weapons/X2StrikeChainWeapon.cs`
- `XSharp.Tests/X2StrikeChainTests.cs`
- `test_x2_bank01_special.X2Bank01Special.test_9858_and_a6de_launch_and_reflect_with_real_receiver_64`
- `test_x2_bank01_special.X2Bank01Special.test_a874_lethal_prefix_dispatches_item_row_seven`
- `test_x2_bank01_special.X2Bank01Special.test_988d_and_a70f_different_descriptors_but_shared_tiles_and_retained_fractions`

<a id="armadillo-impact"></a>

## X1 · A wall impact before opening omits horizontal shake

[Native evidence](../native-code/x1/x1-shared-83b4cd.md)

**Setup**

Use stage 03 and 0B event 14 hex placements, player 56 pixels to the left, odd first tick and initial RNG words 0 and 9. Keep allocated debris slots occupied. Replay the same contacts and decision nibbles in the controller.

**Native result**

On visit 360 the left wall contact requests debris 16 pixels to the left. With initial word 0 the decision at $83:B4CD opens the shell without calling $84:A311. With word 9 the same contact requests eight horizontal shake visits and starts a ricochet.

**XSharp**

In ArmoredArmadilloControl.Roll, Impact runs before Uncurl. The entity's gate still sees Roll and requests eight horizontal shake visits in both cases. The [1,920 controller visits](../native-armadillo-visits/README.md) agree on the sampled states and movement.

**Scope**

The fixture compiles the impact gate after debris creation and both entry shake calls. It feeds native terrain and decision inputs and cannot verify camera output or RNG consumption by the engine.

**Next check**

Preserve debris before the decision at the first wall. On a ricochet floor, check the opposite ordering. Test both initial words and a partially occupied pool.

### Files and tests

- `XSharp.Bosses.X1/Armadillo.cs`
- `XSharp.Bosses.X1/Controllers/ArmoredArmadilloControl.cs`
- `XSharp.Tests/X1ArmoredArmadilloControlTests.cs`
- `test_x1_armadillo.ArmadilloVisits.test_both_placements_agree_through_the_first_volley`
- `test_x1_armadillo.ArmadilloVisits.test_rock_pool_pressure_changes_roll_decision_before_ricochet`
- `test_x1_armadillo.ArmadilloVisits.test_ricochet_axes_and_floor_draw_before_rock_effects`

<a id="kangaroo"></a>

## X3 · Damage on the release marker can cancel a Kangaroo drill

[Native evidence](../native-code/x3/x3-shared-039f1d.md)

**Setup**

From stage 07, hold fire on visits 1 through 66 and release. Test a control and one point of damage after each visit from 69 through 75 inclusive.

**Native result**

The control launches on 75, enters recovery on 115 and idles on 132. Contact after any of 70 through 74 loses the launch. A hit after 69 or 75 retains the original launch. All damaged cases recover on 120 and idle on 137.

**XSharp**

With the original OnThink and post-damage methods and available projectile slots, contact after visits 69 through 74 yields a head on 80. Damage after 75 and no damage leave the first head at 75. Recovery and idle match in [all eight cases](../native-kangaroo-release/README.md).

**Scope**

The native attacker is supplied at the controlled boundary. The managed fixture starts in DrillRelease after the setup states and injects the post-damage callback. Neither fixture verifies that an attacker naturally reaches this position.

**Next check**

Separate advancement of the script marker from the recovery timer during recoil. Retain both boundary cases and test projectile exhaustion separately.

### Files and tests

- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.Kangaroo.cs`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.Combat.cs`
- `XSharp.Tests/X3RideArmorSlotTests.cs`
- `test_x3_bank01_03_hud.X3HUDAndControllerTests.test_drill_release_marker_crossed_during_actual_contact_response`

<a id="reploid-zones"></a>

## X2 · The surviving head can take priority over the support

[Native evidence](../native-code/x2/x2-shared-01c192.md)

**Setup**

After hitting the body, place weapon 02 at X=374 and vary integer Y from 810 to 890. The surviving actor is at (374,872), state 8, step 0, 6 or 8. Use $06:B5EA for the shot shape.

**Native result**

At Y=859 the same box hits the support in step 0 and the head in steps 6 and 8. The later hits enter routine/state 4/4, request a burst and call the item selector. The order changes across Y=845 through 862.

**XSharp**

SelectHitZone tries the support first for every tested step. Its support interval is 815 through 861 and its head interval 862 through 872. The [full vertical scan](../native-hanged-reploid/README.md) finds 41 different selections in 243 trials.

**Scope**

The managed fixture invokes the actual selector and box overlap predicate. The subsequent response, item selection and shot lifetime were observed on the native side only.

**Next check**

Test order with Y=859. Then isolate the lower and upper edges with Y=814, 862 and 873 before changing a shared overlap predicate.

### Files and tests

- `XSharp.Enemies.X2/Enemies/Functional/HangedReploid.cs`
- `XSharp.Enemies.X2/Enemies/Functional/HangedReploidMotion.cs`
- `XSharp.Tests/HangedReploidDamageTests.cs`
- `test_x2_bank01_reploid.X2Bank01Reploid.test_c192_zone_order_over_243_vertical_samples`

<a id="kangaroo-turn"></a>

## X3 · Facing can change the priority of a jump or punch

[Native evidence](../native-code/x3/x3-shared-039683.md)

**Setup**

While mounted and idle, test both initial facings with right, left or both directions. Press no action, shot or jump on the first visit and hold through the third.

**Native result**

A turn from left to right clears the path to a punch or jump on that visit. Right alone leaves the vehicle idle. The left path increments A and forces Z clear, so walking wins even with Jump.

**XSharp**

ChimeraRideArmor.UpdateVehicle checks jump before walking and excludes a shot from idle with horizontal input. The [18 input combinations](../native-kangaroo-turns/README.md) disagree on action in seven cases and agree on facing in all cases.

**Scope**

The managed test uses actual input and think methods with support supplied by a contact. Physics and pose timing are outside the comparison. Both directions held together are a synthetic bit test.

**Next check**

Check Z after $03:A389 separately for each initial facing. Compare action and pressed bits on the first update, then facing and movement on the following two.

### Files and tests

- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `XSharp/Engine/Keys.cs`
- `test_x3_bank01_03_hud.X3HUDAndControllerTests.test_turn_right_preserves_the_old_facing_test_for_idle_decisions`

<a id="spike-damage"></a>

## X3 · Nonlethal spike damage on the floor and right wall

[Native evidence](../native-code/x3/x3-shared-04c8e4.md)

**Setup**

Start at 16 HP, descriptor $B404. Try stage 04 at (4026,1136) and stage 08 at (5688,1185). Test no armor, normal body and enhanced body, each with and without immunity.

**Native result**

Both surfaces request 2. Without immunity the unarmored player retains 14 HP and both protected variants retain 15. With immunity all three retain 16. The display update consumes bit 7 without changing the value.

**XSharp**

The [12 managed contacts](../native-spike-damage/README.md) use the X3 physics profile and Player damage code. A single nonlethal tile leaves 12 HP without armor, 14 with either body and 16 during immunity. The common constant is 4.

**Scope**

The managed fixture uses an isolated tile. Only the native test uses both foreground layouts. This covers an ordinary collision without wall kicking. The time to first contact is not aligned.

**Next check**

Check the base request before armor reduction in OnBlockedRight and OnLanded. Keep the immune and enhanced controls. Validate each game before replacing a common constant.

### Files and tests

- `XSharpShared/Engine/Consts.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/PlayerBodyBarrier.cs`
- `XSharp/Engine/PlayerArmor.cs`
- `test_x3_collision_dynamic.X3DynamicCollisionTests.test_nonlethal_spikes_at_the_two_native_layouts`

<a id="rescue-pool"></a>

## X1 · An unallocated rescue shot can still signal a hit

[Native evidence](../native-code/x1/x1-shared-88a708.md)

**Setup**

Use the rescue capture with the camera left at 7203. Occupy zero, seven or eight weapon slots. Release one busy slot just after the sole attempt at age 201.

**Native result**

With capacity, $88:A74A succeeds and the impact occurs at age 244. At capacity the $88:A744 attempt fails. There is no impact, the ally remains at phase 10 step 2 through age 300 and the later free slot is unused.

**XSharp**

IntroRescueShot.Launch returns null for the full pool. IntroRescueMotion advances its shot for 55 visits even then. The [three managed trials](../native-event-gates/README.md) all signal impact at 244. The first ally state difference occurs at 246 and the final phase and step are 10 and 4.

**Scope**

The exhausted pool is synthetic. The fixture calls the actual controller and launcher with a flat floor. It does not tick the returned projectile independently or establish how often the pool fills in a scene.

**Next check**

Observe reservation success before accepting the first impact. Preserve the later shot's signal before reservation and the normal rescue capture as controls.

### Files and tests

- `XSharp.Enemies.X1/Enemies/Functional/IntroRescue.cs`
- `XSharp.Enemies.X1/Enemies/Functional/IntroRescueMotion.cs`
- `XSharp.Tests/IntroRescueShotTests.cs`
- `test_x1_bank83_riders.Bank83RidersTests.test_exhausted_first_request_has_no_impact_acknowledgment`
- `test_x1_bank83_riders.Bank83RidersTests.test_second_signal_precedes_the_weapon_reservation`
- `test_x1_bank83_riders.Bank83RidersTests.test_rescue_weapon_then_armor_then_ally_to_boarding`

<a id="rocket-white"></a>

## X2 · The white transition continues to request effects before transfer

[Native evidence](../native-code/x2/x2-shared-01cc61.md)

**Setup**

Enter Whitening with seed $1234. Run 64 visits starting at ticks 1, 0 and 254.

**Native result**

Visits 3 through 64 reach $08:E10B. A multiple of four consumes two position draws and a multiple of 16 adds a command draw first. The three clocks consume 36, 33 and 36 draws. On visit 64 the player arrives at (6127,96) and camera at (5984,0).

**XSharp**

The [controlled comparison](../native-event-gates/README.md) finds the same color levels and transfer. OverdriveRocketControl emits the explosion flags only at transfer during this phase. Applying the caller's draw order consumes 3, 0 and 0 draws. The first differences occur on visits 4, 5 and 3.

**Scope**

The managed probe runs the real controller and engine RNG, applying the host's draw order to the returned flags. It does not execute the host effects or compare the screen.

**Next check**

Inspect the two entry visits separately. Then compare command choice, position draws, resulting seed and transfer coordinates at all three clock offsets.

### Files and tests

- `XSharp.Bosses.X2/Controllers/OverdriveRocketControl.cs`
- `XSharp.Bosses.X2/OverdriveRocket.cs`
- `XSharp/Engine/RNG.cs`
- `test_x2_bank01_rocket.X2Bank01Rocket.test_cc61_every_counted_white_visit_runs_the_explosion_gate`
- `test_x2_bank01_rocket.X2Bank01Rocket.test_cbad_launch_flight_current_contact_transfer_and_cleanup`

<a id="pararoid-last-draw"></a>

## X2 · An item request advances the seed before Pararoid S-38 retires

[Native evidence](../native-code/x2/x2-shared-01c9b1.md)

**Setup**

After lethal contact, start the 180 counted visits at ticks 0 and 13. Use (4000,1888), seed $1234 and a full small-effect pool.

**Native result**

The clock restores three bounds, calls $08:DFF5 with row 1 and frees the body. The extra draw advances $C6AB to $54FF even when the item pool is full. A free item slot receives ID 04 in this trial.

**XSharp**

The [two managed trials](../native-event-gates/README.md) agree on every countdown value and retire on visit 180. AdvanceDefeat consumes 36 draws, ending at $C6AB. The original consumes 37. Tick 13 places the last three effect draws and the item draw on the same visit.

**Scope**

The C# trial uses a prepared live body without encounter camera bounds. It counts RNG events and observes removal. It does not enumerate item entities or compare camera state.

**Next check**

Trace the last effect before any item call. Preserve the draw when item allocation fails. Compare bounds restoration, item origin and clearing of the body separately.

### Files and tests

- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Arena.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `test_x2_bank01_actors.X2Bank01Actors.test_c9b1_final_item_draw_follows_three_bounds_restores`
- `test_x2_bank01_actors.X2Bank01Actors.test_c9b1_all_row_one_intervals_and_failed_allocation`

<a id="kangaroo-landing"></a>

## X3 · A new jump must wait for the landing action to finish

[Native evidence](../native-code/x3/x3-shared-039a5e.md)

**Setup**

After boarding, jump from idle at visit 1. Land at 54. Test each new Jump edge independently through 70. At 55 also test movement, Dash, Shot and chords.

**Native result**

A Jump edge through visit 69 cannot start a new jump. Visit 69 returns to idle and 70 accepts the edge. At 55, Jump plus Shot punches and Up plus Jump dismounts. Horizontal input can move the vehicle while its state remains Landing.

**XSharp**

The [24 cases](../native-kangaroo-inputs/README.md) differ on action in 18 trials. ChimeraRideArmor accepts a new jump at 55 and chooses it over Shot. Horizontal input alone starts Walking at 55 without the native first displacement.

**Scope**

The C# trial supplies a mounted pilot, a fixed pose and support at the landing dispatch. It measures the first decision on each edge without reproducing the preceding jump or all combat.

**Next check**

Separate the landing action's permitted inputs from idle decisions. Check the return to idle and the next edge, including the two chords and both horizontal directions.

### Files and tests

- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.Kangaroo.cs`
- `XSharp/Engine/Entities/Sprite.cs`
- `test_x3_vehicle_controls.X3VehicleControlTests.test_jump_delay_landing_gate_and_action_priority`

<a id="kangaroo-dash-jump"></a>

## X3 · The first vertical dash-jump visit integrates horizontal motion twice

[Native evidence](../native-code/x3/x3-shared-0399b0.md)

**Setup**

Face right. Hold Dash for three visits. Pulse Jump on 4 and select no direction, Right or Left through visit 14. Compare displacements in 1/256 pixel.

**Native result**

At visit 13, $02:D7F3 spends the previous +1024 horizontal dash speed. $02:D6F8 applies the new velocity. The three total displacements are +1024, +2048 and zero. All first vertical changes are -1299.

**XSharp**

Across [42 samples](../native-kangaroo-inputs/README.md) only the three X changes at visit 13 differ. The C# movements are zero, +1024 and -1024. Y matches throughout.

**Scope**

Managed input, think and physics run on a mounted pilot with a synthetic pose. Support is removed before visit 5. The probe omits walls, platforms and the rest of the level.

**Next check**

Compare the order of the horizontal-only step and IntegratePhysicsVelocity when leaving the dash. Keep direction reversal and visits 12 and 14 as controls.

### Files and tests

- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.Kangaroo.cs`
- `XSharp/Engine/Entities/Sprite.cs`
- `test_x3_vehicle_controls.X3VehicleControlTests.test_dash_jump_integrates_twice_on_the_first_vertical_visit`

<a id="spike-x1"></a>

## X1 · X1 nonlethal spikes request eight units before armor

[Native evidence](../native-code/x1/x1-shared-849495.md)

**Setup**

Use foregrounds 02 and 0B for vertical approaches and 07 for horizontal approaches. Begin at 16 HP with and without body armor, with a separate immune control in each case.

**Native result**

All six layouts request 8. An unprotected player retains 8 HP and an armored player retains 12. Immunity preserves 16 in either equipment state.

**XSharp**

The [X1 profile](../native-spike-profiles/README.md) keeps 12 HP without armor and 14 with armor after a single nonlethal tile. All immune controls keep 16 HP. The common damage constant is 4.

**Scope**

Only the native probe uses the six foreground positions. The managed probe runs four Player ticks per isolated tile. Lethal surfaces, repeated damage and wall kicks are outside the trial.

**Next check**

Check the base request for all four directions before the X1 armor adjustment. Keep the X2 and X3 profiles as controls when changing a shared rule.

### Files and tests

- `XSharpShared/Engine/Consts.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/PlayerBodyBarrier.cs`
- `XSharp/Engine/PlayerArmor.cs`
- `test_x1_bank84_suffixes.FieldSuffixTests.test_nonlethal_spike_directions_armor_and_immunity`

<a id="spike-x2"></a>

## X2 · The X2 ceiling and damage amount require separate checks

[Native evidence](../native-code/x2/x2-shared-08d509.md)

**Setup**

Test vertical and lateral approaches on stage 09 and three additional floors. Use 16 HP, with and without body armor. Repeat under immunity.

**Native result**

The seven positions request 2. Normal hits leave 14 or 15 HP according to armor, including the ceiling. Both immune controls retain 16 HP.

**XSharp**

The [X2 profile](../native-spike-profiles/README.md) retains 12 or 13 HP on the floor and walls. An ordinary ceiling contact retains 16 HP even without immunity. Calling OnBlockedUp directly after the first tick in a separate test leaves 12 or 13 HP.

**Scope**

The managed geometry is a single translated tile. The direct call isolates the response after the sensor activates. It does not establish a second hit or prove the exact cause of the missed ceiling transition.

**Next check**

Inspect the previous ceiling latch, deferred resolution and current sensor before OnBlockedUp. Check request size and armor reduction independently of contact admission.

### Files and tests

- `XSharpShared/Engine/Consts.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/PlayerBodyBarrier.cs`
- `XSharp/Engine/PlayerArmor.cs`
- `XSharp/Engine/Entities/Sprite.cs`
- `XSharp/Engine/Collision/SpriteCollider.cs`
- `test_x2_bank08_spikes.X2Bank08Spikes.test_four_directions_nonlethal_spikes_on_native_foregrounds`
- `test_x2_bank08_spikes.X2Bank08Spikes.test_hud_consumes_the_native_health_marker_after_floor_or_ceiling`

<a id="boss-scatter"></a>

## X1 · X1 can still emit smoke during the fade and scatter on the final change

[Native evidence](../native-code/x1/x1-shared-84a76d.md)

**Setup**

Run $84:A66D with the boss at (150,70), zero player HP, seed $1234 and the first zero, one or two small-effect slots free. Vary the low clock byte $0B9C independently of the effect counter.

**Native result**

At tick 133, phase 3 gives clock 136. With two holes, smoke takes slot 0 at (155,64) before scatter selects slot 1. Five draws leave seed $39EC. With one hole smoke still wins. With no holes only the three scatter draws run. Tick 313 on clock 60 consumes three draws even at capacity. Tick 314 consumes none.

**XSharp**

AdvanceX1Explosions gates smoke below 132 and returns above 312. The [paired runs](../native-boss-scatter/README.md) first differ at 133 with a free slot and phase 3. The managed first effect at that visit is scatter. Across the 2,208 independent trials 63 differ.

**Scope**

The CPU stops before the bus-dependent scatter continuation at $84:A46D when a slot was found. Capacity and seed are restored each trial. This test does not measure visible effect lifetimes.

**Next check**

Compare slot admission before the two smoke draws, then the three scatter draws even when no room remains. Keep odd and even clocks separate.

### Files and tests

- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `XSharp/Engine/Entities/Effects/X1BossSmoke.cs`
- `XSharp/Engine/X1SmallEffectSlots.cs`
- `test_x1_bank84_suffixes.FieldSuffixTests.test_boss_smoke_on_odd_fade_ticks_and_last_scatter`
- `test_x1_bank84_suffixes.FieldSuffixTests.test_boss_defeat_through_the_zero_hp_stage_clear`
- `test_native_boss_scatter.BossScatterTests.test_draws_precede_the_scatter_capacity_check`

<a id="pararoid-surfaces"></a>

## X2 · Pararoid retains an off-center contact point on descent

[Native evidence](../native-code/x2/x2-shared-01c8b7.md)

**Setup**

Use the stage 1 camera at X 2816, player X 2890 and the existing opening. Vary two adjacent cells only on 2417 at (2928,336) or 2475 at (3008,448). Mask bit zero selects the left cell and bit one the right.

**Native result**

At 2417 the left ceiling cell stops ascent and the right can move the body 15 pixels left. On 2438 the last tested offset (+13,+5) remains in +$29,+$2A. On 2475 the $01:C8F5 call to $08:CB5C tests (3030,448), so masks 2 and 3 post phase 8 and wait 60.

**XSharp**

The [eight surface cases](../native-pararoid-surfaces/README.md) agree before each substitution. At 2417 the measured center probe is (2945,343). With mask 1 the native phase changes to 6 while the managed phase stays 4. At 2475 the managed point (3017,448) admits masks 1 and 3.

**Scope**

The terrain substitutions affect isolated visits in a RAM copy. Normal play on the measured opening does not require these two asymmetric obstructions.

**Next check**

Preserve the last original probe pair when ascent ends. Test the full opening, both single-cell masks, both clear and both solid.

### Files and tests

- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Opening.cs`
- `XSharp.Tests/PararoidS38OpeningTests.cs`
- `test_x2_bank01_handoffs.X2Bank01Handoffs.test_opening_fixture_on_original_terrain_and_first_attachment`
- `test_native_pararoid_surfaces.PararoidSurfacesTests.test_asymmetric_solid_cells`

<a id="frog-swim"></a>

## X3 · Frog renewal waits for downward speed and retains the stroke acceleration

[Native evidence](../native-code/x3/x3-shared-039815.md)

**Setup**

Place a right-facing Frog on the stage 4 foreground with $1F53=1. Board for 22 visits. Apply Dash on the first occupied idle visit. At (384,1759) probe a second edge at 27 through 46. At (6080,991) allow the first stroke to leave the water.

**Native result**

The zero speed at the end of 27 keeps the BPL branch at $03:98A7 on 28. The window stays at 16. Renewals on 29 through 44 reach $03:98C1 without movement. Without renewal falling begins at 46. The surface case is dry on 8, keeps acceleration 32 through 29 and begins falling on 29.

**XSharp**

In the [managed histories](../native-frog-swim/README.md), Swim consumes a tick on 28 at zero speed and accepts 28 through 43. The deep control falls on 45. On surface visit 8 the gravity candidate is 64, downward VY is −576 against −608 and falling begins on 18.

**Scope**

The managed fixture supplies the level type, support, pilot and animation frames and invokes rider input, think and physics. The native case supplies water enable. No full-stage replay is claimed.

**Next check**

Test the sign before renewing. Preserve stroke acceleration separately from the current wet flag. Check the first dry visit, zero-speed apex and the visit after the last eligible edge.

### Files and tests

- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `XSharp/Engine/Entities/Objects/X3RideArmorMotion.cs`
- `XSharp/Engine/X3Water.cs`
- `test_x3_frog_motion.X3FrogMotionTests.test_swim_pulse_window_and_gravity_when_crossing_the_surface`
- `test_x3_frog_motion.X3FrogMotionTests.test_swim_limits_strokes_even_when_every_eligible_first_edge_arrives`
- `test_native_frog_swim.FrogSwimTests.test_pulse_eligibility_and_stored_acceleration`

<a id="compact-giga"></a>

## X2 · Wire Sponge and Bubble Crab supply compact Giga windows

[Native evidence](../native-code/x2/x2-shared-07c34d.md)

**Setup**

Use stage 02 shutter records 32 and 33. Keep X in [2128,2704) and Y below 1024 at the band change. After $00:CF3C and $00:DEDC on pass 35, $00:E011 writes $1EAA=$0C. Use $08:B711 with selection $12 and gauge $DC00.

**Native result**

On step 32, $C5,$C6,$C8 become 03 03 20. At 109 the values become 0B 0B A0, at 123 they return to 03 03 20 and at 137 they restore the prior selectors. Stages 07 and 08 retain 33 33 20 at 32. Bubble Crab supplies $0A and clears it on the lethal branch.

**XSharp**

PlayerGigaCrush passes true to Step on the pre-update snapshot in this checkout. The first affected field is $C5 on step 32. Use the [register sequence](engine-replies.md#2-x2-room-effects) to test local changes.

**Scope**

The NMI excerpt verifies publication order to $2123–2125. The controlled player and pose boundaries do not measure final composition.

**Next check**

Sample the current room hold at each selector change, including a release during the attack and both wide stage exceptions.

### Files and tests

- `XSharp/Engine/Entities/PlayerGigaCrush.cs`
- `XSharpShared/Engine/Players/X2/X2GigaWindowControl.cs`
- `test_x2_compact_windows.X2CompactWindows.test_wire_sponge_hold_and_overdrive_exception_through_register_publication`
- `test_x2_compact_windows.X2CompactWindows.test_wire_sponge_admission_edges_and_clearing_in_the_outer_band`
- `test_x2_compact_windows.X2CompactWindows.test_bubble_crab_linked_shield_and_body_clear_in_both_rooms`
- `test_x2_compact_windows.X2CompactWindows.test_gator_scenery_sets_the_hold_but_still_uses_extended_windows`

<a id="sigma-virus-handoff"></a>

## X2 · The final X2 form observes defeat status four

[Native evidence](../native-code/x2/x2-shared-2ad674.md)

**Setup**

Start at stage 05 variant 4, with the $67 replacement at $2A:E57B, $0040=0 and a free body slot. Run the lethal path to $2A:D674. Close message $36, then follow task $00:93A8 counting waits at $00:816B.

**Native result**

The $2A:DCB4 store leaves $1F72=$FF. At wait 246 status $58 passes through 3 to 4 in the same dispatch. $2A:D8C9 consumes 4, sets +$39=63 and enters $22. On the 63rd further visit +$02 becomes $24, $1F36 increments and $1FAE becomes 5.

**XSharp**

The checked X2 boss module does not register this encounter. The generic defeat clock cannot establish the status handoff. Check $1F72 before the final walk and the observable status immediately afterward.

**Scope**

Controlled CPU chain with supplied device displacement and message completion. This does not establish a full fight or a Cx4 arithmetic model.

**Next check**

Keep status 3 as an intermediate write, sample 4 on the next actor visit and retain the ordinary hold to status 5 as a separate control.

### Files and tests

- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/SigmaVirus.cs`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `test_x2_room_effects.X2RoomEffects.test_sigma_virus_defeat_retains_ff_to_the_status_four_handoff`
- `test_x2_room_effects.X2RoomEffects.test_neo_sigma_load_and_capacity_gates`

<a id="chimera-fragments"></a>

## X3 · The release requests seven independently allocated fragments

[Native evidence](../native-code/x3/x3-shared-03a4d0.md)

**Setup**

Use chassis model zero at (112,80), seed $1234, $1F24=$1F2B=1 and $1F27=$1F29=0. Run $00:D957 through dismount, $03:A63D, seven $02:D9C0 calls and the $00:DB07 effect scan.

**Native result**

The first available record at $1818 becomes active with ID $2B. Selectors $13–19 use images $AF–B5. Age zero installs marker $80 and timer $FF without submitting. Seven successful initializations leave seed $5C9B. A failed attempt still permits later calls. Only the last carry survives.

**XSharp**

The reference UpdateWarning releases the rider and enters Exploding without the seven attempts. Check the first activity word before the later UpdateExplosion burst path. The [request table](engine-replies.md#3-chimera--what-the-seven-ejection-requests-do) records poses and lifetimes.

**Scope**

Positions start at an already updated chassis. Submission masks cover requests to the queue. The display can differ under pressure.

**Next check**

Preserve the destination fractions. At rest slot zero moves to (28288,19248) in 1/256 units on age one. Exercise sparse holes, held scans and the child interleaving.

### Files and tests

- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.Combat.cs`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `test_x3_ejection.X3EjectionTests.test_full_scheduler_orders_release_and_all_requests_before_first_effect_scan`
- `test_x3_ejection.X3EjectionTests.test_sparse_holes_with_every_capacity_and_tail_failure_carry`
- `test_x3_ejection.X3EjectionTests.test_motion_masks_and_first_removal_for_all_seven_fragments`
- `test_x3_ejection.X3EjectionTests.test_pending_child_claims_low_byte_and_participates_in_later_rng_order`

<a id="drill-projectile-full"></a>

## X3 · A failed launch consumes the drill marker without setting readiness

[Native evidence](../native-code/x3/x3-shared-3ca8e1.md)

**Setup**

Set stage 07 camera (4096,1280), player X 4160 and Y 1415 or 1350. Reserve all eight projectile records but leave all 40 effect slots free. Run $00:DC59, $00:DCC0 and $00:DB07 in order.

**Native result**

On visits 20 or 34 the $3C:A8E1 call fails. $3C:A8E7 branches on Z clear. Marker 01 becomes 80 with image $8F or $89. The next image is $90 or $8A. Freeing the final slot on the next visit does not trigger another request or a successful signal through 640.

**XSharp**

HellCrusher.Launch calls Signal on failure in this checkout. The readiness flag is the first discrepancy. The CPU leaves the links unmodified. A raised arm with a successful vertical drill has a separate route back to idle at 616.

**Scope**

The 640-visit bound excludes a quick retry. It cannot exclude later retirement or outside intervention. Projectile and effect exhaustion are independent.

**Next check**

Free the projectile on the request itself as a positive control. Track the arm, body signal and both links separately during the raised attack.

### Files and tests

- `XSharp.Enemies.X3/Enemies/Functional/HellCrusher.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusherDrill.cs`
- `XSharp.Tests/X3HellCrusherTests.cs`
- `test_x3_drill_capacity.X3DrillCapacityTests.test_full_projectile_bank_no_retry_and_raised_arm_exception`
- `test_x3_drill_capacity.X3DrillCapacityTests.test_drill_marker_rows_have_one_visit_and_wait_rows_loop_to_themselves`
- `test_x3_drill_capacity.X3DrillCapacityTests.test_failed_request_preserves_both_links_with_active_or_reserved_slots`

<a id="searchlight-bounds"></a>

## X2 · Sea Canthller keeps sweeping when the beam center is offscreen

[Native evidence](../native-code/x2/x2-shared-03924f.md)

**Setup**

Start at $03:91B2 with the part at (400,400). Place the player at (523,463). For the other sweep use (323,379) through visit 191 then (323,463). On the acquisition update set $09CC to zero. Subtract each screen test point from (400,400) to set the camera.

**Native result**

After drawing, $03:924F calls $03:94E6. An offset of X 0 or 257 with Y 100, or Y 0 or 225 with X 100, bypasses $03:9596. Phase stays 2 and the body receives no command. Both positive edges (1,1) and (256,224) permit phase 4 and command $40.

**XSharp**

The [paired sweeps](../native-searchlight-bounds/README.md) find eight disagreements in twenty trials. Advance checks visibility for cue $73. It can still enter phase 4 on an offscreen match and post the command after the silent cue.

**Scope**

The sweep is prepared independently at each boundary. The tests do not require the camera to reach all offsets in a normal boss room.

**Next check**

Assert the post-draw phase, heading, signed turn and optional body command. Keep the narrow pass and its own hit and release conditions separate.

### Files and tests

- `XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerSearchlight.cs`
- `test_x2_bank03_sea_canthller.X2Bank03SeaCanthller.test_camera_edges_gate_both_command_and_angle_request_in_both_directions`
- `test_native_searchlight_bounds.SearchlightBoundsTests.test_gate_changes_command_as_well_as_cue_eligibility`

<a id="ice-start"></a>

## X3 · Late terrain sampling delays the first X3 slope displacement

[Native evidence](../native-code/x3/x3-shared-04c719.md)

**Setup**

Use the stage 02 foreground and $00:D957 with no input, floor bit 4, standing action and both walking speeds zero. The rightward case starts at X 872.25 with foot 682.5. The leftward case uses X 3288.25 with foot 1530.5. Leave $0A7F and $0A8C at zero.

**Native result**

Visits to $04:B876, $04:B892 and $04:B8AC precede $00:D9F7. The first pass does not change X. The late terrain pass stores signed 1024. The second pass moves 1016 subpixels in the downhill direction.

**XSharp**

The [recorded visits](../native-ice-handoff/README.md) show changes of +1016 and -1016 on visit one in the reference controller. Its terrain sampling can establish and consume slope drift during a single update.

**Scope**

Standing contact and exact foot coordinates are prepared explicitly. Entry after a previous terrain pass has its own control.

**Next check**

Compare positions as well as stored velocities for the first two visits. With a previous sample, rightward positions match all 13 updates.

### Files and tests

- `XSharp/Engine/Entities/PlayerTerrainMotion.cs`
- `XSharp/Engine/Entities/Player.cs`
- `test_x3_slope_motion.X3SlopeMotionTests.test_two_stage_2_slopes_transfer_speed_to_level_ice`
- `test_native_ice_handoff.IceHandoffTests.test_late_sample_separates_starting_and_prepared_motion`

<a id="ice-left"></a>

## X3 · The leftward ice transition preserves a final full displacement

[Native evidence](../native-code/x3/x3-shared-04c7ff.md)

**Setup**

Use stage 02, X 3288.25, foot 1530.5 and zero input. Execute the late terrain pass at $00:D9F7 before the first $00:D957 update or initialize signed slope drift to -1024 in the managed trial.

**Native result**

After six visits with a one-pixel downward displacement, visit seven still moves -1016 horizontally, without vertical movement. The transfer leaves -1016 at $0A8C. On visit eight the flat path reduces the magnitude by 17 to 999.

**XSharp**

In the [paired trial](../native-ice-handoff/README.md) the reference build first disagrees in X on visit seven with -1000. It then decreases the magnitude by 16 to 984. The positive slope is an independent control.

**Scope**

Only neutral ticks are measured. The walking velocity remains zero throughout. The flat and slope terms are internal and can be sampled at different phases.

**Next check**

Check the timing of the slope-to-flat transfer independently of the carry entering level-ice decay. Test mirrored motion with the correct material cells.

### Files and tests

- `XSharp/Engine/Entities/PlayerTerrainMotion.cs`
- `XSharp/Engine/Entities/Player.cs`
- `test_x3_slope_motion.X3SlopeMotionTests.test_two_stage_2_slopes_transfer_speed_to_level_ice`
- `test_native_ice_handoff.IceHandoffTests.test_prepared_movements_and_internal_speeds`

<a id="crab-line"></a>

## X2 · Bubble Crab compares the shared waterline before publishing its first step

[Native evidence](../native-code/x2/x2-pool-f653-1c.md)

**Setup**

Run $04:D924 in D=$1818 with variant 4, camera Y 1024 and shared word $1F40 set to 1136. Repeat at 1392 and use 0, 1135 and 1137 as controls.

**Native result**

The first motion visit at $04:D9E6 tests the low byte of the shared height relative to the camera. Both 1136 and 1392 give 112. The controller waits 180, holds private Y 1264 and leaves the shared word unchanged.

**XSharp**

The [paired controls](../native-crab-waterline/README.md) find that Start has no shared height input. It moves to 1263 on the first motion visit for all five cases. With shared Y zero the normalized state agrees across 4,600 updates and 18 holds.

**Scope**

The inputs isolate a dependency. The two exceptional starting heights still need a reachable room entrance.

**Next check**

Log $1F40 at allocation, after initialization and before the first store. Keep the complete private Y and residual fraction separate from the shared integer word.

### Files and tests

- `XSharp.Bosses.X2/Controllers/BubbleCrabWater.cs`
- `XSharp.Bosses.X2/BubbleCrab.cs`
- `test_x2_water.X2Water.test_bubble_compare_uses_shared_low_byte_before_first_local_publication`
- `test_x2_water.X2Water.test_bubble_all_sixteen_targets_and_fractional_holds`
- `test_native_crab_waterline.CrabWaterlineTests.test_inherited_value_is_tested_before_the_first_local_store`
- `test_native_crab_waterline.CrabWaterlineTests.test_long_run_is_an_independent_cycle_control`

<a id="wire-links"></a>

## X2 · Wire Sponge counts the landing visit separately and retrieves each guard link

[Native evidence](../native-code/x2/x2-shared-049a56.md)

**Setup**

Supply the hook floor at Y=159 on setup visit 67 and owner marker on 68. For guard use owner (208,160), player X=150, roll 11, ten links and no wall. Compare both the isolated hook and the $00:CED4 order.

**Native result**

At setup visit 93 the CPU timer is 20. On guard cast the hook has not moved at the end of the projectile-first pass. Its extension is 10. The owner takes signal 2 on relative visit 41 and the hook retires on 42.

**XSharp**

In the [managed comparison](../native-wire-handoff/README.md) the timer is 19 at acknowledgement. The scheduled cast has extension 0 on the first visit. On retrieval, 158 of 430 link positions or retirements differ. An isolated comparison agrees on all 42 hook rows but differs on 164 of 420 link rows.

**Scope**

A submission request, a visibility flag and a rendered pixel are different observations. The managed fixture explicitly supplies order.

**Next check**

Record the order of hook, owner and individual link visits in the engine. Capture the extension before the owner animation marker and at each release.

### Files and tests

- `XSharp.Bosses.X2/Controllers/WireSpongeControl.cs`
- `XSharp.Bosses.X2/Controllers/WireSpongeHook.cs`
- `test_x2_bank03_wire_order.X2Bank03WireOrder.test_guard_marker_sets_links_before_the_main_hook_moves`
- `test_x2_bank03_wire_order.X2Bank03WireOrder.test_entry_snap_and_guard_owner_release_in_both_placed_rooms`
- `test_native_wire_handoff.WireHandoffTests.test_landing_acknowledgement_retains_twenty_subsequent_visits`
- `test_native_wire_handoff.WireHandoffTests.test_return_moves_every_link_without_displacing_the_hook`
- `test_native_wire_handoff.WireHandoffTests.test_projectile_first_order_keeps_the_initial_extension_and_releases_the_links_first`

<a id="rideroid-edges"></a>

## X2 · Rideroid G keeps contact at equality and draws again on a wall plus shot

[Native evidence](../native-code/x2/x2-shared-039d5c.md)

**Setup**

Claim the armor on landing with X displaced by ±32. At $03:9D5C sample 534 positions around both sides of each fist. From (100,100) set X to (178,77), give the pilot a wall and a shot together on visit 2, then trace visit 3.

**Native result**

The pilot still advances its last arc step when X claims the armor. The original fist hits 478 samples, including axis equality and all four corners. With the wall and the shot together a second RNG draw sends seed $013E left and seed $023B right.

**XSharp**

The [measured motion](../native-rideroid-contact/README.md) returns a zero landing delta after the claim and 430 positive box tests. Both wall-plus-shot paths jump to the right without a second draw.

**Scope**

Standing player and active fist only. The fixture compares requested landing motion before the terrain correction. The level and weapon schedulers supply the wall and shot bits in gameplay.

**Next check**

Log $00:D919 before snapping, check contact equality separately on each axis and compare the RNG index even when the jump goes in the same direction.

### Files and tests

- `XSharp.Enemies.X2/Enemies/Functional/RideroidGMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidG.cs`
- `XSharpShared/Math/Fixed/Geometry/Box.cs`
- `test_x2_bank03_rideroid.X2Bank03Rideroid.test_exact_landing_claim_adds_one_arc_step_before_contact_and_terrain`
- `test_x2_bank03_rideroid.X2Bank03Rideroid.test_fist_sweep_keeps_both_equality_edges_on_each_axis`
- `test_x2_bank03_rideroid.X2Bank03Rideroid.test_walk_incoming_shot_precedes_wall_force_but_follows_height_force`
- `test_native_rideroid_contact.RideroidContactTests.test_the_claimed_armor_keeps_the_arc_before_the_final_tile_snap`
- `test_native_rideroid_contact.RideroidContactTests.test_both_sides_centers_and_corners_of_each_reach`
- `test_native_rideroid_contact.RideroidContactTests.test_the_decision_and_number_of_draws_for_every_wall_and_shot_combination`

<a id="officer-exit"></a>

## X3 · Bit and Byte use a global retreat clock and retain their slots after crossing the top

[Native evidence](../native-code/x3/x3-shared-05a9cb.md)

**Setup**

Use the stage 01 room at (5888,1280), begin at $07:92FF or $3C:C86E and align the retreat decision at $05:A9B2. Sweep the eight global clock residues at both starting heights.

**Native result**

On phase 0 Bit reaches Y=−70 on visit 46 and releases the slot on 78. On phase 3 Byte reaches Y=134 on visit 1. In the phase 0 control Byte tests against −48, stops at −54 on visit 44 and keeps the slot until 76.

**XSharp**

The [two C# controllers](../native-officer-retreat/README.md) use a local clock. Bit enters Exit on 46. Byte reaches Y=137 on visit 1 of the phase 3 comparison. With phase 0 the −64 threshold keeps Byte moving to 356 on visit 45.

**Scope**

Controller Exit alone does not establish whole-entity removal. This is an isolated CPU and controller alignment using the selected dialogue path.

**Next check**

Compare the global clock at the first retreat update and measure the slot and room timer for 32 visits after the upper bound.

### Files and tests

- `XSharp.Bosses.X3/Controllers/BitControl.cs`
- `XSharp.Bosses.X3/Controllers/ByteControl.cs`
- `test_x3_officer_defeat.X3OfficerDefeatTests.test_retreat_unsigned_threshold_equality_and_step_byte_wrap`
- `test_x3_officer_defeat.X3OfficerDefeatTests.test_retreat_no_palette_task_and_all_eight_global_clock_phases`
- `test_native_officer_retreat.OfficerRetreatTests.test_native_decision_and_actual_release_have_different_clocks`
- `test_native_officer_retreat.OfficerRetreatTests.test_height_control_separates_the_initial_offset_from_motion`
