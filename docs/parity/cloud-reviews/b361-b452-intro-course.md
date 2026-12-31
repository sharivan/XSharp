# B361, B451 and B452. Controller-only route through the X3 Intro

## Why another test

The [Mac room and bank checks](b361-mac-engine.md) exercise actual artwork
and the gate after seeding an approach to the room. The [Maoh fight](b362-maoh-floor.md)
compares a controlled combat seed with the CPU and checks the rest of the
sequence. Neither test could catch an earlier impact still displacing an
actor in the following room.

`X3IntroCourseTests` loads the packaged X3 Intro at the opening flight
or checkpoint 1 and plays to the stage completion callback. Each starting
point runs with original and dynamic slots. After loading, every transition
is driven by controller buttons. No actor is moved, no seed or clock is
installed, and all damage goes through player or enemy attacks.

## Reproduction and cause

The first run from the flight with dynamic slots arrived at the room with
the panel closed, the horizontal limits at 6144 and the logical camera at
(6144, 512). The visible foreground was still (6147, 512). Mac used its
normal 176-pixel offset from that origin and appeared at X=6323. The
[reference room measurements](b361-mac-room.md) place the viewport at
6144 from visit 176 through the linked pair. The two checkpoint runs did
not inherit this pulse.

The earlier wall impact had terminated. The camera actor list was empty.
`EffectCameraLeftTop` had sampled the three-pixel pulse during a prior
effect. When neither rendering nor a later effect sampled the new scroll,
the cached offset outlived the source. The controller pass in X3 now
samples a pending foreground before advancing the next set of actors,
as the existing X1 path does. The change leaves the nominal camera,
the horizontal limits, all actor offsets and X2 handling intact.

The paired checkpoint 2 test starts independent ten- and six-tick
horizontal and vertical impacts. One pass draws all twelve updates with
memory textures. The other draws only update 2, counted from zero, with
both offsets at +3. The live offset is (3, 3) on updates 0 and 2,
(3, 0) on 4 and 6, and zero otherwise. The test checks the live offset,
the foreground published for the next controller phase, the end of the
impact and the fixed camera. The headless view retains the preceding
sample until the next pass. A draw publishes the current sample.

## Playable coverage

* X enters the capture, Zero receives 28 HP, climbs to the ladder, crosses
  the second shaft and enters the room. The test observes the panel, the
  locked exit, the camera and the active Mac with 32 HP.
* After Mac dies, the holder remains alive at 5 HP and the exit stays
  locked. Two hits from a wall jump take it through 2 HP to destruction.
  The rescue displays message `$3B`, restores X at 16 HP and unlocks the exit.
* X reaches checkpoint 2 and the last door. With the pad released the game
  moves X to the center before the giant rises. Input remains locked through
  the rise. Control returns with the boss gauge visible at 32 HP.
* The firing pattern is shared with the isolated fight. The course can
  take an earlier retreat after an opening hit or jump across the damaged
  floor on a long fight. The natural seed changes the attacks. The test
  observes Maoh's explosion, X's victory, teleport, fade and player change
  after the level callback. It does not require a particular final HP.

## Run again

Use the local X3 level, player banks and enemy assets described in the
[Intro setup](b361-mac-engine.md). From the XSharp root run

```sh
export XSHARP_MUTE_AUDIO=1 XSHARP_TEST_AUDIO_DEVICE=0
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release -p:EnableWindowsTargeting=true \
  --filter 'FullyQualifiedName~X3IntroCourseTests|FullyQualifiedName~X3MacRoomTests|FullyQualifiedName~X3MaohDoorTests|FullyQualifiedName~MaohStageTests|FullyQualifiedName~X3MovieShake|FullyQualifiedName~X1HorizontalCameraTests'
(cd tools/parity && python -B -m unittest -v test_x3_intro_return test_x3_mac_room test_x3_maoh_floor)
```

The optional managed decoder in the CPU suite also needs
`XSHARP_MAC_ROOM_DOTNET` set to the local .NET executable. A skip is a
missing check. This is a continuous playability regression and a bounded
foreground comparison. Whole-scene BK2 parity, device graphics and audible
output require their own measurements.
