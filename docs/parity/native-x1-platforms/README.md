# X1 moving platforms and the mounted Flamer

These measurements start at the type 2 event `04` controller at `81:F91A`. The placement directory supplies the crossing coordinate and parameter. The player samples the integer positions immediately below and at the boundary. The ordinary item pass at `80:D2F4` runs from initialization through all visits below. The camera and player are held near the gate for the trajectory runs. No global frame duration, natural spawn order or rider response is assumed.

## Initial paths

Each .NET 9 case creates a `PathPlatformPoint` from the package origin, route, start phase, initial time and deck fields. It calls `StartPath` twice to test idempotence and requires a single child. It completes the spawn and calls `PreThink`, `DoFrame` and `PostThink` on that child. A mock engine and empty world isolate motion. The comparison uses the full coordinate pair in 1/256-pixel units after initialization and after each movement visit.

| Stage | Item | Instances | Visits each | Changed paths |
| ---: | --- | ---: | ---: | ---: |
| 5 | `0E` | 10 | 1152 | 0 |
| 5 | `0F` | 12 | 316 | 0 |
| 9 | `13` | 7 | 416 | 0 |
| 10 | `14` | 3 | 256 | 0 |

All 32 starts and 18,992 subsequent positions agree. The result includes the extra stage 5 lift with selector `0B` at (728,2). The ROM fetches its X through the first Y record, its anchor from the next two bytes and its offset from the first phase. The controller starts downward with 62 visits to its initial endpoint. This proves the allocated state and motion under the test inputs. Its visibility in gameplay is open.

## Re-entering the first fortress group

In stage 9, event 11 at X=1024 creates item `13`. After the given number of movement visits the player goes to X=1023 and returns to 1024. The ROM removes all seven headers and reallocates the same slots, with no intervening activity. XSharp stops the point's child, completes its removal, then calls `StartPath` again. Visit zero is the new initialization. The endpoint visit is the last rightward movement. Resume is the first movement to the left after 64 stationary visits.

| Prior visits | Native endpoint / resume | XSharp endpoint / resume | Different samples out of 121 |
| ---: | ---: | ---: | ---: |
| 0 | 50 / 115 | 50 / 115 | 0 |
| 1 | 50 / 115 | 50 / 115 | 121 |
| 7 | 49 / 114 | 50 / 115 | 121 |

The removal at `81:FB98` clears only bytes 0–3. The new actor rewrites integer X and retains the fraction in `+04`. With seven prior visits, slot `1628` keeps 224 subpixels and reaches 1616 on visit 49. The fresh managed child starts on 1560 exactly and reaches 1616.25 on visit 50. Native X minus managed X is +224 subpixels on visits 0–49, −64 on 50–113 and −352 on 114–120. The one-visit control keeps 32 subpixels without changing the hold timing. The zero-visit control agrees throughout. Recording the live lifetime of the trigger, item occupancy and reuse frequency would determine the gameplay impact.

## Flamer handoff

The carrier cases use stage 5 event 41, then execute `80:D25A` through both ordinary passes, stopping at `80:D274`. The camera starts at (1648,640) for ten visits. On return to (1728,640), the carrier in `1838` requests a mounted body. Visit zero is the first admitted sweep. The body in `0E68` still has the empty slot's zero origin. On visit 1 it follows the lift at Y−19. At camera X=1729, carrier `1808` already qualifies earlier in slot order and wins the only body opportunity.

For the paired comparison the player is at (1900,695) or (2032,695). The managed fixture explicitly supplies a mounted `FlamerMotion` with the same zero origin. It passes the moving carrier coordinates measured from the matching managed platform and advances each `FlamerFlameMotion` starting one visit after construction. The ROM initializes each new link in a later slot in the same sweep. The comparison covers 95 samples per direction. The body, four Y history words and all live link records agree. The links initialize on visits 4, 5, 21 and 37. The fourth finishes extending on 53. All fade on 83 and are absent on 94.

The fixture supplies the owner explicitly and allows successful emissions. It does not test managed carrier creation, actor scheduling or a full enemy pool. The native tests separately check exhaustion, an existing link blocking a body, and the successor request before owner validation. A zero health byte alone does not invalidate the owner at `83:E13B`. The managed wrapper also checks health when determining the owner-alive argument. Live removal order remains a separate question.

## Reproduction

With the pinned X1 image configured, run `python tools/parity/native_x1_platform_comparison.py`. The default checks the source fingerprints and repeats the ROM probes against [recorded .NET observations](comparison.json). Use `--compare-managed` for a fresh temporary tracked-source build and add `--write` to regenerate after review. The first measurement used the same fixture source in a reduced xUnit project with assemblies from that build and the enemy metadata enabled.

In `observed`, each trajectory stores the initial X and Y and triples of X step, Y step and repeat count in subpixel units. `reentry.deltas` gives the first visit of each constant difference and the two signed differences. Each Flamer row stores body mode, wait, X, Y and four Y history words. Each following sextet stores part, mode, wait, distance, X and Y in creation order. Flamer positions are integer pixels. All stage and event numbers use decimal. Item IDs and addresses use hexadecimal.

Canonical notes are `x1-pool-f336-0e`, `x1-actor-flamer`, `x1-pool-f336-13` and `x1-pool-f336-14`.
