# MegaManX2Recomp overlap audit

Source inspection on 2026-11-07, prompted by the user's request to check existing
work before expanding the XSharp timing implementation.

## Pinned inputs and validation scope

- [MegaManX2Recomp](https://github.com/mstan/MegaManX2Recomp/tree/622aa882881a07c8238ce17a14381c7d75a979d7): `622aa882881a07c8238ce17a14381c7d75a979d7`.
- Its [snesrecomp submodule](https://github.com/RetroPortingToolKit/snesrecomp/tree/93fc677a2a9b688751d575ed1232343d83d3d2c0): `93fc677a2a9b688751d575ed1232343d83d3d2c0`.
- The [declared ROM](https://github.com/mstan/MegaManX2Recomp/blob/622aa882881a07c8238ce17a14381c7d75a979d7/README.md) SHA-256 is `F3246755F608A1E1DC9C848B61DA3B824C7853B29B3BE40DF6FC7F2793A887ED`.
  Hashing the local X2 USA ROM produced the same value.

This audit inspected the tracked source and dependency revision. It did not build
or run that project, import its native states, or replay `Gap Jumps.bk2` there.
The indexed repository searches for `Gap Jumps`, `Aclanda` and `Scriver` returned
no matches; this is a bounded search finding, not a claim about every untracked
generated file or private trial.

## Existing work worth using

The project already contains a working original-code execution route. Its
[X2 runtime](https://github.com/mstan/MegaManX2Recomp/blob/622aa882881a07c8238ce17a14381c7d75a979d7/src/x2_rtl.c#L1-L12)
boots the real RESET vector and interprets uncovered ROM code. Generated/AOT
coverage is layered over that route. It deliberately has no handwritten host
task scheduler: the original game's scheduler executes as game code.

| Area | Existing implementation | Implication for XSharp |
| --- | --- | --- |
| Player, enemies and RNG | Original instructions execute through the shared CPU bridge. | Useful as original-code execution evidence; it is not a collection of independent C# gameplay controllers. |
| CPU bus and internal clocks | [Interpreter](https://github.com/RetroPortingToolKit/snesrecomp/blob/93fc677a2a9b688751d575ed1232343d83d3d2c0/runner/src/snes/interp_bridge.c#L2643-L2703) tracks actual bus transfers and remaining internal cycles; [paced AOT accessors](https://github.com/RetroPortingToolKit/snesrecomp/blob/93fc677a2a9b688751d575ed1232343d83d3d2c0/runner/src/cpu_state.c#L745-L754) do per-access accounting. | Consult this implementation before growing another general CPU timing engine. Its current runtime must be distinguished from older approximate helper documentation. |
| NMI and IRQ | Original vectors enter WRAM trampolines and the relocated driver; IRQ delivery checks the I flag. | Confirms the same driver layout observed locally; useful for interpreting the real control flow and pending-update behavior. |
| DMA and refresh | Shared runtime already charges both. | Relevant reference, with the precision differences below; not a direct substitute for the measured compatibility models. |
| CX4 | [Instruction-level HG51B implementation](https://github.com/RetroPortingToolKit/snesrecomp/blob/93fc677a2a9b688751d575ed1232343d83d3d2c0/runner/src/snes/cx4.c), plus [documented synthesized internal tables](https://github.com/mstan/MegaManX2Recomp/blob/622aa882881a07c8238ce17a14381c7d75a979d7/docs/CX4.md). | Strong existing candidate for studying native OAM processing and coprocessor wait times. Avoid designing another CX4 emulator from scratch. |
| Diagnostics and replay | [MMX2REPLAY](https://github.com/mstan/MegaManX2Recomp/blob/622aa882881a07c8238ce17a14381c7d75a979d7/src/mmx_replay.c) records checkpoints and checks WRAM/CGRAM/OAM/VRAM hashes. | Useful comparison architecture and possible additional diagnostic runtime; its format is not a BizHawk BK2 native state. |
| Disassembly discovery | [DiztinGUIsh metadata](https://github.com/mstan/MegaManX2Recomp/blob/622aa882881a07c8238ce17a14381c7d75a979d7/symbols/README.md) includes instruction modes and boundaries; generated C stays outside Git. | Useful for static discovery and intermediate C generation. The documented X2 import has only one semantic label, so entity naming/control-flow review remains necessary. |

The current interpreter explicitly totals observed bus work plus six clocks for
each remaining internal cycle. Therefore the older `instr_master_cycles`
first-cut combiner in the Python recompiler is not, by itself, evidence that the
current interpreter uses that approximation. The actual execution path was
checked before drawing the following narrower conclusions.

## Timing differences relevant to Gap Jumps

1. **X2 host frame budget.** [`RunOneFrameOfGame`](https://github.com/mstan/MegaManX2Recomp/blob/622aa882881a07c8238ce17a14381c7d75a979d7/src/x2_rtl.c#L95-L130)
   uses `1364 * 262` clocks from the current CPU time and injects NMI at the next
   host-frame entry. The shared [beam implementation](https://github.com/RetroPortingToolKit/snesrecomp/blob/93fc677a2a9b688751d575ed1232343d83d3d2c0/runner/src/snes/snes.c#L396-L414)
   also advances fixed 1364-clock lines. This differs from retaining the actual
   beam phase and the odd NTSC short scanline in the XSharp clock component.
2. **DMA setup/resumption.** The [general-DMA charge](https://github.com/RetroPortingToolKit/snesrecomp/blob/93fc677a2a9b688751d575ed1232343d83d3d2c0/runner/src/snes/snes.c#L843-L878)
   is a fixed 12-clock base plus eight clocks per enabled channel and eight per
   byte. It does not select setup/resume alignment from the live divider and the
   halted CPU-cycle length. As a formula comparison, a single 544-byte transfer
   charges 4,372 nominal clocks there; the locally measured native contexts need
   4,376 or 4,384 before refresh. This comparison is a source-level inference,
   not a runtime failure reproduced in MegaManX2Recomp.
3. **Refresh placement.** [`snes_refresh_charge`](https://github.com/RetroPortingToolKit/snesrecomp/blob/93fc677a2a9b688751d575ed1232343d83d3d2c0/runner/src/common_cpu_infra.c#L872-L909)
   accumulates work and adds 40 clocks per 1364-clock batch. It does not place
   refresh at the native revision-dependent horizontal position. XSharp's
   separate component currently tests that physical placement against 11,999
   original instruction intervals.

These are reasons to validate the proposed reference against the original
BizHawk capture, especially around the lost update at 2185. They do not diminish
its existing gameplay functionality or prove that its output diverges in this
specific movie. No cross-project movie run has been performed by this audit.

## Implementation direction

- Use the pinned runtime, CX4 implementation, disassembly metadata and generated
  C path as additional references before translating further original routines.
- Preserve the ROM/BizHawk trace as the acceptance reference. A playable port or
  a deterministic replay within one runtime does not establish cross-runtime,
  frame-by-frame equivalence.
- Keep XSharp's semantic gameplay, player physics profiles and optional strict
  execution compatibility separate. Embedding the entire original-ROM interpreter
  as ordinary gameplay would change the general-purpose engine architecture.
- Retain measured, device-independent compatibility adapters where the engine
  still needs them. Avoid expanding them into a duplicate general SNES emulator.
- Evaluate code reuse per component. The project/framework roots declare
  PolyForm Noncommercial, while the CX4 source identifies its ares/ISC origin.
  XSharp's root license is MIT. This audit imports no external implementation
  code and makes no license-compatibility determination for a future import.

The pending acceptance remains [autonomous Gap Jumps cadence](physics-scene-parity.md).
CPU/decompression/refresh and NMI work components still require engine-owned queue
generation, task replacement/context handling and an independently derived task
start phase. This repository is now part of that investigation's reference set.
