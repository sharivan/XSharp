# Pose transfer programs

A pending image at actor +17 selects a list through the word at +31. This audit expands the [listed writers](../native-code/README.md) across bounded tables. It stops at the queue. The [sprite assembly inventory](../native-sprite-assemblies/README.md) concerns piece positions and assembly IDs. These tables describe the separate transfer requests.

| Game | Tables | With store example | Pose slots | Lists | Empty lists | Descriptors | Control bytes | Opaque ROM bytes at base zero |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| [X1](x1.md) | 36 | 20 | 719 | 232 | 25 | 420 | 3,563 | 75,840 |
| [X2](x2.md) | 47 | 27 | 762 | 285 | 34 | 499 | 4,552 | 148,512 |
| [X3](x3.md) | 42 | 27 | 1,314 | 461 | 36 | 937 | 8,286 | 297,568 |

## Bounds and evidence

The first local list bounds a contiguous run of little-endian relative words, at most 128 entries. Wrapped sums can point into a previous table’s lists. Every local record must fit between adjacent list starts. A zero count on entry consumes one byte. A nonempty list ends on bit 7 of its last byte. Gaps between reviewed regions remain open. The X3 patch directory at 05:E739, for example, belongs to a different consumer.

A store example proves a value assigned to +31 under the stated entry widths. It does not prove every slot is used. Tables without one are candidates supported by their contiguous layout, relative addresses, complete lists and successful controlled execution. Record an initializer and pose-producing animation before promoting a candidate to a live association.

A compatible list can have multiple consumers. The all-slot sweep runs the queue writer under controlled inputs. The [seven X2 Cx4 tables](../native-code/x2/x2-shared-08ca5c.md) at A4B1h, A4C1h, A4C9h, A4D1h, A4D9h, A548h and A6D9h also have direct chip writes. See the [Crystal Snail shell](../native-code/x2/x2-service-07bdc6.md) for A49Ch and the [X3 stage preview](../native-code/x3/x3-shared-03822d.md) for F6EAh. Use those consumers to reproduce the specific actor or screen.

The [coverage ledger](../../reverse-engineering-coverage.md) counts the physical union of control structures and source intervals. For data, the model fixes the base word at 7F:81FE to zero. Only mapped, bank-local ROM inputs of complete requests contribute. The probes check the addresses and lengths. They never execute DMA or render tiles.

## Queue behavior

The input is native mode, M8 and X8, decimal clear, an actor direct page and a data bank of 86h on X1 or 06h otherwise. A clear pending bit skips processing. A set bit is cleared even for an empty list. The resource byte at +10 selects a word at 7F:8000 plus twice the ID. The low seven bits at +17 select a relative word in bank 85h or 05h. The selected source word wraps independently of its bank after adding the resource base.

Each job at 0500 plus the queue cursor stores 80h, a VRAM word, byte length, source word and source bank. Multiply the count by 16 for length. Its integer half adds to the budget byte at 1F25h or 1F38h. Each job advances the cursor by eight, published only after the last record at 00A3h or 00A4h. The last PLP restores entry flags. The serviced path installs a fixed return DB via PLB. No capacity check is inferred from the harness limit.

X1 uses five bytes per descriptor, with seven destination bits shifted left eight. X2 and X3 use six with a 15-bit destination word. All add 16 times actor +18 to the destination. The alternate X3 entry 04:BC95 also sets bit 12 of that adjustment.

## Managed comparisons

The X2 `X2SpriteGraphicsControl.Step` reader matches all bounded requests at the two tested settings. The embedded `X2PlayerGraphicsData.Bank05` also matches all 112 player poses at 05:9609. The existing Gap Jumps capture covers 4,185 callback pairs. The CPU replay checks the carried cache, pose flag and all 2,097 ordered requests totaling 883,648 bytes. Video frame 2,185 has no callback row. No timing or visual match is claimed.

With the real X1 and X3 `EnemyExtractor` list-address expressions and a single injected relative word, X1 pose 06 at 85:A929 attempts 86:A7B4 while the CPU uses 85:A7B4. The X3 reader rejects eight wrapped poses across 05:D334 and 05:DB47. The probe isolates the pointer calculation with empty dependencies. Actual exporter use of these particular tables remains open. For X2 the 16-bit wrap in the request model agrees with the CPU.

## Reproduction

Run `python -B tools/parity/native_pose_programs.py`. Add `--execute-all` to run every pose with zero adjustment and again with page FFh, source base FE34h, queue cursor 58h and budget FEh. The second X3 run also uses 04:BC95. Add `--compare-managed` to include both runs and the local .NET 9 readers. Use `--write` to regenerate. The callback replay is in `tools/parity/test_native_pose_cpu.py`. The address lookup accepts `python -B tools/parity/native_lookup.py X3 --bus 05:D382 --evidence`.
