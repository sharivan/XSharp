# Timed actor scripts and relative branches

The three games use a one-byte group, a one-byte selector and a countdown. A group addresses a directory of relative words. These select the scripts whose current pose can feed [pose transfers](../native-pose-programs/README.md) and the [sprite assembly readers](../native-sprite-assemblies/README.md). No frame images or tile data are included.

| Game | Groups | Tables | Group and selector pairs | Row starts | Timed rows | Full countdown calls | Open paths | Verified bytes |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| [X1](x1.md) | 176 | 157 | 1,631 | 1,194 | 4,518 | 42,445 | 1 | 18,688 |
| [X2](x2.md) | 182 | 151 | 2,432 | 1,597 | 5,038 | 46,052 | 1 | 21,898 |
| [X3](x3.md) | 215 | 164 | 2,892 | 1,690 | 5,774 | 149,073 | 1 | 24,607 |

## Directory and clock contract

The earliest group pointer ends the long-pointer array. Each selector table is bounded by the next table or the first known script start, whichever comes first. X3 has adjacent tables sharing later script space at 3F:CB64 and 3F:CC74, and again at 3F:D09E and 3F:D0E8. Slot counts are structural. Some groups share a whole directory. Unique row starts in the table above count distinct selector targets. Timed rows also include successors.

The selector enters with a valid actor direct page and the selector in A low. PHP and PHB save status and DB. REP #30 widens the accumulator and index registers. Actor +16 selects the long pointer at three times the group. The selector is masked to eight bits before doubling. Its relative word adds to the table within the supplied bank. The result becomes actor +14 as a 16-bit word. Loading a row writes duration to +13, flags to +0F and the image with pending bit set to +17. PLB and PLP restore DB and status before RTL.

The advance routine saves status and DB, forces M8 and X8 and decrements +13 first. A nonzero result leaves the pointer, flags and current image unchanged. At zero it uses a fixed script bank, AFh, 2Fh or 3Fh, with a 16-bit accumulator. The next address is three bytes past the current row. If bit seven of +0F is set, add the word stored there to that address. Lower event bits can be consumed without changing this branch. A zero duration takes 256 calls. Ticks here count visits to the routine, independent of pauses, culling or controller resets.

## Frame list boundaries

| Game | Distinct in-list group and pose pairs | Pairs using a different list | Clock groups without a bounded sprite list |
| --- | ---: | ---: | ---: |
| X1 | 3,411 | 11 | 0 |
| X2 | 3,995 | 40 | 6 |
| X3 | 4,601 | 51 | 28 |

The controlled draw probes leave the group unchanged. All listed crossovers use a pointer in another bounded list, with both values of the pending bit. The actual actor can change +16 or +17, suppress drawing or never invoke that selector. No automatic reassignment of a sprite or activation of an idle actor follows from this inventory.

## XSharp comparison

`NativeSpriteAnimation` in XSharpShared agrees on the projected address, remaining duration, flags and masked frame for every stepped path. It exposes a seven-bit image. The 65C816 also sets bit seven as a request to the graphics code. The graph records that separate side effect in the CPU checks. No rendering or elapsed frame count is inferred.

`EnemyExtractor/NativeAnimationExtractor.cs` accepts at most 128 selectors in one extraction. Five X2 groups use the 133-word table at 2F:A222. Six X3 groups use the 136-word tables at 3F:CB64 and 3F:CC74. The CPU selector handles all these offsets. The .NET test verifies the argument rejection on these eleven complete requests and compares every entry on the other fully bounded groups. One group per game with an open path is excluded from that extractor comparison. A separate step-by-step check stops at the last verified row.

## Reproduction

Run `python -B tools/parity/native_animation_graph.py` to verify the documents. Add `--execute-all` for all selector pairs, a full countdown for every distinct row, a second step with event bits cleared at each resolved transition, and the assembly crossovers. Add `--compare-managed` to include the actual C# implementations via a temporary .NET 9 project. Use `--write` to refresh. Only the smaller regression suite contributes to the [isolated execution ledger](../cloud-reviews/execution.md).
