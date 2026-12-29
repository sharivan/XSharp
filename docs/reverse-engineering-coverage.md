# Reverse engineering coverage

The [research handoff](parity/cloud-reviews/research-handoff.md) summarizes
the results and remaining work in Portuguese. Follow the [study catalog](parity/cloud-reviews/studies.md)
or open the routine indexes for [X1](parity/cloud-reviews/routine-index-x1.md),
[X2](parity/cloud-reviews/routine-index-x2.md) and [X3](parity/cloud-reviews/routine-index-x3.md).

<!-- native-review-coverage:begin -->
## Current audit of the three USA revisions

The long-term aim is to account for each image, explain its routines and data, and test the resulting behavior independently. The [review ledger](parity/cloud-reviews/status.md) links the December assignments to source listings, isolated regressions and remaining engine work. See the [engine findings](parity/cloud-reviews/engine-findings.md) for controlled comparisons with the C# implementation. Use the [bank breakdown](parity/cloud-reviews/banks.md), [unexplained intervals](parity/cloud-reviews/gaps.md), [additional probes](parity/cloud-reviews/follow-ups.md) and [open direct transfers](parity/cloud-reviews/frontier.md) to plan the next investigation. See [level layout evidence](parity/native-layouts/README.md) for the structural data included here and the map positions that differ from the export. The [terrain inventory](parity/native-materials/README.md) follows those IDs to the floor handlers. The [sprite assembly study](parity/native-sprite-assemblies/README.md) separates frame pointers from shared records and excludes the unresolved bank tails. Compare the [initial staging requests](parity/native-stage-jobs/README.md) with the [dynamic background study](parity/native-tile-programs/README.md) for tile transfer queues and checkpoint state. See the [screen transfer inventory](parity/native-screen-transfers/README.md) for inline words, externally addressed data, aliased suffixes and queue sizes. The [title input study](parity/native-attract-inputs/README.md) distinguishes controller visits from elapsed scene frames. The [dialogue inventory](parity/native-dialogue-programs/README.md) links the message readers to their inputs and waits. See the [linked group comparison](parity/native-linked-roles/README.md) for the X2 CF-0 caller schedule and isolated X3 reader. The [CX4 window study](parity/native-cx4-windows/README.md) follows the staged edges through the X2 and X3 callers. The [X3 cursor transitions](parity/native-cx4-preview/README.md) cover two consecutive launches through the CX4. The [X1 contact rectangles](parity/native-x1-contact-boxes/README.md) link actor stores to the comparator. The [X2 and X3 observations](parity/native-x23-contact-boxes/README.md) identify which records survive to the reader. The [edge comparison](parity/native-contact-edges/README.md) tests the three readers and the managed box queries. The [CX4 input directories](parity/native-cx4-inputs/README.md) connect X2 and X3 queue writers to CPU port writes and referenced records. The [HG51B listing](parity/native-cx4-programs/README.md) counts decoded program spans in the byte union. The [separate probes](parity/native-cx4-programs/segments.md) measure the device's word addresses independently of 65C816 instruction visits. The dated audits below this section are historical snapshots.

### Verified offsets

Deltas use the 961 reviews at `6296622899fc`. The documentation column counts the union of hashed ranges in tracked XSharp reports. Local evidence adds test assertions, source receipts and catalog code. Each file offset counts once per image, including mirrored and relocated code. Counts include tables and can overlap the instruction subset. A missing byte may belong to code, data, padding or media.

| Game | Image bytes | Documented | Share | Change | With local evidence | Share | Change |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 1,572,864 | 1,488,085 | 94.610% | +1,293,144 | 1,489,232 | 94.683% | +1,288,017 |
| X2 | 1,572,864 | 1,482,981 | 94.285% | +1,254,475 | 1,487,006 | 94.541% | +1,242,177 |
| X3 | 2,097,152 | 1,941,510 | 92.578% | +1,709,304 | 1,942,503 | 92.626% | +1,707,103 |
| Total | 5,242,880 | 4,912,576 | 93.700% | +4,256,923 | 4,918,741 | 93.818% | +4,237,297 |

### Map and palette reads within the documented bytes

The [auxiliary X1 maps](parity/native-aux-maps/README.md) count descriptors outside the level layout inventory. The [palette study](parity/native-stage-palettes/README.md) checks selectors, lists and source rows across the three images. Requests include checkpoints and placed events. Each crossing starts with the package on the previous side of a line. A difference means that applying the CPU writes to this starting state leaves a different palette from the destination package. Starting conditions in an actual scene remain separate. Source ranges can overlap other studies.

| Game | Auxiliary X1 bytes | Palette bytes | Lists | Requests | Transfers | Crossings | Differences |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 2,672 | 4,754 | 50 | 128 | 433 | 78 | 11 |
| X2 | 0 | 5,346 | 62 | 180 | 563 | 116 | 18 |
| X3 | 0 | 5,022 | 60 | 151 | 454 | 98 | 12 |
| Total | 2,672 | 15,122 | 172 | 459 | 1,450 | 292 | 41 |

### Door edits and collision queries

The [door probes](parity/native-door-maps/README.md) run the opening, repeated opening and restore calls in isolation. Variants repeat a placement with a different progress flag. DMA counts are requests with a controlled camera and an empty queue. Layout overlap is a subset of the measured ROM bytes. The global union counts each offset once across all reports. See the [managed comparison](parity/native-door-geometry/README.md) for scene aliases and the closing exceptions.

| Game | Placements | Scenarios | DMA requests | Source bytes | Also in layouts |
| --- | ---: | ---: | ---: | ---: | ---: |
| X1 | 30 | 36 | 1,278 | 1,287 | 921 |
| X2 | 30 | 30 | 1,080 | 1,650 | 1,116 |
| X3 | 65 | 74 | 2,640 | 1,685 | 1,136 |
| Total | 125 | 140 | 4,998 | 4,622 | 3,173 |

### X1 stage 01 map writes and collision

The [four-column cycle](parity/native-x1-stage01-columns/README.md) compares 559 dispatch visits and 1,016 contact probes. The 16 bytes at `$86:DE03` describe contact regions. The map offsets use a separate table. These counts cover a controlled cycle and the measured descriptors, without certifying a whole scene.

### Actor initialization and palette cycles

The [type 3 actor study](parity/native-actor-headers/README.md) counts placed events that reached the initializer in a controlled first visit. Header bytes also include direct tests of dispatch slots. A matching resource set supplies a possible mapping, not proof of its presence during play.

The [palette cycles](parity/native-palette-cycles/README.md) cover type 1 ID `$33`. Counts include directory selectors without placements and the reads before a probe stopped. Both reports can overlap other documented ranges.

| Game | Initializations | Event/set pairs | Distinct headers | Header bytes | Cycle events | Selectors | Cycle bytes |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 441 | 871 | 78 | 156 | 28 | 30 | 3,788 |
| X2 | 470 | 1,704 | 64 | 128 | 123 | 75 | 5,277 |
| X3 | 506 | 993 | 65 | 325 | 189 | 104 | 6,776 |
| Total | 1,417 | 3,568 | 207 | 609 | 340 | 209 | 15,841 |

### HDMA sources within the documented bytes

The [HDMA review](parity/native-hdma-tables/README.md) follows the producers, descriptors, staged data and channel enables. The counts cover distinct source bytes in this study. Other reports can describe the same bytes. A hardware request alone cannot establish the final on-screen color.

| Game | Source ranges | Bytes |
| --- | ---: | ---: |
| X1 | 36 | 2,448 |
| X2 | 2 | 80 |
| X3 | 2 | 80 |
| Total | 40 | 2,608 |

### Staging streams within the documented bytes

The [worker audit](parity/native-resource-streams/README.md) separates selectors, control and reference bytes, and opaque literal or shared values. The opaque bytes have verified source boundaries and positions in staging memory. Their eventual use on screen remains separate. These columns already contribute to the union above. Repeated selectors on X3 do not duplicate input bytes.

| Game | Directory bytes | Control and reference bytes | Opaque input bytes |
| --- | ---: | ---: | ---: |
| X1 | 845 | 89,976 | 465,297 |
| X2 | 825 | 241,209 | 204,821 |
| X3 | 1,105 | 296,676 | 261,516 |
| Total | 2,775 | 627,861 | 931,634 |

### CPU transfer boundaries within the documented bytes

The [port transfer audit](parity/native-port-transfers/README.md) verifies the source intervals of distinct streams and how their counts and destination fields are consumed. Opaque bytes have a checked location and length. No credit for their content or receiving processor behavior follows from these bounds. The totals above include each interval once.

| Game | Directory bytes | Header bytes | Opaque payload bytes |
| --- | ---: | ---: | ---: |
| X1 | 219 | 556 | 100,411 |
| X2 | 300 | 832 | 117,789 |
| X3 | 300 | 792 | 105,079 |
| Total | 819 | 2,180 | 323,279 |

### Pose transfer requests within the documented bytes

The [pose table inventory](parity/native-pose-programs/README.md) follows bounded relative words to request descriptors. Source intervals assume zero resource displacement. They include only mapped ROM inputs, with overlaps removed. Slots include repeated lists, empty lists and candidate tables awaiting caller evidence. An isolated queue result leaves rendering and scene reachability open.

| Game | Tables | With example store | Slots | Control bytes | Opaque ROM bytes |
| --- | ---: | ---: | ---: | ---: | ---: |
| X1 | 36 | 20 | 719 | 3,563 | 75,840 |
| X2 | 47 | 27 | 762 | 4,552 | 148,512 |
| X3 | 42 | 27 | 1,314 | 8,286 | 297,568 |
| Total | 125 | 74 | 2,795 | 16,401 | 521,920 |

The [timed animation graphs](parity/native-animation-graph/README.md) distinguish aliased selectors from distinct rows. Ticks sum a full countdown per unique row, including the 256 visits required by a zero duration. Open edges stop before an overlapping field or an address outside the ROM window. Which selectors run during a particular scene remains a separate question.

| Game | Groups | Group and selector pairs | Starts | Rows | Ticks | Open edges |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 176 | 1,631 | 1,194 | 4,518 | 42,445 | 1 |
| X2 | 182 | 2,432 | 1,597 | 5,038 | 46,052 | 1 |
| X3 | 215 | 2,892 | 1,690 | 5,774 | 149,073 | 1 |
| Total | 573 | 6,955 | 4,481 | 15,330 | 237,570 | 3 |

### Semantic review

Reviews connect decoded control flow to the fields and pointers it consumes. A field can have several descriptions. The two counts for direct targets use the runtime destination of a JSR, JSL, JMP or JML found in reviewed code. A listing at an entry can still have open questions. Additional reviews may expose new targets. There is no established denominator for semantic coverage across a whole game.

| Game | Reviews | Instructions | Code bytes | Pointer sites | Field descriptions | Direct targets with a listing | Without a listing |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 548 | 86,085 | 194,685 | 11,337 | 11,427 | 1,874 | 2 |
| X2 | 729 | 102,184 | 232,245 | 13,698 | 12,620 | 1,876 | 1 |
| X3 | 593 | 103,511 | 233,250 | 13,981 | 11,520 | 2,246 | 0 |
| Total | 1,870 | 291,780 | 660,180 | 39,016 | 35,567 | 5,996 | 3 |

### Isolated behavior and whole-scene parity

The first two counts apply only to the frozen December assignments. A passing CPU probe executes the assigned entry with explicit memory and register inputs. It can replace a device response or external callee. It cannot establish console timing or equivalence with XSharp. The final column counts [registered scene references](parity/verified-movies.json) under the exact frame-by-frame policy. The audit checks the registry without replaying a movie. The [instruction and branch report](parity/cloud-reviews/execution.md) covers both the original assignments and later probes.

| Game | Assigned contracts | Entries reached by a passing probe | Registered scenes |
| --- | ---: | ---: | ---: |
| X1 | 12 | 12 | 0 |
| X2 | 13 | 13 | 0 |
| X3 | 16 | 16 | 0 |
| Total | 41 | 41 | 0 |

Regenerate this section with `python -B tools/parity/native_review_queue.py --write` after checking the generated listings and staging any new evidence files. Omit `--write` to detect drift.
<!-- native-review-coverage:end -->

## Local audit, December 26

For the next batch see the [cloud review queue](parity/cloud-reviews/README.md).
The following counts use `python -B tools/parity/audit_research_symbols.py --all-local`
after registering the stage and dispatch directories. Each byte counts once
within its original image. This includes data tables as well as instructions.
The percentages measure byte coverage and cannot establish gameplay parity
or the fraction of the implementation that is complete.

| Game | Documented bytes | Documentation | With local tests and catalogs | Local coverage |
| --- | ---: | ---: | ---: | ---: |
| X1 | 194,941 | 12.394% | 201,215 | 12.793% |
| X2 | 228,506 | 14.528% | 244,829 | 15.566% |
| X3 | 232,206 | 11.072% | 235,400 | 11.225% |
| Total | 655,653 | 12.506% | 681,444 | 12.998% |

## Event records and dispatch words, December 26

The [stage directory](parity/native-placements/README.md) follows all 48
stage pointers to 4,211 records. Each record now links to the matching
word in the [dispatch tables](parity/native-dispatch/README.md). The 20
directories have 26 verified call sites and 1,001 selectors. They
reference 883 distinct long-call destinations. The 42 immediate returns
have no long-call target. Several selectors share either a bridge or a
target. These counts describe addresses, not the number of active actors.

- The packager compares the position of every camera entry with the source.
  On X1, 32 of the 165 markers differ from a rounded rectangle center and
  three are outside the rectangle. Two Sigma II placements share (4704, 144).
  The engine matches original slots in stream order. Before initialization,
  a restored record must match the source coordinates and region number.
  After initialization, the selector survives in the scratch record.
  When two placements share a selector, a later pending record keeps
  its exact position even if an active slot appears first.
- A Heart Tank has one bit per stage. A preview workaround overwrote that
  bit with 04 in the importer. All 24 source values now survive export
  and the preview still uses its fixed sprite. Twenty-one records changed.
- The existing exporter also marks all five X2 stage 08 sunset palette
  controllers as using an event slot. Regeneration brings the packaged
  entities in line with that policy.
- The [lookup examples](parity/native-placements/README.md#look-up-a-record-instruction-or-field)
  connect exported metadata, assembly and field references using the
  same image revision. The tool reports a record even if its handler has
  no annotated listing yet.

The 41 event streams in 40 level packages include the alternate Vile
stream in X3. These checks verify their serialized content independently
of the runtime. The slot tests exercise admission and restored state on
X1. Full camera behavior still requires scene comparisons.

## Object handlers and shared routines, December 26

Start with the [next review list](parity/cloud-reviews/README.md) for a handoff to another checkout.
Of the 41 assignments without their own report, 32 remain open in the direct
call indexes. Nine already have an overlapping listing to check before doing more work.
The indexes include other unresolved destinations outside that assignment list.

The [routine catalog](parity/native-code/README.md) now has 961 reviews.
The 560 additions cover five batches of 100 object and service reviews,
59 follow-ups on shared services and a [review of X-Hunter rotation](parity/native-code/x2/x2-hunter-rotation.md).
The counts below fold aliases and shared ranges within each image.

| Game | Distinct instructions | Instruction bytes | Pointer locations | Field descriptions |
| --- | ---: | ---: | ---: | ---: |
| X1 | 69,381 | 156,638 | 8,314 | 8,753 |
| X2 | 79,734 | 181,356 | 9,946 | 8,885 |
| X3 | 82,567 | 185,678 | 10,781 | 8,762 |
| Total | 231,682 | 523,672 | 29,041 | 26,400 |

These are static results for the three pinned images. An instruction can have
several callers and several notes can describe the same field. The call lists
record known code paths. They do not establish runtime reachability or replay
parity. For instance, the [Wild Tank regression](enemies/native/review/X3-WildTank.md)
checks motion and the saved velocity independently, including the first 69
updates before the probe and movement on update 70.

## Enemy controllers and linked objects, December 25

The [routine index](parity/native-code/README.md) now links 401 reviews with
109,343 distinct instruction addresses. This pass follows the entry points,
state tables, object fields and child allocation paths behind all 104
actor reports in the [earlier review set](enemies/native/review/index.md).
Four pairs share one analysis each. These are the mounted pilot and armor,
Slide Cannon and base, Snow Rider and pilot, and Ganseki carrier and mine.
Placement semantics remain a separate subject.

### Differences to reproduce in the engine

- [Wild Tank](parity/native-code/x3/x3-actor-wild-tank.md) sets the
  charge speed before the timer expires. On the nonzero path the branch
  at `07:D28D` skips integration. Test motion separately from the stored
  velocity on both sides of the 69-update wait.
- [Atareeter](parity/native-code/x3/x3-actor-atareeter.md) links its
  recovery to a helper allocation and a carry. Check the terminal
  update and the no-free-slot path.
- [Pararoid S-38](parity/native-code/x2/x2-actor-pararoid-s38.md)
  takes a world condition from a stage event. Include the event state
  before comparing launch and fall trajectories.

These are static comparisons. Read the linked limitations before changing
timing tests. Source code alone cannot establish full replay parity.

| Game | Documentation | Local at `cf9bd230` | All local now | Gain | Share |
| --- | ---: | ---: | ---: | ---: | ---: |
| X1 | 112,206 | 126,948 | 130,399 | 3,451 | 8.291% |
| X2 | 132,162 | 149,454 | 170,305 | 20,851 | 10.828% |
| X3 | 129,926 | 125,440 | 154,640 | 29,200 | 7.374% |
| Total | 374,294 | 401,842 | 455,344 | 53,502 | 8.685% |

## Event dispatch, shared routines and camera records, December 25

The [301 annotated reviews](parity/native-code/README.md) now cover 66,710
distinct instruction starts in 148,262 bytes. They include 6,512 distinct
pointer locations and 7,170 descriptions of fields in context. Different
actors can use the same offset for different purposes.

All [105 type 2 slots](parity/native-events/README.md) resolve to 73 distinct
long-call targets or one of nine immediate returns. The remaining
multiplicity comes from shared targets. The cross-check includes 1,619
placements in 41 streams. For selector `0A` in X1 and X2, seven calls
land inside instructions decoded along other paths. The validator
requires a separate reference to each containing instruction or datum
before accepting the overlap. These two selectors have no static
placements in the surveyed maps. Their reachability remains unresolved.

The [camera directory](parity/native-camera-locks/README.md) separates the
placement that creates a lock from the rectangle that activates it. Among
882 placements, 226 are outside their half-open rectangles. In X1 the
rounded center also differs from the source event at 32 of 165 positions.
The [gameplay matrix](levels/type2-runtime-coverage.md) is a separate
account of the runtime implementations.

| Game | Documentation | Local at `516d9641` | All local now | Gain | Share |
| --- | ---: | ---: | ---: | ---: | ---: |
| X1 | 107,541 | 106,851 | 126,948 | 20,097 | 8.071% |
| X2 | 109,117 | 126,133 | 149,454 | 23,321 | 9.502% |
| X3 | 98,497 | 95,763 | 125,440 | 29,677 | 5.981% |
| Total | 315,155 | 328,747 | 401,842 | 73,095 | 7.665% |

The counts use `--all-local` as described below. A second audit with
`--studio ../HunterBaseStudio` combines just the documentation with the
Studio symbol catalog. That separate union covers 161,357, 148,119 and
153,776 bytes respectively. Overlaps preclude adding these totals together.

## First annotated routines, December 25

The [routine index](parity/native-code/README.md) links the decoded
65C816 instructions, register widths, comments, fields and pointer tables.
The three call indexes distinguish direct calls and jumps from dynamic
dispatch. The interrupt routines in X2 and X3 show both the ROM address
and the execution address in bank $7E. The [checkpoint report](parity/native-checkpoints/README.md)
resolves 160 physical records and checks 123 default Sandbox records
against the images, including the signed background coordinates.

The table below counts verified image bytes as of the first 101 reviews
on top of `08becaa4`. The previous column uses the same local scope
before adding the reviews. The gain can be smaller than the instruction
listings because earlier assertions and catalog symbols overlap the new
notes. The last column uses the full unheadered image size.

| Game | Documentation | All local before | All local after | Gain | Share |
| --- | ---: | ---: | ---: | ---: | ---: |
| X1 | 83,692 | 97,932 | 106,851 | 8,919 | 6.793% |
| X2 | 83,282 | 116,680 | 126,133 | 9,453 | 8.019% |
| X3 | 66,952 | 82,189 | 95,763 | 13,574 | 4.566% |
| Total | 233,926 | 296,801 | 328,747 | 31,946 | 6.270% |

Reproduce the local union with `python -B tools/parity/audit_research_symbols.py --all-local`.
Regenerate and check each report using the commands in its index. The
audit counts tracked files, including staged additions. Treat numbers in
older sections as snapshots. Neither an instruction address nor a
verified range proves that every dynamic path is understood. Whole-scene
replay validation remains separate.

## XSharp alone, 2026-12-24

Run `python -B tools/parity/audit_research_symbols.py --xsharp-only`
from XSharp with `XSHARP_TEST_ROM_X1`, `XSHARP_TEST_ROM_X2` and
`XSHARP_TEST_ROM_X3` pointing at the three supported headerless USA images.
This mode reads tracked XSharp documentation only. The table uses the
evidence present at `69d3024d`. The December 22 survey below also used
external catalogs and a narrower set of XSharp document formats.

| Game | Receipt files | Verified ranges | Unique image bytes | Image bytes | Image share |
| --- | ---: | ---: | ---: | ---: | ---: |
| X1 | 85 | 802 | 68,937 | 1,572,864 | 4.383% |
| X2 | 62 | 783 | 67,036 | 1,572,864 | 4.262% |
| X3 | 40 | 606 | 48,718 | 2,097,152 | 2.323% |
| Total | 144 | 2,191 | 184,691 | 5,242,880 | 3.523% |

The audit checks each image revision and each referenced byte range,
folds LoROM mirrors, and counts overlapping file offsets once per game.
A single file can contain evidence for several games. The total divides
the sum of unique bytes by the sum of image sizes. The original reader
at `ddeed0a9` found 135,354 bytes. Older receipts also describe actor
controllers, weapons, messages, contact tables, animation descriptors,
event dispatch, menu navigation, sound calls and audio driver code.
Recognizing those formats adds 49,337 previously documented bytes.

The table below uses this same expanded reader on every historical tree.

| Local date | Revision | X1 | X2 | X3 | Total unique bytes |
| --- | --- | ---: | ---: | ---: | ---: |
| Dec 12 | `5cce372fd` | 65,625 | 66,958 | 44,699 | 177,282 |
| Dec 19 | `95be7aac3` | 68,227 | 66,958 | 48,361 | 183,546 |
| Dec 22 | `f7684d46` | 68,251 | 67,036 | 48,642 | 183,929 |
| Dec 24 | `69d3024d` | 68,937 | 67,036 | 48,718 | 184,691 |

The percentages measure reproducible references to code and data.
They exclude the USA X1 revision 1.1 traces, notes without ranges,
bulk asset transfers, unsupported receipt formats and outside symbol
collections. A digest verifies the referenced bytes. It cannot establish
how many branches are understood or how faithfully an implementation
reproduces them.

### All local sources

Run `python -B tools/parity/audit_research_symbols.py --all-local` with
the same three images. This mode never opens another repository. It uses
the JSON receipts above, the managed tests below, a [reviewed list of
Markdown and object records](https://github.com/sharivan/XSharp/blob/master/tools/parity/local_research_ranges.py)
and the tracked [code catalogs](https://github.com/sharivan/XSharp/tree/master/MegaEDXCore/Research). All gains are
additional unique image bytes after the preceding columns. The snapshot
is `09a8b17a`.

| Game | JSON and managed assertions | Other local records added | Local catalog code added | Total unique bytes | Image share |
| --- | ---: | ---: | ---: | ---: | ---: |
| X1 | 82,149 | 3,129 | 12,654 | 97,932 | 6.226% |
| X2 | 90,007 | 9,306 | 17,367 | 116,680 | 7.418% |
| X3 | 73,444 | 3,886 | 4,859 | 82,189 | 3.919% |
| Total | 245,600 | 16,321 | 34,880 | 296,801 | 5.661% |

The 31 additional range checks use 13 notes, the Creeper source fixture
and the Ride Armor controller records. They include routine-local data
and the reviewed Launch Octopus decision tables. The catalogs contribute
1,410 revision-checked symbols tagged `Code` from 20 files. Other tags,
unhashed symbols and bulk art transfers do not enter this supplement.
The subtotal before catalogs is 261,921 bytes (4.996%). Some catalogs
also ship in HunterBaseStudio. The location of a review establishes its
availability in XSharp. It does not establish exclusive authorship.

An independent pass merged sorted file intervals for the same inputs.
Applying the same scope to historical trees gives these comparisons.

| Local date | Revision | X1 | X2 | X3 | Total unique bytes |
| --- | --- | ---: | ---: | ---: | ---: |
| Dec 12 | `5cce372fd` | 65,880 | 66,958 | 44,699 | 177,537 |
| Dec 19 | `95be7aac3` | 76,064 | 92,468 | 61,273 | 229,805 |
| Dec 22 | `f7684d46` | 92,599 | 116,033 | 62,393 | 271,025 |
| Dec 24 | `5fdeceffc` | 97,932 | 116,328 | 82,189 | 296,449 |
| Dec 24 | `09a8b17a` | 97,932 | 116,680 | 82,189 | 296,801 |

Since December 22 the coverage gains were 5,333 bytes in X1, 647 in X2
and 19,796 in X3. The final 352 new bytes came from the Wire Sponge
platform controller and contact tests. Additional tests for behaviors
within already covered ranges can leave this metric unchanged.

### Documentation and managed test layer

Run `python -B tools/parity/audit_research_symbols.py --xsharp-only --include-tests`
to include gameplay code and data referenced directly by C# tests. The
[reviewed list](https://github.com/sharivan/XSharp/blob/master/tools/parity/managed_research_ranges.py) names 40
test files and the specific methods and ranges. The audit reads the
SHA-256 assertions from those methods, verifies each slice against the
selected USA revision and forms a union with the JSON receipts by physical
offset. It does not run the C# tests. No external catalog, animation atlas
or audio sample bank is needed.

| Game | Assertions | Bytes in tests | Already in JSON | Additional bytes | Combined unique bytes | Image share |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 32 | 13,803 | 591 | 13,212 | 82,149 | 5.223% |
| X2 | 81 | 23,980 | 1,009 | 22,971 | 90,007 | 5.722% |
| X3 | 93 | 25,635 | 909 | 24,726 | 73,444 | 3.502% |
| Total | 206 | 63,418 | 2,509 | 60,909 | 245,600 | 4.684% |

The 206 assertions cover 202 distinct ranges. Each is checked against
the pinned image even when the original test relies on its loader or
environment to select a revision. The combined result is a lower bound.
It excludes unsupported test patterns and files outside the reviewed list.

For comparison the earlier reader at `4c81040c` used 37 files and 195
assertions. It omitted the Gator timer, the Wire Sponge supports,
the Toxic Seahorse transition and two visibility checks. The following
historical table keeps that earlier scope throughout.

| Revision | Matches | X1 | X2 | X3 | Total unique bytes |
| --- | ---: | ---: | ---: | ---: | ---: |
| `5cce372fd` | 0 | 65,625 | 66,958 | 44,699 | 177,282 |
| `95be7aac3` | 92 | 72,935 | 81,636 | 52,969 | 207,540 |
| `f7684d46` | 163 | 76,816 | 89,220 | 54,441 | 220,477 |
| `69d3024d` | 195 | 82,149 | 89,515 | 73,280 | 244,944 |

Of the 24,467 additional bytes since December 22, 18,839 came from X3,
5,333 from X1 and 295 from X2. The earlier December 24 snapshot
`5fdeceffc` already had the same 244,944 bytes. Further work on previously
covered code, such as checking actor lifetimes, leaves these totals unchanged.

### Separate measures of behavior

| Game | Actor review notes | Type 2 records in maps | Distinct placed selectors | Object IDs with at least one supported placement in the sample | Integrated stage and fortress fights |
| --- | ---: | ---: | ---: | ---: | ---: |
| X1 | 32 | 417 | 26 | 4 of 4 | 10 |
| X2 | 34 | 529 | 17 | 3 of 6 | 8 |
| X3 | 37 | 673 | 17 | 4 of 7 | 12 |

- The [actor index](enemies/native/review/index.md) covers 100 of the
  [104 historical entries](enemies/native/conversion-progress.json).
  The other three notes cover Hanging Rock, Hell Crusher and Rolling Rock.
  Ball De Voux and Crusher have separate evidence. Road Attacker remains
  incomplete. Ray Trapper was a misidentified X3 event. Scrap and Scrap
  Robo still [stay idle](enemies/generic-idle-policy.md). The historical
  ledger has zero actors certified for complete native runtime parity.
- The [event inventory](levels/native-event-handlers.md) identifies 35
  dispatch entries per game. Its 1,619 placements use 41 event streams
  in 40 packages. The [runtime route matrix](levels/type2-runtime-coverage.md)
  maps 38 of 60 placed selectors directly, accounting for 1,560 of 1,619
  records. It separates three shared, two partial and 17 open selectors.
  The three targeted reviews cover four selectors each
  in [X1](levels/x1-event-review.md), [X2](levels/x2-event-review.md) and
  [X3](levels/x3-event-review.md). Other reviews cover specific branches.
  The remaining work includes confirming secondary actions and their
  timing on every route.
- The [object sample](objects/README.md) covers only 17 IDs. The
  [fight inventory](bosses/README.md) counts 24 Mavericks and six
  fortress fights once each. These are availability measures.
- The [whole-movie registry](parity/verified-movies.json) is empty.
  Certification requires an independent comparison at the initial state
  and every update, including the camera, player, all visible and hidden
  entities, animations and other controller state.

## Reproducible evidence inventory, 2026-12-22

Run `python -B tools/parity/audit_research_symbols.py --studio ../HunterBaseStudio`
with the headerless USA images specified by `XSHARP_TEST_ROM_X1`,
`XSHARP_TEST_ROM_X2` and `XSHARP_TEST_ROM_X3`. The audit checks image
revisions and every selected byte range. It folds LoROM mirrors and counts
overlapping file offsets once per game. Results include code and data.

| Game | Studio symbol entries | With range digest | XSharp spans | Unique bytes in union | Image bytes | Image share |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 1,075 | 1,064 | 558 | 114,920 | 1,572,864 | 7.306% |
| X2 | 1,280 | 1,208 | 573 | 102,115 | 1,572,864 | 6.492% |
| X3 | 1,113 | 1,113 | 300 | 89,242 | 2,097,152 | 4.255% |
| Total | 3,468 | 3,385 | 1,431 | 306,277 | 5,242,880 | 5.842% |

The earlier 222,378-byte result used a smaller set of receipt formats.
Reading previously recorded data accounts for 63,338 additional unique bytes.
After overlap removal the Buffalo turbine catalog adds 655 unique bytes
and the Victoroid review adds 1,502 more across 24 new symbols, including
320 bytes for the contact damage and impact paths. The Tombort review
adds 1,492 unique bytes across 34 additional symbols and two XSharp spans.
The Notor Banger review adds 742 unique bytes across 15 new symbols.
Hotareeca adds 1,878 unique bytes across 24 symbols and two XSharp spans,
including the common room defeat and palette task timing.
Meta Capsule adds 18 symbols for the mount, weapon responses, debris
and spark behavior. Only 89 bytes fall outside previously recorded ranges.
Hangerter and the suspended Chimera add 617 unique bytes across 21 symbols,
including the linked spawn and the separate vehicle unlock routine.
The shared Ice and Iwan De Voux review adds 11 symbols and 346 unique bytes
for contacts, effects and drops. Following the effect dispatch and the
first landing through the shared terrain routines adds another 13 symbols
and 311 unique bytes. The Mine Tortoise review adds 27 Studio symbols
and two XSharp spans for a combined increase of 1,544 unique bytes,
including the mine damage row and the surface effect dispatch.
Reviewing the shared bubble motion, allocation, retirement, and splash
sound queue adds a further eight symbols and 180 unique bytes.
Mud Pourer adds 24 symbols and 755 unique bytes covering the body, contact,
floor probes, drops, puddle and animation scripts.
The Wild Tank shell review adds 19 symbols and 1,336 unique bytes for the
shared two-axis collision dispatch, material tables and slope handlers.
Drimole-W adds 10 symbols and 168 unique bytes covering patrol probes,
contact order, fragments, wall effects and drop selection.
Tracing the two drilling effects through their dispatch entries, motion,
frame clock and RNG adds 10 symbols and another 100 unique bytes.
The level binding, graphics descriptor, frame pointers and two effect
part lists add five symbols and 103 unique bytes.
Ganseki Mine adds 31 symbols and 1,263 unique bytes including the terrain
response, shake clocks, smoke dispatch, receiver and replacement paths.
The Ganseki Carrier cargo, exhaust, defeat and replacement review adds
28 symbols and another 981 unique bytes. Four stage resource records for
the carrier and mine atlas checks add four symbols and 24 unique bytes.
The Tunnel Rhino hanging rocks add 21 symbols and 1,666 unique bytes
for the receiver, projectile, animation, parts and foreground patches.
The independent rolling rocks add 25 symbols and 1,432 unique bytes
covering activation, motion, terrain patches, chips and shattering.
Hell Crusher adds 38 symbols and 3,377 unique bytes covering entry, movement,
attached parts, drill projectiles, animation scripts and weapon reactions.

The Studio input covers top-level `symbols` arrays in the three games'
Research JSON directories. Only entries with SHA-256 contribute bytes.
Tracked XSharp documentation contributes `spans`, `sourceSpans`, `source`,
`tables` and hashed `controlEntry` ranges at the root or inside individual
`games` and `entries` records. Each block identifies its ROM revision, with
explicit game overrides on comparison rows. The audit verifies encoded bytes,
lengths and hashes when present. SPC addresses must trace to an unambiguous
upload in the same receipt. Only the selected bytes count toward coverage.
Other revision rows, prose, inline tests, source packets in other formats,
and unstructured findings are outside this measurement. The ordinary
[actor index](enemies/native/review/index.md) separately lists 32 X1, 34 X2
and 34 X3 reviews. A review can be partial.

The percentages describe only these reproducible byte references. A range
may include unused data and unreviewed branches. Equally, code understood
through other evidence may be absent. The [whole-movie registry](parity/verified-movies.json)
is still empty. No percentage of all understood behavior is inferred.

## Historical assessment, 2026-12-12

There is no audited percentage of understood original-game logic for X1,
X2 or X3 in XSharp or in the union of the public projects surveyed here.
Records preserved from prior sessions are included through the current
checkout. Conversations not preserved here were not comprehensively searched.

The current checkout has 176 JSON paths matching docs/**/*source*.json.
This is a filename inventory, not a count of unique reviewed routines.
The regression inventory records 99 historical validation receipts:
42 mapped-partial, 54 pending, 3 review-stale. None of these proportions is
a percentage of the ROM or of game behavior. See
[the inventory](development/regression-inventory.json).
The native event inventory records 105 type2 roots and 1619 placements
across 41 maps. It explicitly leaves semantic review pending.

## Public structural metric

The pinned DiztinGUIsh import records classified ROM bytes as X1 95.14%,
X2 4.62%, X3 7.60%. It identifies 85569, 32462 and 70916 instructions,
respectively, with 9374, 1 and 1 nonempty labels. This describes the
pinned revision b60813ef4785a2f87b1f601e4f8a2be0ee38d9a4, not a live
measurement of the union of every project. Classification includes data.
X1 includes 744 code labels and 3984 RAM labels. Recorded CPU modes and
instruction boundaries do not establish semantic correctness.

Source checked on 2026-12-12:
https://github.com/mstan/MegaManXSNESRecomp/blob/main/symbols/README.md

The X2/X3 ports use the same upstream metadata; their counts cannot be
added as independent discoveries. Static recompilation can use interpreter
fallback, so a working executable does not imply complete understanding.
The X3 coverage survey explicitly limits stage-loader observations.
https://github.com/mstan/MegaManX2Recomp
https://github.com/mstan/MegamanX3SNESRecomp
https://github.com/mstan/MegamanX3SNESRecomp/blob/master/docs/COVERAGE_2026-10-18.md

Additional surveyed public work:
https://github.com/bogaa/dizProjects
https://github.com/MarkAlarm/MMX1-Disassembly
https://github.com/FredYeye/Mega-Man-X-Disassembly
https://github.com/justin3009/MMX3-ZeroProject

FredYeye describes the X1 project as incomplete and excludes sound code/data
and other data. Zero Project supplies substantial X3 modification sources,
but no percentage denominator comparable to the DIZ classification metric.
This survey does not claim exhaustive discovery of every public project.

A meaningful semantic percentage requires revision-specific unique code/data
ranges, deduplicated source provenance, a complete denominator, and distinct
statuses for identified, understood, implemented and behaviorally verified.
This assessment does not assign invented global percentages.
