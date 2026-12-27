# X2 opening sequence

[The sequence controller](../../XSharp.Gameplay.X2/X2OpeningSequenceControl.cs)
covers the US revision's first opening point and its Start interruption up
to [menu admission](x2-opening-menu.md). It starts at `$00:835C` with a
cleared opening latch. It tracks control and camera words, two kinds of
brightness work, the scene clock and the four pre-menu visits.

## Calling order

1. Keep the [port-one latch](native-code/x2/x2-interrupts.md) in the caller.
   Poll on the real input schedule, including any bypass. More than one
   poll may occur before a handler returns. A field by itself does not
   imply that a task ran.
2. Call `Advance(pad)` in the same admitted pass as `$835C`. Thereafter
   call it once per admitted [scheduler](native-code/x2/x2-boot-scheduler.md)
   pass while the controller owns the task. Supply the post-actor signal
   from `$1F36` on active scene visits. Zero means the sign bit is clear.
3. While `PendingWork` is set, run the corresponding service externally.
   Call `CompleteWork(work)` once on return. This resumes the caller in
   that pass. It can request further work immediately. The next `Advance`
   occurs only after a suspension and the next admitted pass.
4. Stop at `NeedsNextScene` if the first scene completes naturally, or at
   `Menu` if interrupted. The returned menu has already performed its
   initial brightness step. Its first choice update belongs to the next
   pass, using the same latch and the caller's existing RNG.

## Service boundaries

The [opening dispatch and point setup](native-code/x2/x2-additional-checkpoints-00.md),
[display reset](native-code/x2/x2-shared-0087af.md),
[work clear](native-code/x2/x2-shared-00859d.md) and
[common fill request](native-code/x2/x2-service-7e219d.md) isolate the
following calls. Each listed suspension consumes one scheduler count
after the service returns. The service may itself suspend or span fields.

| Pending work | Return boundary | Following suspension |
| --- | --- | --- |
| `ResetOpening` | `$889D` setup through `$86CD` | `$86D4` |
| `ResetPoint` | `$A1CC` setup through `$86CD` | `$86D4` |
| `PointList20` | `$A1E2` descriptor and list `$20` | `$A1ED` |
| `PointList04` | `$88F5` stage zero and list `$04`, then select point three | `$8905` |
| `LoadPoint` | `$8908` request, `$A1F0` common load and update flags | `$A1FE` |
| `ResetMenu` | `$905C` setup through `$86CD` | `$86D4` |
| `MenuList20` | `$907D` clears and transfers through list `$20` | `$90A4` |
| `MenuList26` | `$9260` list `$26`, once per prefix | `$9263` |
| `MenuList28` | `$9277` list `$28` | Continue to direct stores |
| `MenuDirectStores` | `$927A` cursor rewind and masked stores through `$92B1` | Continue to list `$78` |
| `MenuList78` | `$92B7` list `$78` | `$924E` |

The work clear at `$DA55` covers `$09D8..1F75`. It includes both camera
words and excludes `$09CC` and `$1FB4`. Point three is retained until the
explicit checkpoint reset at `$90B2`.

These boundaries leave the CPU cost of the clears, resource worker and
point load with the caller. They give no elapsed-time estimate. In
particular, the masked stores can span a field without a normal NMI.

## Control decisions

* The stage-zero point-three record at `$06:A5BA` gives camera Y 1536.
  `$A201` stores that target, then moves current and previous Y up by
  256 and 288. The 32-pixel approach still streams on equality. The
  following overshoot clamps both words and posts the slot-four rise.
* `$897E` and `$8994` both visit the [object pass](native-code/x2/x2-shared-008fdb.md)
  that increments `$09CC`. A negative signal posts a descent. Scene six
  checks zero before the later slot visit, even on its final actor pass.
  `$8879` tests a rising Start only after the inner handler returns.
  During setup a previously pressed Start can disappear on a later poll.
* The [menu dispatcher](native-code/x2/x2-shared-0081bd.md) cancels the
  old slot on the following pass. The [descent](native-code/x2/x2-shared-008619.md)
  now sleeps in the foreground task. Both zero and forced blank are
  observable. The shared [rise](native-code/x2/x2-shared-0085f7.md)
  retains the byte comparison carry before masking.
* [Menu initialization](native-code/x2/x2-shared-009080.md) calls the
  [transfer prefix](native-code/x2/x2-shared-009248.md) twice. Each call
  includes waits at `$925B`, `$9263` and `$9271`. Only the first continues
  to lists `$28` and `$78`. Each of the four `$913B` visits waits at
  `$9141` before the menu receives control at `$9151`.

## Regression scope

```powershell
dotnet test XSharp.Tests -c Release --filter FullyQualifiedName~X2Opening
```

The optional `XSHARP_TEST_X2_OPENING` cases share a digest-checked local
BK2 and low-WRAM reader. They check reset polls across a held pass,
the uninterrupted preload-to-interruption window and the four final
visits through admission. The input comes from the BK2. The tests locate
each window by control state and assert counter movement. They never
copy positions, inputs, slot state or timers from the reference.

These are partial control tests. The caller still owes real CPU and worker
timing, actor execution, streaming, display and stage routing. No whole
movie or visual parity follows from these checks.
