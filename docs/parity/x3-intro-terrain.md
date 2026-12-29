# X3 Intro terrain events

The USA stage 00 stream has four type 3 [$20 sections](native-code/x3/x3-actor-20.md)
and seven [$21 wall panels](native-code/x3/x3-actor-21.md). The enemy registry
formerly had no factory for either selector. Each now keeps an enemy slot
through its invisible wait and releases directly, without rearming the marker.

## Ceiling

At $3F:E45C the signed difference is section X minus player X minus 72.
An integer distance of 72 still waits. At 71 and after passing the section
the same branch requests two small effects, then enters a 16-visit shake.
On 15 of those visits, XOR 7 changes the integer Y only. At zero the section
restores Y and replaces six cells, without submitting an image. The previous
submission flag survives for the next contact check at $04:CB31.

Each fall step adds 64/256 pixel per visit to the downward speed before
integrating. The first 21 steps issue smoke pairs on steps 5, 6, 13, 14
and 21. On subsequent visits the section samples the foreground 16 pixels
below its center until the low seven material bits are nonzero. At the
first authored section, the CPU and engine both reach Y = 1717 + 192/256
after 37 steps. The next visit starts a 32-tick vertical shake without
moving. The following visit requests four fragments and releases the slot.

The scripted subtype instead waits for 60 visits. Before expiry, even
gameplay-counter values allow one smoke request. The two random coordinates
are drawn only when a slot is available. The shake lasts 30 visits and
does not check player contact. The producer at $03:AC2D is a separate
part of the opening scene. The four placed markers all use subtype zero.

## Mine impact

A mine reversing at a side wall sets the shared impact bit and starts a
two-visit countdown at $07:C92B. The same visit already consumes one count
at $07:C87A. A new panel clears the shared bit and a waiting panel that
has already observed it keeps its own countdown. The activation visit
submits through the hidden class. The next 32 visits include the zero
count. On the 33rd, the signed decrement underflows, four fragment
requests consume their orientation draws, and patch 2 replaces a 6 × 4
region even if no effect slots remain.

## Evidence and limits

* [CPU controls](../../tools/parity/test_x3_intro_hazards.py) execute the
  actor entries, mine write and clear, child smoke dispatch, movement,
  terrain lookups and patches from the local X3 USA image.
* [Managed controls](../../XSharp.Tests/X3IntroHazardTests.cs) exercise
  both factories, the upper distance boundary, the stage 00 foreground,
  seeded smoke, the mine's actual side collision, pulse expiry and reset,
  effect scarcity, queues and direct retirement.
* [Local build extraction](../../build/StageEffectResources.targets) reads
  groups $42 and $44, the two ordinary palettes, the intact poses and four
  fragments per group. Transfer $47 leaves a gap after tile 14 before the
  final eight tiles. The reader checks the transfer list and both resource
  digests. No binary data or runtime cartridge dependency is added.

The six supplied X3 movies cover other stages. These controls do not
verify the full Intro, the scripted producer, overlapping parts in the
live OAM order, or the final pixels in BizHawk. A scene comparison still
needs the original route at normal speed with BSNES, sound disabled, a
256 × 224 picture and 8:7 aspect.

```sh
export XSHARP_MUTE_AUDIO=1 XSHARP_TEST_AUDIO_DEVICE=0
(cd tools/parity && python3 -B -m unittest test_x3_intro_hazards)
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X3Intro|FullyQualifiedName~GansekiMine|FullyQualifiedName~GansekiCarrier|FullyQualifiedName~HangingRock|FullyQualifiedName~RollingRock'
```
