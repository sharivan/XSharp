# P01. First receiver acknowledgement from the Moth starting state

The **active block** in both X2 USA entrances now has a clock
prediction with no observed comparison counts. From the saved CPU
and receiver alone, the control predicts 71,669 comparisons
for 5,771 remaining word stores, 15 final polls and 29
terminal header polls per entrance. It reaches `$00:8456` after
5,406,380 master clocks. All 23,138 groups match
their first and last clocks and visit counts (89,063
individual visits). Both predictions finish before the tool opens
the callback logs. The earlier [CPU model](p01-moth-transfer.md)
uses external counts as a control. The [remaining mode changes](p01-moth-modes.md)
are now independently predicted through the first admission.

## Rule for the engine

Use a signed 64-bit accumulator relative to the saved instant. Let
`C = 21,477,272` be the CPU frequency and `S = 2,050,560`
the frequency of the receiver's half cycles. Express CPU intervals
in master clocks times S and receiver intervals in half cycles times C.
Use an integer ceiling for the skipped reads. Do not round the
receiver phase to master clocks between requests.

1. Read the absolute CPU counter `M` and signed receiver clock `K`.
   Find the even `d` from 0 through 12 for which `(M - d) * S + K`
   is divisible by C. Here the only answer is **two**. The [CPU
   substeps](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/sfc/cpu/timing.cpp) increment the absolute
   counter two at a time and debit the receiver only at the end of
   the group. The pending taken `BNE` at `$00:83F9` (file `$0003F9`)
   has 22 − 2 = 20 clocks left. The first interrupt, including native
   entry and the long jump, reaches `$7E:2000` at +114.
2. Set `R = K - d * S`. At this saved point the receiver PC is
   `$0720` while the read for `$071D` is suspended at its midpoint.
   The CPU request has advanced one position beyond the last echo.
   The receiver Y register still equals that echo. Check these gates
   before using this rule.
3. For a changed sequence, increment the receiver's eight-bit Y.
   Add **65 × C** to R for a normal word or **129 × C** for the
   terminal header on this route. Add **4 × C** on a Y wrap.
   Call the result A, the acknowledgement time. A CPU read at
   elapsed master clock t sees it when **t × S > A**.
4. After the next low-byte write at elapsed clock w, start with
   `Q = A + 7 * C`. Select `R = Q + 16 * C * max(0, ceil((w * S - Q) / (16 * C)))`.
   This is the first receiver read at or after publication.
   Continue at step 3. A CPU write exactly at Q is visible in that
   read. A CPU read exactly at A sees the old echo. The two
   inequalities follow from [CPU synchronization](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/sfc/cpu/cpu.cpp)
   and the receiver yielding **before** it [reads or writes the port](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/sfc/smp/io.cpp).

The absolute CPU operand at `$00:83EB` is read at instruction start
plus 26 usable clocks. `STA` at `$00:83F3` publishes the low byte at
plus 30. Add refresh stalls to the actual strobe time. The CPU can
be preempted between comparisons. Time in a held handler advances
the receiver as well. If the interrupt stacks `$00:83EE`, keep
Z from the comparison that has just finished. The branch still
uses it after RTI. If it stacks `$00:83EB`, evaluate the new read
after RTI. No handler in this block changes the request.

## Receiver paths

The [receiver accesses](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/sfc/smp/memory.cpp) split port reads
into two halves. The [instruction costs](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/processor/spc700/instructions.cpp)
give the following timing with both wait-state selectors zero.
The receiver uses its own address space. These are control
positions in the supplied state, without cartridge addresses or
transfer contents.

| Receiver PC | Control flow | Half cycles |
| --- | --- | ---: |
| `$071D` to `$0720` | Finish the comparison, then take the equality branch and read again if unchanged | 16 between equal polls |
| `$071D` through `$0727` | Remaining half, branch falls through, increment Y, branch over pointer carry, compare | 25, or 29 on wrap |
| `$072A` to `$0715` | Equality chooses the ordinary word | 8 |
| `$0715` through `$071A` | Read the second port, store indirectly, then publish Y | 32 |
| `$072A` through `$074D` | The nonsequential token selects the terminal header and the zero-length branch | 104 |
| `$071A` to `$071D` | From the completed store to the next port read midpoint | 7 |

The receiver's Y wrap adds two full cycles. It is independent of
the CPU's bank carry at `$00:83E5`. Both occur in this control.
See the [65C816 listing](../native-code/x2/x2-service-008457.md)
for M8 and X16 in the comparison loop and M16 during word stores.

## Minimal boundary tests

- At the initial phase, a hypothetical CPU read at +746 still sees
  the old echo. At +748 it sees the new one. The first integral
  clock beyond A is +747. In the actual run the
  first held interrupt delays the CPU, so the first comparison
  succeeds immediately.
- Ignore only the pending two-clock debit in R and keep the CPU
  phase intact. Comparison counts change for **474** writes. The
  first difference is write 7, with 13 attempts instead of 12.
- The CPU returns to `$83DF` once, `$83EB` seven times and `$83EE`
  eight times. The 16 handlers consume no video DMA. All 15
  interruptions inside the poll loop are followed by exactly one
  further comparison in that group. The device skips one equal
  poll on 5,755 ordinary visits. The other 16 skip 30 once, 32
  thirteen times and 33 twice.
- CPU and interrupt work totals 5,247,820 usable clocks.
  The difference from elapsed time is 3,964 refresh stalls.

## State layout and scope

The [Waterbox reader](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/waterboxhost/src/memory_block/mod.rs)
writes allocation flags, dirty flags and then visible dirty pages.
Use 4 KiB pages relative to the block base. Omit `.invis` at page
`$210`. The table below is for the pinned BSNESv115+ CX4 layout.
It does not establish that another module or board uses the same
addresses.

| Page | Offset | Field |
| --- | --- | --- |
| `$22D` | `$0E8`, `$0EB` | Receiver PC and sequence counter Y |
| `$22D` | `$100`, `$108` | 64-bit receiver frequency and signed clock |
| `$5AE` | `$3FE`, `$400` | Remaining word count X and CPU source cursor Y |
| `$5AE` | `$438` | 64-bit CPU frequency |
| `$5CE` | `$498` | Absolute master counter, confirmed against both initial callbacks |

The [receipt](p01-moth-receiver.json) contains only aggregate
diagnostics and the revision and module identifiers. No receiver
RAM, input log, transfer data, savestate or frame capture is needed
for the public check. The paired controls inherit the [playback
warnings](p01-moth-transfer.json). They do not certify whole scenes.

Run `python3 -B tools/parity/native_x2_moth_receiver.py` to verify
this page. For the original controls use Python 3.14 with
`--private DIR --moth-pairs PAIRS --reference-dir ROOT`, as in
the [CPU transfer check](p01-moth-transfer.md). With all inputs,
`--write` regenerates the two public files. Keep the source inputs
and private working directories outside Git.
