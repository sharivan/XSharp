# P04 X3 command queue at the display boundary

The ordinary continuation uses the low byte of the command at
$09A2 + read to select the CPU branch at $7E:2409. The test starts
with the idle ring at the saved cursors, advances the stage and
checks both cursors and every pending selector before publishing.
It checks again against the recorded display after the message
task. A positive port response then retires at most one request.
An empty queue needs no response. A negative response leaves a
pending request intact. Missing evidence for a pending request
fails the check, as does an attempt to overrun the ring.

| Route | Stage cues observed | Before the message task | Later text requests | Queue requests | Retired on the ready path |
| --- | ---: | ---: | ---: | ---: | ---: |
| Heart Tank | 18 | 20 | 0 | 20 | 20 |
| Neons | 55 | 62 | 0 | 62 | 62 |
| Climb | 112 | 107 | 23 | 130 | 130 |
| Total | 185 | 189 | 23 | 212 | 212 |

The first column counts callbacks from the muted host. The other
columns describe the independently timed command queue. Sending
every host cue straight to the ring first diverged at Heart Tank
65, Neons 46 and climb 100.

* $04:896B and $04:8852 are the slide and kick entry visits. The
  kick precedes its host impulse by two updates. The landing path
  at $04:85D5 also covers the upward transition directly to walking.
  A buffered arm impulse need not execute the jump at $04:8470.
* $04:AF62 samples the pre-dispatch stock, palette and $09CC.
  $04:AD81 queues the charge reset. The projection uses these
  controller states independently of host channel timing.
* $13:C164, $05:C88F, $05:C9B4 and $05:C9C9 use the capsule lock,
  materialization and disappearance phases. The reset at $04:8E9A
  precedes the control command on initialization.
* The dialogue host publishes the glyph request after the actor
  pass. At 1058 one actor request and one later text request share
  the queue. The next ready handler can consume only the first.

Run X3CameraSequenceTests, X3TaskResumeClockTests and
X3FrostSubmissionOrderTests with the existing exports. The Frost
check shares the ring operations and keeps its separate cue source.
These checks assume the externally ready path on the three recordings
and validate its effects over the following visits. They do not infer
port readiness from request emission, establish the second parameter
byte or change audio playback. Actor work and competing uploads still
use observed inputs.
